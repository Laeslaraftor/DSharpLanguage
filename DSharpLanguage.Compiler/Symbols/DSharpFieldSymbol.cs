using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Field symbol. One symbol per declarator
    /// </summary>
    public sealed class DSharpFieldSymbol : DSharpSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Field;
        public DSharpNamedTypeSymbol ContainingTypeSymbol { get; }
        public override DSharpSymbol? ContainingSymbol => ContainingTypeSymbol;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        public override DSharpAccessibility DeclaredAccessibility { get; }
        public override bool IsStatic { get; }
        public override bool IsSealed => IsReadOnly;
        public bool IsReadOnly { get; }
        public bool IsEnumMember { get; }
        public bool IsBackingField { get; }
        public DSharpExpressionNode? ConstantValueSyntax { get; }
        public override bool IsImplicitlyDeclared => _isImplicitlyDeclared;

        private readonly DSharpTypeNode? _typeSyntax;
        private readonly DSharpSyntaxTree _tree;
        private readonly DSharpSyntaxListNode<DSharpAttributeListNode>? _attributes;
        private readonly bool _isImplicitlyDeclared;

        internal DSharpFieldSymbol(DSharpNamedTypeSymbol containingType, DSharpSyntaxTree tree, DSharpSyntaxNode declaration,
            string name, DSharpTypeNode? typeSyntax, DSharpAccessibility accessibility, bool isStatic, bool isReadOnly,
            bool isEnumMember, bool isBackingField, DSharpExpressionNode? constantValue,
            DSharpSyntaxListNode<DSharpAttributeListNode>? attributes = null) : base(containingType.Compilation, name)
        {
            ContainingTypeSymbol = containingType;
            _tree = tree;
            _typeSyntax = typeSyntax;
            _attributes = attributes;
            DeclaringSyntaxReferences = [new(tree, declaration)];
            DeclaredAccessibility = accessibility;
            IsStatic = isStatic || isEnumMember;
            IsReadOnly = isReadOnly || isEnumMember;
            IsEnumMember = isEnumMember;
            IsBackingField = isBackingField;
            ConstantValueSyntax = constantValue;
            _isImplicitlyDeclared = isBackingField;
        }

        public DSharpTypeSymbol Type
        {
            get
            {
                if (field == null)
                {
                    if (IsEnumMember)
                    {
                        field = ContainingTypeSymbol;
                    }
                    else
                    {
                        var resolved = _typeSyntax == null
                            ? new DSharpErrorTypeSymbol(Compilation, "<unknown>")
                            : new DSharpTypeResolver(ContainingTypeSymbol).Resolve(_typeSyntax);
                        field = ContainingTypeSymbol.Substitution.Substitute(resolved);
                    }
                }
                return field;
            }
        }

        private ImmutableArray<DSharpAttributeData> _attributesArray;

        public override ImmutableArray<DSharpAttributeData> GetAttributes()
        {
            if (_attributesArray.IsDefault)
            {
                _attributesArray = _attributes == null ? [] : DSharpSymbolFactory.CreateAttributes(Compilation, _tree, _attributes, new DSharpTypeResolver(ContainingTypeSymbol));
            }
            return _attributesArray;
        }

        public override string ToDisplayString() => Type.ToDisplayString() + " " + ContainingTypeSymbol.ToDisplayString() + "." + Name;
    }
}
