using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Simple or predefined type name with optional type arguments (int, string, var, List&lt;T&gt;)
    /// </summary>
    public sealed class DSharpNameTypeNode(DSharpTokenNode name, DSharpTypeArgumentListNode? typeArguments)
        : DSharpTypeNode(DSharpSyntaxKind.NameType)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTypeArgumentListNode? TypeArguments { get; } = typeArguments;
        public string NameText => Name.ValueText;
        public bool IsVar => Name.TokenKind == DSharpTokenKind.Var;
        public bool IsPredefined => Name.TokenKind.IsKeyword() && Name.TokenKind != DSharpTokenKind.Var;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name, TypeArguments]);
    }
}
