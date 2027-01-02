namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// ref argument expression
    /// </summary>
    public sealed class DSharpRefExpressionNode(DSharpTokenNode keyword, DSharpExpressionNode expression)
        : DSharpExpressionNode(DSharpSyntaxKind.RefExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpExpressionNode Expression { get; } = expression;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Expression]);
    }
}
