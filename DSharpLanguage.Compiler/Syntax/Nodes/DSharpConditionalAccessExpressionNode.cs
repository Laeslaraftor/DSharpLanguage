namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Conditional member access (a?.b)
    /// </summary>
    public sealed class DSharpConditionalAccessExpressionNode(DSharpExpressionNode target, DSharpTokenNode operatorToken, DSharpExpressionNode whenNotNull)
        : DSharpExpressionNode(DSharpSyntaxKind.ConditionalAccessExpression)
    {
        public DSharpExpressionNode Target { get; } = target;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;
        public DSharpExpressionNode WhenNotNull { get; } = whenNotNull;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Target, OperatorToken, WhenNotNull]);
    }
}
