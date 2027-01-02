namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// yield return statement
    /// </summary>
    public sealed class DSharpYieldReturnStatementNode(DSharpTokenNode yield, DSharpTokenNode @return, DSharpExpressionNode expression, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.YieldReturnStatement)
    {
        public DSharpTokenNode YieldKeyword { get; } = yield;
        public DSharpTokenNode ReturnKeyword { get; } = @return;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([YieldKeyword, ReturnKeyword, Expression, Semicolon]);
    }
}
