namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Conditional expression (c ? t : f)
    /// </summary>
    public sealed class DSharpConditionalExpressionNode(DSharpExpressionNode condition,
                                                        DSharpTokenNode question,
                                                        DSharpExpressionNode whenTrue,
                                                        DSharpTokenNode colon,
                                                        DSharpExpressionNode whenFalse)
        : DSharpExpressionNode(DSharpSyntaxKind.ConditionalExpression)
    {
        public DSharpExpressionNode Condition { get; } = condition;
        public DSharpTokenNode QuestionToken { get; } = question;
        public DSharpExpressionNode WhenTrue { get; } = whenTrue;
        public DSharpTokenNode ColonToken { get; } = colon;
        public DSharpExpressionNode WhenFalse { get; } = whenFalse;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Condition, QuestionToken, WhenTrue, ColonToken, WhenFalse]);
    }
}
