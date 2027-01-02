using DSharpLanguage.Compiler.Ast;
using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using DSharpLanguage.Runtime;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    internal abstract partial class DSharpBinder
    {
        #region Expressions
        /// <summary>
        /// Bind expression to symbol and type. Never throws, produces diagnostics instead
        /// </summary>
        public DSharpBindingResult BindExpression(DSharpExpressionNode node)
        {
            switch (node)
            {
                case DSharpLiteralExpressionNode literal:
                    {
                        var value = literal.Value;
                        return new(null, GetLiteralType(value), [], value);
                    }
                case DSharpIdentifierExpressionNode identifier:
                    return BindName(identifier.NameText, 0, identifier.Span);
                case DSharpGenericNameExpressionNode generic:
                    {
                        var result = BindName(generic.NameText, generic.TypeArguments.Arguments.Count, generic.Span);
                        if (result.Symbol is DSharpNamedTypeSymbol named && named.Arity == generic.TypeArguments.Arguments.Count)
                        {
                            var constructed = named.Construct(GetTypeArguments(generic));
                            return new(constructed, constructed, result.Candidates);
                        }
                        return result;
                    }
                case DSharpThisExpressionNode:
                    {
                        var type = ContainingSymbol?.ContainingType;
                        return type == null ? DSharpBindingResult.None : new(null, type);
                    }
                case DSharpBaseExpressionNode:
                    {
                        var baseType = ContainingSymbol?.ContainingType?.BaseType;
                        return baseType == null ? DSharpBindingResult.None : new(null, baseType);
                    }
                case DSharpParenthesizedExpressionNode parenthesized:
                    return BindExpression(parenthesized.Expression);
                case DSharpMemberAccessExpressionNode memberAccess:
                    return BindMemberAccess(memberAccess);
                case DSharpInvocationExpressionNode invocation:
                    return BindInvocation(invocation);
                case DSharpBinaryExpressionNode binary:
                    return BindBinary(binary);
                case DSharpAssignmentExpressionNode assignment:
                    return BindAssignment(assignment);
                case DSharpPrefixUnaryExpressionNode unary:
                    {
                        var operand = BindExpression(unary.Operand);
                        return new(null, operand.Type);
                    }
                case DSharpPostfixUnaryExpressionNode postfix:
                    {
                        var operand = BindExpression(postfix.Operand);
                        return new(null, operand.Type);
                    }
                case DSharpCastExpressionNode cast:
                    return new(null, BindType(cast.Type));
                case DSharpAsExpressionNode asExpression:
                    return new(null, BindType(asExpression.Type));
                case DSharpIsExpressionNode:
                    return new(null, Compilation.GetTypeByMetadataName("System.Boolean"));
                case DSharpObjectCreationExpressionNode creation:
                    {
                        var type = creation.Type == null ? null : BindType(creation.Type);
                        return new(null, type);
                    }
                case DSharpArrayCreationExpressionNode arrayCreation:
                    {
                        var element = arrayCreation.ElementType == null ? null : BindType(arrayCreation.ElementType);
                        return element == null ? DSharpBindingResult.None : new(null, Compilation.GetArrayType(element));
                    }
                case DSharpConditionalExpressionNode conditional:
                    {
                        var whenTrue = BindExpression(conditional.WhenTrue);
                        var whenFalse = BindExpression(conditional.WhenFalse);
                        return new(null, whenTrue.Type ?? whenFalse.Type);
                    }
                case DSharpTypeOfExpressionNode:
                    return new(null, Compilation.GetTypeByMetadataName("System.Type"));
                case DSharpNameOfExpressionNode:
                    return new(null, Compilation.GetTypeByMetadataName("System.String"));
                case DSharpSizeOfExpressionNode:
                    return new(null, Compilation.GetTypeByMetadataName("System.Int32"));
                default:
                    return DSharpBindingResult.None;
            }
        }

        private DSharpBindingResult BindName(string name, int arity, DSharpTextSpan span)
        {
            var lookup = Lookup(name, arity);
            if (lookup.IsEmpty)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(name, span));
                return DSharpBindingResult.None;
            }
            if (lookup.IsAmbiguous && lookup.Symbols.All(static s => s is not DSharpMethodSymbol))
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.AmbiguousSymbol(name, span));
                return new(null, null, lookup.Symbols);
            }
            var symbol = lookup.Symbols[0];
            return new(symbol, GetSymbolType(symbol), lookup.Symbols);
        }

        private DSharpBindingResult BindMemberAccess(DSharpMemberAccessExpressionNode node)
        {
            var target = BindExpression(node.Target);
            var name = node.Name is DSharpIdentifierExpressionNode identifier ? identifier.NameText
                : node.Name is DSharpGenericNameExpressionNode generic ? generic.NameText : null;
            if (name == null)
            {
                return DSharpBindingResult.None;
            }
            int arity = node.Name is DSharpGenericNameExpressionNode g ? g.TypeArguments.Arguments.Count : 0;
            var targetType = target.Type;
            if (targetType == null)
            {
                return DSharpBindingResult.None;
            }
            var members = LookupMembers(targetType, name, arity);
            if (members.Length == 0)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(name, node.Name.Span));
                return DSharpBindingResult.None;
            }
            return new(members[0], GetSymbolType(members[0]), members);
        }

        private DSharpBindingResult BindInvocation(DSharpInvocationExpressionNode node)
        {
            var callee = BindExpression(node.Callee);
            var argumentTypes = ImmutableArray.CreateBuilder<DSharpTypeSymbol>();
            foreach (var argument in node.Arguments.Arguments.Nodes)
            {
                argumentTypes.Add(BindExpression(argument).Type ?? new DSharpErrorTypeSymbol(Compilation, "<unknown>"));
            }
            var methods = callee.Candidates.Length > 0
                ? [.. callee.Candidates.OfType<DSharpMethodSymbol>()]
                : callee.Symbol is DSharpMethodSymbol method ? ImmutableArray.Create(method) : [];
            if (methods.Length == 0)
            {
                if (callee.Type is DSharpNamedTypeSymbol { TypeKind: DSharpTypeKind.Delegate } delegateType)
                {
                    var invoke = delegateType.GetMethods("Invoke").FirstOrDefault();
                    return new(invoke, invoke?.ReturnType, []);
                }
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(node.Callee.ToString() ?? "<callee>", node.Span));
                return DSharpBindingResult.None;
            }
            var result = DSharpOverloadResolution.Resolve(methods, argumentTypes.ToImmutable(), node.Span, Compilation, GetTypeArguments(node.Callee));
            return new(result.Method, result.Method?.ReturnType, methods.Cast(static m => (DSharpSymbol)m));
        }

        private ImmutableArray<DSharpTypeSymbol> GetTypeArguments(DSharpExpressionNode callee)
        {
            var typeArguments = callee switch
            {
                DSharpGenericNameExpressionNode generic => generic.TypeArguments,
                DSharpMemberAccessExpressionNode memberAccess => (memberAccess.Name as DSharpGenericNameExpressionNode)?.TypeArguments,
                _ => null
            };
            return typeArguments == null ? [] : [.. typeArguments.Arguments.Nodes.Select(BindType)];
        }

        private DSharpBindingResult BindBinary(DSharpBinaryExpressionNode node)
        {
            var left = BindExpression(node.Left);
            var right = BindExpression(node.Right);
            var @operator = node.Operator;
            bool isLogical = @operator is DSharpBinaryOperator.LogicalAnd or DSharpBinaryOperator.LogicalOr
                or DSharpBinaryOperator.LogicalEquals or DSharpBinaryOperator.LogicalNotEquals
                or DSharpBinaryOperator.LogicalLess or DSharpBinaryOperator.LogicalLessOrEquals
                or DSharpBinaryOperator.LogicalGreater or DSharpBinaryOperator.LogicalGreaterOrEquals;
            if (isLogical)
            {
                return new(null, Compilation.GetTypeByMetadataName("System.Boolean"));
            }
            if (left.Type != null && right.Type != null)
            {
                var conversion = DSharpConversions.Classify(right.Type, left.Type);
                if (conversion.IsImplicit)
                {
                    return new(null, left.Type);
                }
                var reverse = DSharpConversions.Classify(left.Type, right.Type);
                if (reverse.IsImplicit)
                {
                    return new(null, right.Type);
                }
            }
            return new(null, left.Type ?? right.Type);
        }

        private DSharpBindingResult BindAssignment(DSharpAssignmentExpressionNode node)
        {
            var left = BindExpression(node.Left);
            var right = BindExpression(node.Right);
            if (left.Type != null && right.Type != null && node.Operator == DSharpAssignmentOperator.Assign)
            {
                var conversion = DSharpConversions.Classify(right.Type, left.Type);
                if (!conversion.IsImplicit)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.NotAssignable(right.Type.ToDisplayString(), left.Type.ToDisplayString(), node.Span));
                }
            }
            return new(left.Symbol, left.Type);
        }
        #endregion

        #region Extra
        private ImmutableArray<DSharpSymbol> LookupMembers(DSharpTypeSymbol type, string name, int arity)
        {
            HashSet<DSharpTypeSymbol> visited = [];
            List<DSharpSymbol> result = [];
            var current = type;
            while (current != null && visited.Add(current))
            {
                if (current is DSharpNamedTypeSymbol named)
                {
                    foreach (var member in named.GetMembers(name))
                    {
                        if (member is DSharpNamedTypeSymbol nested && nested.Arity != arity)
                        {
                            continue;
                        }
                        result.Add(member);
                    }
                    current = named.BaseType;
                    continue;
                }
                break;
            }
            return [.. result];
        }

        /// <summary>
        /// Get type produced by symbol
        /// </summary>
        public DSharpTypeSymbol? GetSymbolType(DSharpSymbol symbol) => symbol switch
        {
            DSharpTypeSymbol type => type,
            DSharpParameterSymbol parameter => parameter.Type,
            DSharpLocalSymbol local => local.Type,
            DSharpFieldSymbol field => field.Type,
            DSharpPropertySymbol property => property.Type,
            DSharpEventSymbol @event => @event.Type,
            DSharpMethodSymbol method => method.ReturnType,
            _ => null
        };

        private DSharpTypeSymbol? GetLiteralType(DSharpLiteralValue value)
        {
            var name = value.Type switch
            {
                DSharpLiteralType.Null => "System.Null",
                DSharpLiteralType.String => "System.String",
                DSharpLiteralType.Bool => "System.Boolean",
                DSharpLiteralType.Char => "System.Char",
                DSharpLiteralType.Int => "System.Int32",
                DSharpLiteralType.UInt => "System.UInt32",
                DSharpLiteralType.Long => "System.Int64",
                DSharpLiteralType.ULong => "System.UInt64",
                DSharpLiteralType.Float => "System.Single",
                DSharpLiteralType.Double => "System.Double",
                DSharpLiteralType.Decimal => "System.Decimal",
                DSharpLiteralType.Byte => "System.Byte",
                DSharpLiteralType.SByte => "System.SByte",
                DSharpLiteralType.Short => "System.Int16",
                DSharpLiteralType.UShort => "System.UInt16",
                DSharpLiteralType.NInt => "System.IntPtr",
                DSharpLiteralType.NUInt => "System.UIntPtr",
                _ => null
            };
            return name == null ? null : Compilation.GetTypeByMetadataName(name);
        }
        #endregion
    }
}
