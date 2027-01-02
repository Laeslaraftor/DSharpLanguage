namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// throw statement
    /// </summary>
    public sealed class DSharpThrowStatementNode(DSharpTokenNode keyword, DSharpExpressionNode? expression, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.ThrowStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpExpressionNode? Expression { get; } = expression;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Expression, Semicolon]);
    }
}
