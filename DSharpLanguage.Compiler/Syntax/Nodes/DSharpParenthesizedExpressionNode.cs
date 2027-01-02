namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Parenthesized expression
    /// </summary>
    public sealed class DSharpParenthesizedExpressionNode(DSharpTokenNode open, DSharpExpressionNode expression, DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.ParenthesizedExpression)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Expression, CloseToken]);
    }
}
