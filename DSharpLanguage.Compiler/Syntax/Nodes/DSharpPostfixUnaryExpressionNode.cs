namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Postfix unary expression (x++, x--)
    /// </summary>
    public sealed class DSharpPostfixUnaryExpressionNode(DSharpExpressionNode operand, DSharpTokenNode operatorToken)
        : DSharpExpressionNode(DSharpSyntaxKind.PostfixUnaryExpression)
    {
        public DSharpExpressionNode Operand { get; } = operand;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Operand, OperatorToken]);
    }
}
