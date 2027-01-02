namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Prefix unary expression (-x, !x, ++x, &amp;x, *x, ~x, await x)
    /// </summary>
    public sealed class DSharpPrefixUnaryExpressionNode(DSharpTokenNode operatorToken, DSharpExpressionNode operand)
        : DSharpExpressionNode(DSharpSyntaxKind.PrefixUnaryExpression)
    {
        public DSharpTokenNode OperatorToken { get; } = operatorToken;
        public DSharpExpressionNode Operand { get; } = operand;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OperatorToken, Operand]);
    }
}
