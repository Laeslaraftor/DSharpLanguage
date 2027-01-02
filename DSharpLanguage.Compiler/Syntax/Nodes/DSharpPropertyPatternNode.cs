namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Property pattern ({ A: 1, B: 2 })
    /// </summary>
    public sealed class DSharpPropertyPatternNode(DSharpTokenNode open,
                                                  DSharpSeparatedListNode<DSharpSubpatternNode> subpatterns,
                                                  DSharpTokenNode close)
        : DSharpPatternNode(DSharpSyntaxKind.PropertyPattern)
    {
        public DSharpTokenNode OpenBrace { get; } = open;
        public DSharpSeparatedListNode<DSharpSubpatternNode> Subpatterns { get; } = subpatterns;
        public DSharpTokenNode CloseBrace { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBrace, Subpatterns, CloseBrace]);
    }
}
