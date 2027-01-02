namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// return statement
    /// </summary>
    public sealed class DSharpReturnStatementNode(DSharpTokenNode keyword, DSharpExpressionNode? expression, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.ReturnStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpExpressionNode? Expression { get; } = expression;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Expression, Semicolon]);
    }
}
