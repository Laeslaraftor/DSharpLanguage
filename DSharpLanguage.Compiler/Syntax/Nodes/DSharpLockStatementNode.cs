namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// lock statement
    /// </summary>
    public sealed class DSharpLockStatementNode(DSharpTokenNode keyword, DSharpTokenNode open, DSharpExpressionNode expression, DSharpTokenNode close, DSharpStatementNode body)
        : DSharpStatementNode(DSharpSyntaxKind.LockStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpStatementNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Expression, CloseToken, Body]);
    }
}
