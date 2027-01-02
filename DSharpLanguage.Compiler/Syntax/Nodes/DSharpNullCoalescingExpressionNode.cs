namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Null coalescing expression (a ?? b)
    /// </summary>
    public sealed class DSharpNullCoalescingExpressionNode(DSharpExpressionNode left, DSharpTokenNode operatorToken, DSharpExpressionNode right)
        : DSharpExpressionNode(DSharpSyntaxKind.NullCoalescingExpression)
    {
        public DSharpExpressionNode Left { get; } = left;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;
        public DSharpExpressionNode Right { get; } = right;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Left, OperatorToken, Right]);
    }
}
