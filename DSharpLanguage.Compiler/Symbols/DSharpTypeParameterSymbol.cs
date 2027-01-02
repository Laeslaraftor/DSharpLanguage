using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Type parameter symbol. Constraints are resolved lazily with resolver of the owner (type or method)
    /// </summary>
    public sealed class DSharpTypeParameterSymbol : DSharpTypeSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.TypeParameter;
        public DSharpSymbol Owner { get; }
        public int Ordinal { get; }
        public DSharpTypeParameterNode Declaration { get; }
        public override DSharpSymbol? ContainingSymbol => Owner;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        public override bool IsValueType => HasValueTypeConstraint;
        public bool IsMethodTypeParameter => Owner is DSharpMethodSymbol;

        public bool HasValueTypeConstraint { get { EnsureConstraints(); return _hasValueTypeConstraint; } }
        public bool HasNotNullConstraint { get { EnsureConstraints(); return _hasNotNullConstraint; } }
        public bool HasConstructorConstraint { get { EnsureConstraints(); return _hasConstructorConstraint; } }
        public ImmutableArray<DSharpTypeSymbol> ConstraintTypes { get { EnsureConstraints(); return _constraintTypes; } }

        private bool _hasValueTypeConstraint;
        private bool _hasNotNullConstraint;
        private bool _hasConstructorConstraint;
        private ImmutableArray<DSharpTypeSymbol> _constraintTypes = [];
        private bool _constraintsResolved;
        private readonly object _lock = new();
        private ImmutableArray<DSharpAttributeData> _attributes;

        internal DSharpTypeParameterSymbol(DSharpNamedTypeSymbol owner, DSharpTypeParameterNode declaration, int ordinal)
            : base(owner.Compilation, declaration.NameText)
        {
            Owner = owner;
            Ordinal = ordinal;
            Declaration = declaration;
            DeclaringSyntaxReferences = [new(owner.DeclarationEntries[0].Tree, declaration)];
        }

        internal DSharpTypeParameterSymbol(DSharpMethodSymbol owner, DSharpTypeParameterNode declaration, int ordinal, DSharpSyntaxTree tree)
            : base(owner.Compilation, declaration.NameText)
        {
            Owner = owner;
            Ordinal = ordinal;
            Declaration = declaration;
            DeclaringSyntaxReferences = [new(tree, declaration)];
        }

        public override ImmutableArray<DSharpAttributeData> GetAttributes()
        {
            if (_attributes.IsDefault)
            {
                var reference = DeclaringSyntaxReferences[0];
                _attributes = DSharpSymbolFactory.CreateAttributes(Compilation, reference.Tree, Declaration.AttributeLists, CreateResolver());
            }
            return _attributes;
        }

        private DSharpTypeResolver CreateResolver() => Owner switch
        {
            DSharpNamedTypeSymbol type => new(type),
            DSharpMethodSymbol method => method.CreateResolver(),
            _ => new(Compilation)
        };

        private void EnsureConstraints()
        {
            if (_constraintsResolved)
            {
                return;
            }
            lock (_lock)
            {
                if (_constraintsResolved)
                {
                    return;
                }
                _constraintsResolved = true;
                IEnumerable<DSharpWhereClauseNode> clauses = Owner switch
                {
                    DSharpNamedTypeSymbol type => type.DeclarationEntries.SelectMany(static e => e.Declaration.ConstraintClauses.Nodes),
                    DSharpMethodSymbol method => method.ConstraintClauses,
                    _ => []
                };
                var resolver = CreateResolver();
                List<DSharpTypeSymbol> types = [];
                foreach (var clause in clauses.Where(c => c.Name.ValueText == Name))
                {
                    foreach (var constraint in clause.Constraints.Nodes)
                    {
                        switch (constraint)
                        {
                            case DSharpNameTypeNode { Name.TokenKind: DSharpTokenKind.Struct }:
                                _hasValueTypeConstraint = true;
                                break;
                            case DSharpNameTypeNode { Name.TokenKind: DSharpTokenKind.NotNull }:
                                _hasNotNullConstraint = true;
                                break;
                            case DSharpObjectCreationExpressionNode:
                                _hasConstructorConstraint = true;
                                break;
                            case DSharpTypeNode type:
                                types.Add(resolver.Resolve(type));
                                break;
                        }
                    }
                }
                _constraintTypes = [.. types];
            }
        }
    }
}
