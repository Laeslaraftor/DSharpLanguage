namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Cast expression ((T)expr)
    /// </summary>
    public sealed class DSharpCastExpressionNode(DSharpTokenNode open, DSharpTypeNode type, DSharpTokenNode close, DSharpExpressionNode expression)
        : DSharpExpressionNode(DSharpSyntaxKind.CastExpression)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpExpressionNode Expression { get; } = expression;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Type, CloseToken, Expression]);
    }
}
