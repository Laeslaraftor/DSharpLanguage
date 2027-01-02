using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using DSharpLanguage.Runtime;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Semantic model of single tree. Caches binding results per syntax node.
    /// Declared symbols are resolved through containing type members, NOT through binders,
    /// so GetDeclaredSymbol and GetBinder never recurse into each other
    /// </summary>
    public sealed class DSharpSemanticModel
    {
        public DSharpCompilation Compilation { get; }
        public DSharpSyntaxTree SyntaxTree { get; }

        private readonly Dictionary<DSharpSyntaxNode, DSharpBinder> _binders = [];
        private readonly Dictionary<DSharpExpressionNode, DSharpBindingResult> _expressions = [];
        private readonly DSharpCompilationBinder _root;
        private readonly Dictionary<DSharpMethodSymbol, DSharpBoundMethodBody> _bodies = [];

        private Dictionary<DSharpTypeDeclarationNode, DSharpDeclarationKey> DeclarationKeys
        {
            get
            {
                if (field == null)
                {
                    field = [];
                    foreach (var pair in Compilation.Declarations.Types)
                    {
                        foreach (var entry in pair.Value)
                        {
                            if (entry.Tree == SyntaxTree)
                            {
                                field.Add(entry.Declaration, pair.Key);
                            }
                        }
                    }
                }
                return field;
            }
        }

        internal DSharpSemanticModel(DSharpCompilation compilation, DSharpSyntaxTree tree)
        {
            Compilation = compilation;
            SyntaxTree = tree;
            _root = new(compilation, tree);
        }

        #region Controls
        public DSharpSymbolInfo GetSymbolInfo(DSharpExpressionNode node)
        {
            var result = Bind(node);
            return new(result.Symbol, result.Candidates);
        }

        public DSharpTypeInfo GetTypeInfo(DSharpExpressionNode node)
        {
            var result = Bind(node);
            return new(result.Type, result.Type);
        }

        public DSharpLiteralValue? GetConstantValue(DSharpExpressionNode node) => Bind(node).ConstantValue;

        /// <summary>
        /// Get symbol declared by node. Never calls GetBinder for the same node
        /// </summary>
        public DSharpSymbol? GetDeclaredSymbol(DSharpSyntaxNode node)
        {
            switch (node)
            {
                case DSharpTypeDeclarationNode type:
                    return DeclarationKeys.TryGetValue(type, out var key) ? Compilation.GetOrCreateTypeSymbol(key) : null;
                case DSharpTypeParameterNode typeParameter:
                    {
                        var owner = GetDeclaredSymbol(GetContainingTypeDeclaration(node)!) as DSharpSymbol;
                        owner ??= GetContainingMethodSymbol(node);
                        return owner switch
                        {
                            DSharpNamedTypeSymbol type => type.TypeParameters.FirstOrDefault(p => p.Declaration == typeParameter),
                            DSharpMethodSymbol method => method.TypeParameters.FirstOrDefault(p => p.Declaration == typeParameter),
                            _ => null
                        };
                    }
                case DSharpLocalFunctionStatementNode localFunction:
                    return (GetBinder(node.Parent ?? node) as DSharpBlockBinder)?.FindByDeclaration(localFunction);
                case DSharpVariableDeclaratorNode declarator:
                    {
                        // field declarator: symbol lives in containing type; local declarator: in block binder
                        var typeSymbol = GetContainingTypeSymbol(node);
                        if (typeSymbol != null && GetContainingMethodSymbol(node) == null)
                        {
                            return typeSymbol.GetMemberBySyntax(declarator);
                        }
                        return (GetBinder(node) as DSharpBlockBinder)?.FindByDeclaration(declarator)
                            ?? FindLocalInParentBinders(node);
                    }
                case DSharpParameterNode parameter:
                    return GetContainingMethodSymbol(node)?.Parameters.FirstOrDefault(p => p.Declaration == parameter);
                case DSharpAccessorDeclarationNode accessor:
                    {
                        var member = GetContainingTypeSymbol(node)?.GetMemberBySyntax(accessor.Parent?.Parent ?? accessor);
                        return (accessor.Keyword.TokenKind switch
                        {
                            DSharpTokenKind.Get => (member as DSharpPropertySymbol)?.GetMethod,
                            DSharpTokenKind.Set => (member as DSharpPropertySymbol)?.SetMethod,
                            DSharpTokenKind.Add => (member as DSharpEventSymbol)?.AddMethod,
                            DSharpTokenKind.Remove => (member as DSharpEventSymbol)?.RemoveMethod,
                            _ => null
                        });
                    }
                case DSharpFieldDeclarationNode field:
                    return GetContainingTypeSymbol(node)?.GetMemberBySyntax(field.Declaration.Declarators.Nodes[0]);
                case DSharpMemberDeclarationNode member:
                    return GetContainingTypeSymbol(node)?.GetMemberBySyntax(member);
                default:
                    return null;
            }
        }

        public ImmutableArray<DSharpDiagnosticMessage> GetDiagnostics() => [.. _diagnostics];

        internal void AddDiagnostic(DSharpDiagnosticMessage diagnostic) => _diagnostics.Add(diagnostic);

        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];
        #endregion

        #region Binders
        public DSharpBoundMethodBody BindMethodBody(DSharpMethodSymbol method)
        {
            if (_bodies.TryGetValue(method, out var cached))
            {
                return cached;
            }
            var syntax = method.Declaration?.Body ?? method.LocalDeclaration?.Body;
            var binder = GetBinder(syntax ?? (DSharpSyntaxNode)method.DeclaringSyntaxReferences[0].Node);
            binder.OwnState = new DSharpBindingState();
            DSharpBoundBlockStatement block = syntax switch
            {
                DSharpBlockNode blockNode => binder.BindBlock(blockNode),
                DSharpExpressionNode expression => new([new DSharpBoundReturnStatement(binder.Bind(expression), expression)], expression),
                _ => new([], null)
            };
            var body = new DSharpBoundMethodBody(method, block, binder.State.Locals)
            {
                IsIterator = binder.State.HasYield
            };
            _bodies.Add(method, body);
            foreach (var diagnostic in DSharpFlowAnalysis.Analyze(body))
            {
                Compilation.AddSymbolDiagnostic(diagnostic);
            }
            return body;
        }

        /// <summary>
        /// Get bound expression node (bound tree access for emitter and tooling)
        /// </summary>
        public DSharpBoundExpression GetBoundExpression(DSharpExpressionNode node) => GetBinder(node).Bind(node);

        internal DSharpBinder GetBinder(DSharpSyntaxNode node)
        {
            if (_binders.TryGetValue(node, out var binder))
            {
                return binder;
            }
            binder = CreateBinder(node);
            _binders.Add(node, binder);
            return binder;
        }

        private DSharpBinder CreateBinder(DSharpSyntaxNode node)
        {
            switch (node)
            {
                case DSharpTypeDeclarationNode:
                    {
                        var symbol = GetDeclaredSymbol(node) as DSharpNamedTypeSymbol;
                        var parent = node.Parent == null ? _root : GetBinder(node.Parent);
                        return symbol == null ? parent : new DSharpTypeBinder(symbol, parent);
                    }
                case DSharpBaseMethodDeclarationNode or DSharpLocalFunctionStatementNode or DSharpAccessorDeclarationNode:
                    {
                        var parent = node.Parent == null ? _root : GetBinder(node.Parent);
                        var symbol = GetDeclaredSymbol(node) as DSharpMethodSymbol;
                        return symbol == null ? parent : new DSharpMethodBinder(symbol, parent);
                    }
                case DSharpBlockNode or DSharpForStatementNode or DSharpForEachStatementNode or DSharpCatchClauseNode:
                    {
                        var parent = node.Parent == null ? _root : GetBinder(node.Parent);
                        return new DSharpBlockBinder(parent.ContainingSymbol ?? Compilation.Assembly, SyntaxTree, node, parent);
                    }
                default:
                    return node.Parent == null ? _root : GetBinder(node.Parent);
            }
        }

        private DSharpBindingResult Bind(DSharpExpressionNode node)
        {
            if (_expressions.TryGetValue(node, out var result))
            {
                return result;
            }
            result = GetBinder(node).BindExpression(node);
            _expressions.Add(node, result);
            return result;
        }
        #endregion

        #region Extra
        private DSharpNamedTypeSymbol? GetContainingTypeSymbol(DSharpSyntaxNode node)
            => GetContainingTypeDeclaration(node) is { } declaration ? GetDeclaredSymbol(declaration) as DSharpNamedTypeSymbol : null;

        private static DSharpTypeDeclarationNode? GetContainingTypeDeclaration(DSharpSyntaxNode node)
        {
            var current = node.Parent;
            while (current != null)
            {
                if (current is DSharpTypeDeclarationNode type)
                {
                    return type;
                }
                current = current.Parent;
            }
            return null;
        }

        private DSharpMethodSymbol? GetContainingMethodSymbol(DSharpSyntaxNode node)
        {
            var current = node.Parent;
            while (current != null)
            {
                if (current is DSharpBaseMethodDeclarationNode or DSharpLocalFunctionStatementNode or DSharpAccessorDeclarationNode)
                {
                    return GetDeclaredSymbol(current) as DSharpMethodSymbol;
                }
                current = current.Parent;
            }
            return null;
        }

        private DSharpSymbol? FindLocalInParentBinders(DSharpSyntaxNode node)
        {
            var current = node.Parent;
            while (current != null)
            {
                if (GetBinder(current) is DSharpBlockBinder block && block.FindByDeclaration(node) is { } symbol)
                {
                    return symbol;
                }
                current = current.Parent;
            }
            return null;
        }
        #endregion
    }
}
