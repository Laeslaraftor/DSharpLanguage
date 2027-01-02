namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Collection expression ([a, b, c])
    /// </summary>
    public sealed class DSharpCollectionExpressionNode(DSharpTokenNode open,
        DSharpSeparatedListNode<DSharpExpressionNode> elements,
        DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.CollectionExpression)
    {
        public DSharpTokenNode OpenBracket { get; } = open;
        public DSharpSeparatedListNode<DSharpExpressionNode> Elements { get; } = elements;
        public DSharpTokenNode CloseBracket { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBracket, Elements, CloseBracket]);
    }
}
