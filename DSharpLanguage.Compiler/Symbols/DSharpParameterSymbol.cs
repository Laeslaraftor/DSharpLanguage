using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Parameter symbol. Type is resolved lazily with substitution of containing method
    /// </summary>
    public sealed class DSharpParameterSymbol(DSharpMethodSymbol method, DSharpParameterNode declaration, int ordinal)
        : DSharpSymbol(method.Compilation, declaration.Name.ValueText)
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Parameter;
        public DSharpMethodSymbol ContainingMethod { get; } = method;
        public DSharpParameterNode Declaration { get; } = declaration;
        public int Ordinal { get; } = ordinal;
        public override DSharpSymbol? ContainingSymbol => ContainingMethod;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [new(ContainingMethod.Tree, Declaration)];

        public DSharpRefKind RefKind => _refKind ??= GetRefKind();
        public bool HasExplicitDefaultValue => Declaration.DefaultValue != null;
        public DSharpExpressionNode? DefaultValueSyntax => Declaration.DefaultValue;

        private DSharpRefKind? _refKind;

        public DSharpTypeSymbol Type
        {
            get
            {
                if (field == null)
                {
                    var resolved = Declaration.Type == null
                        ? new DSharpErrorTypeSymbol(Compilation, "<untyped>")
                        : ContainingMethod.CreateResolver().Resolve(Declaration.Type);
                    field = ContainingMethod.Substitution.Substitute(resolved);
                }
                return field;
            }
        }

        private DSharpRefKind GetRefKind()
        {
            foreach (var modifier in Declaration.Modifiers.Nodes)
            {
                switch (modifier.TokenKind)
                {
                    case DSharpTokenKind.Ref: return DSharpRefKind.Ref;
                    case DSharpTokenKind.Out: return DSharpRefKind.Out;
                    case DSharpTokenKind.This: return DSharpRefKind.This;
                    case DSharpTokenKind.Params: return DSharpRefKind.Params;
                }
            }
            return DSharpRefKind.None;
        }

        public override string ToDisplayString() => (RefKind == DSharpRefKind.None ? "" : RefKind.ToString().ToLower() + " ") + Type.ToDisplayString() + " " + Name;
    }

}
