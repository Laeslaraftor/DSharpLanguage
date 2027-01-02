namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// throw expression
    /// </summary>
    public sealed class DSharpThrowExpressionNode(DSharpTokenNode keyword, DSharpExpressionNode? expression)
        : DSharpExpressionNode(DSharpSyntaxKind.ThrowExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpExpressionNode? Expression { get; } = expression;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Expression]);
    }
}
