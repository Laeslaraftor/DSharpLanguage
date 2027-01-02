namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// break statement
    /// </summary>
    public sealed class DSharpBreakStatementNode(DSharpTokenNode keyword, DSharpTokenNode semicolon) : DSharpStatementNode(DSharpSyntaxKind.BreakStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Semicolon]);
    }
}
