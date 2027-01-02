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
        #region Entry
        public DSharpBoundExpression Bind(DSharpExpressionNode node)
        {
            switch (node)
            {
                case DSharpLiteralExpressionNode literal:
                    return new DSharpBoundLiteralExpression(literal.Value, GetLiteralType(literal.Value) ?? ErrorType, literal);
                case DSharpIdentifierExpressionNode identifier:
                    return BindName(identifier.NameText, 0, identifier);
                case DSharpGenericNameExpressionNode generic:
                    return BindName(generic.NameText, generic.TypeArguments.Arguments.Count, generic);
                case DSharpThisExpressionNode thisNode:
                    return BindThis(thisNode);
                case DSharpBaseExpressionNode baseNode:
                    return BindBase(baseNode);
                case DSharpParenthesizedExpressionNode paren:
                    return Bind(paren.Expression);
                case DSharpMemberAccessExpressionNode memberAccess:
                    return BindMemberAccess(memberAccess);
                case DSharpConditionalAccessExpressionNode condAccess:
                    return BindConditionalAccess(condAccess);
                case DSharpPointerAccessExpressionNode ptrAccess:
                    return BindPointerAccess(ptrAccess);
                case DSharpInvocationExpressionNode invocation:
                    return BindInvocation(invocation);
                case DSharpElementAccessExpressionNode elementAccess:
                    return BindElementAccess(elementAccess);
                case DSharpBinaryExpressionNode binary:
                    return BindBinary(binary);
                case DSharpNullCoalescingExpressionNode coalescing:
                    return BindNullCoalescing(coalescing);
                case DSharpAssignmentExpressionNode assignment:
                    return BindAssignment(assignment);
                case DSharpPrefixUnaryExpressionNode prefix:
                    return BindPrefixUnary(prefix);
                case DSharpPostfixUnaryExpressionNode postfix:
                    return BindPostfixUnary(postfix);
                case DSharpCastExpressionNode cast:
                    return BindCast(cast);
                case DSharpAsExpressionNode asNode:
                    return new DSharpBoundAsExpression(Bind(asNode.Expression), BindType(asNode.Type), asNode);
                case DSharpIsExpressionNode isNode:
                    return BindIs(isNode);
                case DSharpConditionalExpressionNode conditional:
                    return BindConditional(conditional);
                case DSharpObjectCreationExpressionNode creation:
                    return BindObjectCreation(creation);
                case DSharpArrayCreationExpressionNode arrayCreation:
                    return BindArrayCreation(arrayCreation);
                case DSharpCollectionExpressionNode collection:
                    return BindCollection(collection);
                case DSharpTypeOfExpressionNode typeOf:
                    return new DSharpBoundTypeOfExpression(BindType(typeOf.Type), Compilation.GetTypeByMetadataName("System.Type") ?? ErrorType, typeOf);
                case DSharpSizeOfExpressionNode sizeOf:
                    return new DSharpBoundSizeOfExpression(BindType(sizeOf.Type), Int32Type, sizeOf);
                case DSharpNameOfExpressionNode nameOf:
                    return new DSharpBoundNameOfExpression(GetNameOfValue(nameOf.Expression), StringType, nameOf);
                case DSharpThrowExpressionNode throwExpr:
                    return new DSharpBoundThrowExpression(throwExpr.Expression == null ? null : Bind(throwExpr.Expression), ErrorType, throwExpr);
                case DSharpDeclarationExpressionNode declExpr:
                    return BindDeclarationExpression(declExpr);
                case DSharpOutExpressionNode outExpr:
                    return BindOut(outExpr);
                case DSharpRefExpressionNode refExpr:
                    return BindRef(refExpr);
                case DSharpLambdaExpressionNode lambda:
                    return BindLambda(lambda);
                case DSharpAnonymousMethodExpressionNode anon:
                    return BindAnonymousMethod(anon);
                case DSharpSwitchExpressionNode switchExpr:
                    return BindSwitchExpression(switchExpr);
                default:
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.UnsupportedExpression(node.Kind, node.Span));
                    return Error(node);
            }
        }

        public DSharpBindingResult BindExpression(DSharpExpressionNode node)
        {
            var bound = Bind(node);
            return new(bound switch
            {
                DSharpBoundLocalExpression l => l.Local,
                DSharpBoundParameterExpression p => p.Parameter,
                DSharpBoundFieldExpression f => f.Field,
                DSharpBoundPropertyExpression p => p.Property,
                DSharpBoundEventExpression e => e.Event,
                DSharpBoundCallExpression c => c.Method,
                DSharpBoundMethodGroupExpression g => g.Methods.FirstOrDefault(),
                _ => null
            }, bound.Type, [], (bound as DSharpBoundLiteralExpression)?.Value);
        }
        #endregion

        #region Names and members
        private DSharpBoundExpression BindName(string name, int arity, DSharpExpressionNode node)
        {
            var lookup = Lookup(name, arity);
            if (lookup.IsEmpty)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(name, node.Span));
                return Error(node);
            }
            if (lookup.Symbols.All(static s => s is DSharpMethodSymbol))
            {
                return new DSharpBoundMethodGroupExpression(null, [.. lookup.Symbols.Cast<DSharpMethodSymbol>()], ErrorType, node);
            }
            if (lookup.IsAmbiguous)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.AmbiguousSymbol(name, node.Span));
                return Error(node);
            }
            return CreateSymbolAccess(lookup.Symbols[0], null, node);
        }

        private DSharpBoundExpression CreateSymbolAccess(DSharpSymbol symbol, DSharpBoundExpression? instance, DSharpSyntaxNode node) => symbol switch
        {
            DSharpLocalSymbol local => new DSharpBoundLocalExpression(local, node),
            DSharpParameterSymbol param => new DSharpBoundParameterExpression(param, node),
            DSharpFieldSymbol field => new DSharpBoundFieldExpression(field.IsStatic ? null : instance ?? BindImplicitThis(node), field, node),
            DSharpPropertySymbol prop => new DSharpBoundPropertyExpression(prop.IsStatic ? null : instance ?? BindImplicitThis(node), prop, node),
            DSharpEventSymbol ev => new DSharpBoundEventExpression(ev.IsStatic ? null : instance ?? BindImplicitThis(node), ev, node),
            DSharpMethodSymbol method => new DSharpBoundMethodGroupExpression(method.IsStatic ? null : instance, [method], ErrorType, node),
            DSharpTypeSymbol type => new DSharpBoundErrorExpression(type, node),
            _ => Error(node)
        };

        private DSharpBoundExpression BindImplicitThis(DSharpSyntaxNode node)
        {
            var type = ContainingSymbol?.ContainingType;
            if (type == null || ContainingMethod?.IsStatic == true)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ThisUnavailable(node.Span));
                return Error(node);
            }
            return new DSharpBoundThisExpression(type, node);
        }

        private DSharpBoundExpression BindThis(DSharpThisExpressionNode node)
        {
            var type = ContainingSymbol?.ContainingType;
            if (type == null || ContainingMethod?.IsStatic == true)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ThisUnavailable(node.Span));
                return Error(node);
            }
            return new DSharpBoundThisExpression(type, node);
        }

        private DSharpBoundExpression BindBase(DSharpBaseExpressionNode node)
        {
            var baseType = ContainingSymbol?.ContainingType?.BaseType;
            if (baseType == null || ContainingMethod?.IsStatic == true)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.BaseUnavailable(node.Span));
                return Error(node);
            }
            return new DSharpBoundBaseExpression(baseType, node);
        }

        private DSharpBoundExpression BindMemberAccess(DSharpMemberAccessExpressionNode node)
        {
            var target = Bind(node.Target);
            var (name, arity) = GetMemberName(node.Name);
            if (name == null) return Error(node);
            if (target is DSharpBoundErrorExpression { Type: DSharpNamedTypeSymbol })
            {
                target = null;
            }
            var targetType = target?.Type;
            if (targetType == null || targetType.IsErrorType)
            {
                return Error(node);
            }
            var members = LookupMembers(targetType, name, arity);
            if (members.Length == 0)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(name, node.Name.Span));
                return Error(node);
            }
            if (members.All(static m => m is DSharpMethodSymbol))
            {
                return new DSharpBoundMethodGroupExpression(target, [.. members.Cast<DSharpMethodSymbol>()], ErrorType, node);
            }
            return CreateSymbolAccess(members[0], target, node);
        }

        private DSharpBoundExpression BindConditionalAccess(DSharpConditionalAccessExpressionNode node)
        {
            var target = Bind(node.Target);
            var (name, arity) = GetMemberName(node.WhenNotNull);
            if (name == null || target.IsError) return Error(node);
            var members = LookupMembers(target.Type, name, arity);
            if (members.Length == 0)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.SymbolNotFound(name, node.Span));
                return Error(node);
            }
            var access = CreateSymbolAccess(members[0], target, node);
            var resultType = access.Type.IsValueType ? Compilation.GetNullable(access.Type) : access.Type;
            return new DSharpBoundConditionalAccessExpression(target, access, resultType, node);
        }

        private DSharpBoundExpression BindPointerAccess(DSharpPointerAccessExpressionNode node)
        {
            var target = Bind(node.Target);
            if (target.Type is not DSharpPointerTypeSymbol pointer)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotAPointer(target.Type.ToDisplayString(), node.Span));
                return Error(node);
            }
            var dereference = new DSharpBoundDereferenceExpression(target, pointer.PointeeType, node);
            var (name, _) = GetMemberName(node.Name);
            if (name == null) return Error(node);
            var members = LookupMembers(pointer.PointeeType, name, 0);
            return members.Length == 0 ? Error(node) : CreateSymbolAccess(members[0], dereference, node);
        }

        private static (string? Name, int Arity) GetMemberName(DSharpExpressionNode node) => node switch
        {
            DSharpIdentifierExpressionNode id => (id.NameText, 0),
            DSharpGenericNameExpressionNode g => (g.NameText, g.TypeArguments.Arguments.Count),
            _ => (null, 0)
        };
        #endregion

        #region Calls and indexers
        private DSharpBoundExpression BindInvocation(DSharpInvocationExpressionNode node)
        {
            var callee = Bind(node.Callee);
            var arguments = BindArguments(node.Arguments.Arguments.Nodes);
            var methods = callee switch
            {
                DSharpBoundMethodGroupExpression group => group.Methods,
                _ => []
            };
            if (methods.Length == 0)
            {
                if (callee.Type is DSharpNamedTypeSymbol { TypeKind: DSharpTypeKind.Delegate } delegateType)
                {
                    var invoke = delegateType.GetMethods("Invoke").FirstOrDefault();
                    if (invoke != null)
                    {
                        return new DSharpBoundCallExpression(invoke, callee, ConvertArguments(arguments, invoke), invoke.ReturnType ?? VoidType, node);
                    }
                }
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotInvocable(node.Callee.Span));
                return Error(node);
            }
            var instance = callee is DSharpBoundMethodGroupExpression { Instance: not null } g2 ? g2.Instance : null;
            var argumentTypes = arguments.Select(static a => a.Expression.Type).ToImmutableArray();
            var result = DSharpOverloadResolution.Resolve(methods, argumentTypes, node.Span, Compilation, GetTypeArguments(node.Callee));
            if (!result.IsSuccess) return Error(node);
            var method = result.Method!;
            return new DSharpBoundCallExpression(method, instance, ConvertArguments(arguments, method), method.ReturnType ?? VoidType, node);
        }

        private DSharpBoundExpression BindElementAccess(DSharpElementAccessExpressionNode node)
        {
            var target = Bind(node.Target);
            if (target.IsError) return Error(node);
            if (target.Type is DSharpArrayTypeSymbol array)
            {
                var indexer = Compilation.GetArrayIndexer(array);
                if (indexer == null)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NoIndexer(array.ToDisplayString(), node.Span));
                    return Error(node);
                }
                var args = BindArguments(node.Arguments.Arguments.Nodes);
                return new DSharpBoundIndexExpression(target, indexer, ConvertArguments(args, indexer.GetMethod ?? indexer.SetMethod!), node);
            }
            var arguments = BindArguments(node.Arguments.Arguments.Nodes);
            var candidates = LookupMembers(target.Type, "Item", 0).OfType<DSharpPropertySymbol>().Where(static p => p.IsIndexer).ToImmutableArray();
            var best = SelectIndexer(candidates, arguments);
            if (best == null)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NoIndexer(target.Type.ToDisplayString(), node.Span));
                return Error(node);
            }
            return new DSharpBoundIndexExpression(target, best, ConvertArguments(arguments, best.GetMethod ?? best.SetMethod!), node);
        }

        private DSharpPropertySymbol? SelectIndexer(ImmutableArray<DSharpPropertySymbol> candidates, ImmutableArray<DSharpBoundArgument> arguments)
        {
            foreach (var candidate in candidates)
            {
                var parameters = candidate.Parameters;
                if (parameters.Length != arguments.Length) continue;
                bool applicable = true;
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (!DSharpConversions.Classify(arguments[i].Expression.Type, parameters[i].Type).IsImplicit)
                    {
                        applicable = false;
                        break;
                    }
                }
                if (applicable) return candidate;
            }
            return null;
        }

        private ImmutableArray<DSharpBoundArgument> BindArguments(IReadOnlyList<DSharpExpressionNode> nodes)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpBoundArgument>(nodes.Count);
            foreach (var node in nodes)
            {
                switch (node)
                {
                    case DSharpOutExpressionNode outNode:
                        {
                            var bound = BindOut(outNode);
                            builder.Add(new(bound, DSharpRefKind.Out, (bound as DSharpBoundLocalExpression)?.Local));
                            break;
                        }
                    case DSharpRefExpressionNode refNode:
                        builder.Add(new(Bind(refNode.Expression), DSharpRefKind.Ref));
                        break;
                    default:
                        builder.Add(new(Bind(node)));
                        break;
                }
            }
            return builder.ToImmutable();
        }

        private ImmutableArray<DSharpBoundArgument> ConvertArguments(ImmutableArray<DSharpBoundArgument> arguments, DSharpMethodSymbol method)
        {
            var parameters = method.Parameters;
            var builder = ImmutableArray.CreateBuilder<DSharpBoundArgument>(arguments.Length);
            for (int i = 0; i < arguments.Length; i++)
            {
                var argument = arguments[i];
                var parameterType = i < parameters.Length ? parameters[i].Type
                    : method.IsParamsMethod ? (parameters[^1].Type as DSharpArrayTypeSymbol)?.ElementType : null;
                if (parameterType == null || argument.RefKind != DSharpRefKind.None)
                {
                    builder.Add(argument);
                    continue;
                }
                builder.Add(argument with { Expression = Convert(argument.Expression, parameterType) });
            }
            return builder.ToImmutable();
        }

        private ImmutableArray<DSharpTypeSymbol> GetTypeArguments(DSharpExpressionNode callee)
        {
            var typeArguments = callee switch
            {
                DSharpGenericNameExpressionNode g => g.TypeArguments,
                DSharpMemberAccessExpressionNode ma => (ma.Name as DSharpGenericNameExpressionNode)?.TypeArguments,
                _ => null
            };
            return typeArguments == null ? [] : [.. typeArguments.Arguments.Nodes.Select(BindType)];
        }
        #endregion

        #region Operators
        private DSharpBoundExpression BindBinary(DSharpBinaryExpressionNode node)
        {
            var left = Bind(node.Left);
            var right = Bind(node.Right);
            var op = node.Operator;
            if (op is DSharpBinaryOperator.LogicalAnd or DSharpBinaryOperator.LogicalOr)
            {
                return new DSharpBoundLogicalExpression(op, Convert(left, BooleanType), Convert(right, BooleanType), BooleanType, node);
            }
            if (left.IsError || right.IsError) return Error(node);
            if (IsComparison(op))
            {
                UnifyOperands(ref left, ref right);
                return new DSharpBoundBinaryExpression(op, left, right, BooleanType, node);
            }
            var userDefined = FindBinaryOperator(left.Type, right.Type, op);
            if (userDefined != null)
            {
                return new DSharpBoundBinaryExpression(op, left, right, userDefined.ReturnType ?? ErrorType, node, userDefined);
            }
            UnifyOperands(ref left, ref right);
            return new DSharpBoundBinaryExpression(op, left, right, left.Type, node);
        }

        private DSharpBoundExpression BindNullCoalescing(DSharpNullCoalescingExpressionNode node)
        {
            var left = Bind(node.Left);
            var right = Bind(node.Right);
            var resultType = Compilation.UnwrapNullable(left.Type);
            return new DSharpBoundNullCoalescingExpression(left, Convert(right, resultType), resultType, node);
        }

        private DSharpBoundExpression BindAssignment(DSharpAssignmentExpressionNode node)
        {
            var target = Bind(node.Left);
            var value = Bind(node.Right);
            if (!target.IsWritable)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotWritable(node.Left.Span));
                return Error(node);
            }
            if (node.Operator == DSharpAssignmentOperator.Assign)
            {
                return new DSharpBoundAssignmentExpression(target, Convert(value, target.Type), node);
            }
            if (node.Operator == DSharpAssignmentOperator.AssignIfNull)
            {
                var coalescing = new DSharpBoundNullCoalescingExpression(target, Convert(value, Compilation.UnwrapNullable(target.Type)), target.Type, node);
                return new DSharpBoundAssignmentExpression(target, coalescing, node);
            }
            var binaryOp = GetCompoundOperator(node.Operator);
            return new DSharpBoundCompoundAssignmentExpression(target, binaryOp, Convert(value, target.Type), node,
                FindBinaryOperator(target.Type, value.Type, binaryOp));
        }

        private DSharpBoundExpression BindPrefixUnary(DSharpPrefixUnaryExpressionNode node)
        {
            var op = node.OperatorToken.TokenKind.ToUnaryOperator();
            if (op == null) return Error(node);
            if (op is DSharpUnaryOperator.Increment or DSharpUnaryOperator.Decrement)
            {
                var target = Bind(node.Operand);
                if (!target.IsWritable)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotWritable(node.Operand.Span));
                    return Error(node);
                }
                return new DSharpBoundIncrementExpression(target, op == DSharpUnaryOperator.Increment, false, node);
            }
            var operand = Bind(node.Operand);
            switch (op)
            {
                case DSharpUnaryOperator.Not:
                    return new DSharpBoundUnaryExpression(op.Value, Convert(operand, BooleanType), BooleanType, node);
                case DSharpUnaryOperator.AddressOf:
                    {
                        if (!State.IsUnsafe) Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.UnsafeRequired(node.Span));
                        if (!operand.IsWritable)
                        {
                            Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotAddressable(node.Operand.Span));
                            return Error(node);
                        }
                        return new DSharpBoundAddressOfExpression(operand, Compilation.GetPointerType(operand.Type), node);
                    }
                case DSharpUnaryOperator.Dereference:
                    {
                        if (!State.IsUnsafe) Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.UnsafeRequired(node.Span));
                        if (operand.Type is not DSharpPointerTypeSymbol pointer)
                        {
                            Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotAPointer(operand.Type.ToDisplayString(), node.Span));
                            return Error(node);
                        }
                        return new DSharpBoundDereferenceExpression(operand, pointer.PointeeType, node);
                    }
                default:
                    return new DSharpBoundUnaryExpression(op.Value, operand, operand.Type, node);
            }
        }

        private DSharpBoundExpression BindPostfixUnary(DSharpPostfixUnaryExpressionNode node)
        {
            var target = Bind(node.Operand);
            if (!target.IsWritable)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotWritable(node.Operand.Span));
                return Error(node);
            }
            return new DSharpBoundIncrementExpression(target, node.OperatorToken.TokenKind == DSharpTokenKind.Increment, true, node);
        }

        private DSharpBoundExpression BindCast(DSharpCastExpressionNode node)
        {
            var targetType = BindType(node.Type);
            var operand = Bind(node.Expression);
            var conversion = DSharpConversions.Classify(operand.Type, targetType);
            if (!conversion.Exists)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.NotAssignable(operand.Type.ToDisplayString(), targetType.ToDisplayString(), node.Span));
                return Error(node);
            }
            return new DSharpBoundConversionExpression(operand, targetType, conversion, node);
        }

        private DSharpBoundExpression BindIs(DSharpIsExpressionNode node)
        {
            var operand = Bind(node.Expression);
            switch (node.Pattern)
            {
                case DSharpTypePatternNode typePattern:
                    {
                        var checkedType = BindType(typePattern.Type);
                        DSharpLocalSymbol? local = null;
                        if (typePattern.Designation != null && GetBinder(node) is DSharpBlockBinder block)
                        {
                            local = block.DeclareLocal(typePattern.Designation.ValueText, checkedType, typePattern.Designation);
                        }
                        return new DSharpBoundTypeCheckExpression(operand, checkedType, node.IsNegative, BooleanType, node, local);
                    }
                case DSharpLiteralPatternNode literalPattern:
                    {
                        var literal = Bind(literalPattern.Literal);
                        var op = node.IsNegative ? DSharpBinaryOperator.LogicalNotEquals : DSharpBinaryOperator.LogicalEquals;
                        return new DSharpBoundBinaryExpression(op, operand, literal, BooleanType, node);
                    }
                default:
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.UnsupportedPattern(node.Pattern.Kind, node.Span));
                    return Error(node);
            }
        }

        private DSharpBoundExpression BindConditional(DSharpConditionalExpressionNode node)
        {
            var condition = Convert(Bind(node.Condition), BooleanType);
            var whenTrue = Bind(node.WhenTrue);
            var whenFalse = Bind(node.WhenFalse);
            var type = whenTrue.IsError ? whenFalse.Type : whenTrue.Type;
            return new DSharpBoundConditionalExpression(condition, Convert(whenTrue, type), Convert(whenFalse, type), type, node);
        }
        #endregion

        #region Creation
        private DSharpBoundExpression BindObjectCreation(DSharpObjectCreationExpressionNode node)
        {
            var type = node.Type == null ? ErrorType : BindType(node.Type);
            if (type is not DSharpNamedTypeSymbol named || named.IsErrorType)
            {
                return Error(node);
            }
            if (named.IsAbstract || named.IsStatic || named.TypeKind == DSharpTypeKind.Interface)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.CanNotInstantiate(named.ToDisplayString(), node.Span));
                return Error(node);
            }
            var arguments = node.Arguments == null ? [] : BindArguments(node.Arguments.Arguments.Nodes);
            var constructors = named.GetConstructors().Where(static c => !c.IsStatic).ToImmutableArray();
            DSharpMethodSymbol? constructor = null;
            if (constructors.Length > 0)
            {
                var result = DSharpOverloadResolution.Resolve(constructors, arguments.Select(static a => a.Expression.Type).ToImmutableArray(), node.Span, Compilation);
                constructor = result.Method;
                if (constructor == null && arguments.Length > 0) return Error(node);
            }
            ImmutableArray<DSharpBoundAssignmentExpression> initializers = [];
            if (node.Initializer != null)
            {
                var initBuilder = ImmutableArray.CreateBuilder<DSharpBoundAssignmentExpression>();
                foreach (var expr in node.Initializer.Expressions.Nodes)
                {
                    if (expr is DSharpMemberInitializerExpressionNode memberInit)
                    {
                        var members = LookupMembers(named, memberInit.Name.ValueText, 0);
                        if (members.Length > 0)
                        {
                            var access = CreateSymbolAccess(members[0], null, memberInit);
                            if (access.IsWritable)
                            {
                                initBuilder.Add(new DSharpBoundAssignmentExpression(access, Convert(Bind(memberInit.Value), access.Type), memberInit));
                            }
                        }
                    }
                }
                initializers = initBuilder.ToImmutable();
            }
            return new DSharpBoundObjectCreationExpression(constructor, named,
                constructor == null ? arguments : ConvertArguments(arguments, constructor), initializers, node);
        }

        private DSharpBoundExpression BindArrayCreation(DSharpArrayCreationExpressionNode node)
        {
            var elementType = node.ElementType == null ? ErrorType : BindType(node.ElementType);
            var sizes = ImmutableArray.CreateBuilder<DSharpBoundExpression>();
            var elements = ImmutableArray.CreateBuilder<DSharpBoundExpression>();
            foreach (var rank in node.Ranks.Nodes)
            {
                if (rank.Sizes != null)
                {
                    foreach (var size in rank.Sizes.Nodes)
                    {
                        sizes.Add(Convert(Bind(size), Int32Type));
                    }
                }
            }
            if (node.Initializer != null)
            {
                foreach (var element in node.Initializer.Expressions.Nodes)
                {
                    elements.Add(Convert(Bind(element), elementType));
                }
            }
            var arrayType = node.IsStackAlloc ? Compilation.GetSpan(elementType) : Compilation.GetArrayType(elementType);
            return new DSharpBoundArrayCreationExpression(arrayType, elementType, sizes.ToImmutable(), elements.ToImmutable(), node.IsStackAlloc, node);
        }

        private DSharpBoundExpression BindCollection(DSharpCollectionExpressionNode node)
        {
            var elements = ImmutableArray.CreateBuilder<DSharpBoundExpression>(node.Elements.Count);
            DSharpTypeSymbol? commonType = null;
            foreach (var element in node.Elements.Nodes)
            {
                var bound = Bind(element);
                elements.Add(bound);
                commonType ??= bound.Type;
            }
            var elementType = commonType ?? ErrorType;
            var arrayType = Compilation.GetArrayType(elementType);
            return new DSharpBoundArrayCreationExpression(arrayType, elementType, [], elements.ToImmutable(), false, node);
        }
        #endregion

        #region Lambdas and delegates
        private DSharpBoundExpression BindLambda(DSharpLambdaExpressionNode node)
        {
            var returnType = ContainingMethod?.ReturnType;
            if (returnType is not DSharpNamedTypeSymbol { TypeKind: DSharpTypeKind.Delegate } delegateType)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotInvocable(node.Span));
                return Error(node);
            }
            var invoke = delegateType.GetMethods("Invoke").FirstOrDefault();
            if (invoke == null) return Error(node);
            return new DSharpBoundDelegateCreationExpression(invoke, null, delegateType, node);
        }

        private DSharpBoundExpression BindAnonymousMethod(DSharpAnonymousMethodExpressionNode node)
        {
            var returnType = ContainingMethod?.ReturnType;
            if (returnType is not DSharpNamedTypeSymbol { TypeKind: DSharpTypeKind.Delegate } delegateType)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotInvocable(node.Span));
                return Error(node);
            }
            var invoke = delegateType.GetMethods("Invoke").FirstOrDefault();
            if (invoke == null) return Error(node);
            return new DSharpBoundDelegateCreationExpression(invoke, null, delegateType, node);
        }

        private DSharpBoundExpression BindSwitchExpression(DSharpSwitchExpressionNode node)
        {
            var expression = Bind(node.Expression);
            DSharpTypeSymbol? resultType = null;
            DSharpBoundExpression? resultExpression = null;
            foreach (var arm in node.Arms.Nodes)
            {
                var value = Bind(arm.Value);
                resultType ??= value.Type;
                resultExpression ??= value;
            }
            return new DSharpBoundNullCoalescingExpression(expression, Error(resultExpression?.Syntax ?? node.Expression), resultType ?? ErrorType, node);
        }
        #endregion

        #region Misc
        private DSharpBoundExpression BindDeclarationExpression(DSharpDeclarationExpressionNode node)
        {
            var type = node.Type is DSharpNameTypeNode { IsVar: true } ? null : BindType(node.Type);
            if (GetBinder(node) is not DSharpBlockBinder block) return Error(node);
            var local = block.DeclareLocal(node.Name.ValueText, type ?? ErrorType, node);
            return new DSharpBoundLocalExpression(local, node);
        }

        private DSharpBoundExpression BindOut(DSharpOutExpressionNode node)
        {
            if (node.Expression is DSharpDeclarationExpressionNode decl)
            {
                return BindDeclarationExpression(decl);
            }
            var bound = Bind(node.Expression);
            if (!bound.IsWritable)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotWritable(node.Span));
                return Error(node);
            }
            return bound;
        }

        private DSharpBoundExpression BindRef(DSharpRefExpressionNode node)
        {
            var bound = Bind(node.Expression);
            if (!bound.IsWritable)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NotWritable(node.Span));
                return Error(node);
            }
            return bound;
        }

        private string GetNameOfValue(DSharpExpressionNode node) => node switch
        {
            DSharpIdentifierExpressionNode id => id.NameText,
            DSharpMemberAccessExpressionNode ma => GetMemberName(ma.Name).Name ?? string.Empty,
            _ => string.Empty
        };
        #endregion

        #region Conversions and helpers
        public DSharpBoundExpression Convert(DSharpBoundExpression expression, DSharpTypeSymbol target)
        {
            if (expression.IsError || target.IsErrorType || Equals(expression.Type, target))
            {
                return expression;
            }
            var conversion = DSharpConversions.Classify(expression.Type, target);
            if (!conversion.Exists)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.NotAssignable(expression.Type.ToDisplayString(), target.ToDisplayString(), expression.Span));
                return new DSharpBoundErrorExpression(target, expression.Syntax);
            }
            if (conversion.Kind == DSharpConversionKind.Identity)
            {
                return expression;
            }
            return new DSharpBoundConversionExpression(expression, target, conversion, expression.Syntax);
        }

        private void UnifyOperands(ref DSharpBoundExpression left, ref DSharpBoundExpression right)
        {
            if (DSharpConversions.Classify(right.Type, left.Type).IsImplicit)
            {
                right = Convert(right, left.Type);
            }
            else if (DSharpConversions.Classify(left.Type, right.Type).IsImplicit)
            {
                left = Convert(left, right.Type);
            }
        }

        private DSharpMethodSymbol? FindBinaryOperator(DSharpTypeSymbol left, DSharpTypeSymbol right, DSharpBinaryOperator op)
        {
            foreach (var type in new[] { left, right }.OfType<DSharpNamedTypeSymbol>())
            {
                foreach (var method in type.GetMembers().OfType<DSharpMethodSymbol>())
                {
                    if (method.MethodKind != DSharpMethodKind.UserDefinedOperator || method.Parameters.Length != 2) continue;
                    if (method.Name == "op_" + op && Equals(method.Parameters[0].Type, left) && Equals(method.Parameters[1].Type, right))
                    {
                        return method;
                    }
                }
            }
            return null;
        }

        private static bool IsComparison(DSharpBinaryOperator op) => op is
            DSharpBinaryOperator.LogicalEquals or DSharpBinaryOperator.LogicalNotEquals or
            DSharpBinaryOperator.LogicalLess or DSharpBinaryOperator.LogicalLessOrEquals or
            DSharpBinaryOperator.LogicalGreater or DSharpBinaryOperator.LogicalGreaterOrEquals;

        private static DSharpBinaryOperator GetCompoundOperator(DSharpAssignmentOperator op) => op switch
        {
            DSharpAssignmentOperator.PlusAssign => DSharpBinaryOperator.Plus,
            DSharpAssignmentOperator.MinusAssign => DSharpBinaryOperator.Minus,
            DSharpAssignmentOperator.MultiplyAssign => DSharpBinaryOperator.Multiply,
            DSharpAssignmentOperator.DivideAssign => DSharpBinaryOperator.Divide,
            DSharpAssignmentOperator.ModAssign => DSharpBinaryOperator.Mod,
            DSharpAssignmentOperator.AndAssign => DSharpBinaryOperator.And,
            DSharpAssignmentOperator.OrAssign => DSharpBinaryOperator.Or,
            DSharpAssignmentOperator.XorAssign => DSharpBinaryOperator.LogicalXor,
            _ => DSharpBinaryOperator.Plus
        };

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
                        if (member is DSharpNamedTypeSymbol nested && nested.Arity != arity) continue;
                        result.Add(member);
                    }
                    current = named.BaseType;
                    continue;
                }
                break;
            }
            return [.. result];
        }

        public DSharpTypeSymbol? GetSymbolType(DSharpSymbol symbol) => symbol switch
        {
            DSharpTypeSymbol type => type,
            DSharpParameterSymbol p => p.Type,
            DSharpLocalSymbol l => l.Type,
            DSharpFieldSymbol f => f.Type,
            DSharpPropertySymbol p => p.Type,
            DSharpEventSymbol e => e.Type,
            DSharpMethodSymbol m => m.ReturnType,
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

        protected DSharpBoundExpression Error(DSharpSyntaxNode? syntax) => new DSharpBoundErrorExpression(ErrorType, syntax);
        #endregion
    }
}
