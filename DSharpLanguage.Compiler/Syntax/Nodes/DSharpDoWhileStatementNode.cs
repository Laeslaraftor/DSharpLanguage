namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// do-while statement
    /// </summary>
    public sealed class DSharpDoWhileStatementNode(DSharpTokenNode doKeyword,
                                                   DSharpStatementNode body,
                                                   DSharpTokenNode whileKeyword,
                                                   DSharpTokenNode open,
                                                   DSharpExpressionNode condition,
                                                   DSharpTokenNode close,
                                                   DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.DoWhileStatement)
    {
        public DSharpTokenNode DoKeyword { get; } = doKeyword;
        public DSharpStatementNode Body { get; } = body;
        public DSharpTokenNode WhileKeyword { get; } = whileKeyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Condition { get; } = condition;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([DoKeyword, Body, WhileKeyword, OpenToken, Condition, CloseToken, Semicolon]);
    }
}
