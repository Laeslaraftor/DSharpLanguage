namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// sizeof(T)
    /// </summary>
    public sealed class DSharpSizeOfExpressionNode(DSharpTokenNode keyword, DSharpTokenNode open, DSharpTypeNode type, DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.SizeOfExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Type, CloseToken]);
    }
}
