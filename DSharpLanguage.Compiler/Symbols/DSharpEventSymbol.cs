using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Event symbol
    /// </summary>
    public sealed class DSharpEventSymbol : DSharpSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Event;
        public DSharpNamedTypeSymbol ContainingTypeSymbol { get; }
        public override DSharpSymbol? ContainingSymbol => ContainingTypeSymbol;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        public override DSharpAccessibility DeclaredAccessibility { get; }
        public override bool IsStatic { get; }
        public DSharpMethodSymbol? AddMethod { get; internal set; }
        public DSharpMethodSymbol? RemoveMethod { get; internal set; }

        private readonly DSharpEventDeclarationNode _declaration;
        private readonly DSharpSyntaxTree _tree;

        internal DSharpEventSymbol(DSharpNamedTypeSymbol containingType, DSharpSyntaxTree tree, DSharpEventDeclarationNode declaration)
            : base(containingType.Compilation, declaration.Name.ValueText)
        {
            ContainingTypeSymbol = containingType;
            _declaration = declaration;
            _tree = tree;
            DeclaringSyntaxReferences = [new(tree, declaration)];
            DeclaredAccessibility = DSharpSymbolFactory.GetAccessibility(declaration.Modifiers, DSharpAccessibility.Private);
            IsStatic = declaration.IsStatic;
        }

        public DSharpTypeSymbol Type
        {
            get
            {
                if (field == null)
                {
                    var resolved = new DSharpTypeResolver(ContainingTypeSymbol).Resolve(_declaration.Type);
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
    }
}
