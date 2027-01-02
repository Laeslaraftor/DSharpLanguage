namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// out argument expression (out x, out var x, out int x)
    /// </summary>
    public sealed class DSharpOutExpressionNode(DSharpTokenNode keyword, DSharpTypeNode? type, DSharpExpressionNode expression)
        : DSharpExpressionNode(DSharpSyntaxKind.OutExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTypeNode? Type { get; } = type;
        public DSharpExpressionNode Expression { get; } = expression;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Type, Expression]);
    }
}
