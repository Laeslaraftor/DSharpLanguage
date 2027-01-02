namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Safe cast expression (x as T)
    /// </summary>
    public sealed class DSharpAsExpressionNode(DSharpExpressionNode expression, DSharpTokenNode asToken, DSharpTypeNode type)
        : DSharpExpressionNode(DSharpSyntaxKind.AsExpression)
    {
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode AsToken { get; } = asToken;
        public DSharpTypeNode Type { get; } = type;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Expression, AsToken, Type]);
    }
}
