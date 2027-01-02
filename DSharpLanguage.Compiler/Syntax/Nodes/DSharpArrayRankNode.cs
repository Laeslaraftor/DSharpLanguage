namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Array rank specifier with optional sizes ([] or [expr, expr])
    /// </summary>
    public sealed class DSharpArrayRankNode(DSharpTokenNode open,
        DSharpSeparatedListNode<DSharpExpressionNode>? sizes,
        DSharpTokenNode close)
        : DSharpSyntaxNode(DSharpSyntaxKind.ArrayRankSpecifier)
    {
        public DSharpTokenNode OpenBracket { get; } = open;
        public DSharpSeparatedListNode<DSharpExpressionNode>? Sizes { get; } = sizes;
        public DSharpTokenNode CloseBracket { get; } = close;
        public int Rank => Sizes?.Count ?? 1;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBracket, Sizes, CloseBracket]);
    }
}
