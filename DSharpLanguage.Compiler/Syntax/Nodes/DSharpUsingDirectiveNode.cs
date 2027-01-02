namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// using Namespace; or using static Type;
    /// </summary>
    public sealed class DSharpUsingDirectiveNode(DSharpTokenNode usingKeyword,
        DSharpTokenNode? staticKeyword,
        DSharpTypeNode name,
        DSharpTokenNode semicolon) : DSharpSyntaxNode(DSharpSyntaxKind.UsingDirective)
    {
        public DSharpTokenNode UsingKeyword { get; } = usingKeyword;
        public DSharpTokenNode? StaticKeyword { get; } = staticKeyword;
        public DSharpTypeNode Name { get; } = name;
        public DSharpTokenNode Semicolon { get; } = semicolon;
        public bool IsStatic => StaticKeyword != null;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([UsingKeyword, StaticKeyword, Name, Semicolon]);
    }
}
