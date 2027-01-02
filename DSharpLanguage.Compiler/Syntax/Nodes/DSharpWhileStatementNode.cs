namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// while statement
    /// </summary>
    public sealed class DSharpWhileStatementNode(DSharpTokenNode keyword, DSharpTokenNode open, DSharpExpressionNode condition, DSharpTokenNode close, DSharpStatementNode body)
        : DSharpStatementNode(DSharpSyntaxKind.WhileStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Condition { get; } = condition;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpStatementNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Condition, CloseToken, Body]);
    }
}
