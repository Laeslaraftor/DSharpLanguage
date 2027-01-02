namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// nameof(expression)
    /// </summary>
    public sealed class DSharpNameOfExpressionNode(DSharpTokenNode keyword, DSharpTokenNode open, DSharpExpressionNode expression, DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.NameOfExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Expression, CloseToken]);
    }
}
