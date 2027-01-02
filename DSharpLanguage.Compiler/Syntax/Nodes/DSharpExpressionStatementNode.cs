namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Expression statement
    /// </summary>
    public sealed class DSharpExpressionStatementNode(DSharpExpressionNode expression, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.ExpressionStatement)
    {
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Expression, Semicolon]);
    }
}
