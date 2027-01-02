using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Property symbol (including indexers)
    /// </summary>
    public sealed class DSharpPropertySymbol : DSharpSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Property;
        public DSharpNamedTypeSymbol ContainingTypeSymbol { get; }
        public override DSharpSymbol? ContainingSymbol => ContainingTypeSymbol;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        public override DSharpAccessibility DeclaredAccessibility { get; }
        public override bool IsStatic { get; }
        public override bool IsVirtual { get; }
        public override bool IsOverride { get; }
        public override bool IsAbstract { get; }
        public override bool IsSealed { get; }
        public bool IsIndexer { get; }
        public override string MetadataName => IsIndexer ? "Item" : Name;

        public DSharpMethodSymbol? GetMethod { get; internal set; }
        public DSharpMethodSymbol? SetMethod { get; internal set; }
        public ImmutableArray<DSharpParameterSymbol> Parameters => IsIndexer ? (SetMethod ?? GetMethod)?.Parameters ?? [] : [];

        private readonly DSharpTypeNode _typeSyntax;
        private readonly DSharpMemberDeclarationNode _declaration;
        private readonly DSharpSyntaxTree _tree;

        internal DSharpPropertySymbol(DSharpNamedTypeSymbol containingType, DSharpSyntaxTree tree,
            DSharpMemberDeclarationNode declaration, string name, DSharpTypeNode typeSyntax, bool isIndexer)
            : base(containingType.Compilation, name)
        {
            ContainingTypeSymbol = containingType;
            _typeSyntax = typeSyntax;
            _declaration = declaration;
            _tree = tree;
            IsIndexer = isIndexer;
            DeclaringSyntaxReferences = [new(tree, declaration)];
            DeclaredAccessibility = DSharpSymbolFactory.GetAccessibility(declaration.Modifiers, DSharpAccessibility.Private);
            IsStatic = declaration.IsStatic;
            IsVirtual = declaration.HasModifier(DSharpTokenKind.Virtual);
            IsOverride = declaration.HasModifier(DSharpTokenKind.Override);
            IsAbstract = declaration.IsAbstract;
            IsSealed = declaration.IsSealed;
        }

        public DSharpTypeSymbol Type
        {
            get
            {
                if (field == null)
                {
                    var resolved = new DSharpTypeResolver(ContainingTypeSymbol).Resolve(_typeSyntax);
                    field = ContainingTypeSymbol.Substitution.Substitute(resolved);
                }
                return field;
            }
        }

        private ImmutableArray<DSharpAttributeData> _attributes;

        public override ImmutableArray<DSharpAttributeData> GetAttributes()
        {
            if (_attributes.IsDefault)
            {
                _attributes = DSharpSymbolFactory.CreateAttributes(Compilation, _tree, _declaration.AttributeLists, new DSharpTypeResolver(ContainingTypeSymbol));
            }
            return _attributes;
        }

        public override string ToDisplayString() => Type.ToDisplayString() + " " + ContainingTypeSymbol.ToDisplayString() + "." + Name +
            (IsIndexer ? "[" + string.Join(", ", Parameters.Select(static p => p.Type.ToDisplayString())) + "]" : "");
    }
}
