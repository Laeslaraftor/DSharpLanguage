namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// typeof(T)
    /// </summary>
    public sealed class DSharpTypeOfExpressionNode(DSharpTokenNode keyword, DSharpTokenNode open, DSharpTypeNode type, DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.TypeOfExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Type, CloseToken]);
    }
}
