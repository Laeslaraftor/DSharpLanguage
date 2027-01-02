namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// unsafe block statement
    /// </summary>
    public sealed class DSharpUnsafeStatementNode(DSharpTokenNode keyword, DSharpBlockNode body) : DSharpStatementNode(DSharpSyntaxKind.UnsafeStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpBlockNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Body]);
    }
}
