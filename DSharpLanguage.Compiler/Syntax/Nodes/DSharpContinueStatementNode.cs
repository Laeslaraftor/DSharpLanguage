namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// continue statement
    /// </summary>
    public sealed class DSharpContinueStatementNode(DSharpTokenNode keyword, DSharpTokenNode semicolon) : DSharpStatementNode(DSharpSyntaxKind.ContinueStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Semicolon]);
    }
}
