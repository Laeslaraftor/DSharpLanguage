namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Type argument list (&lt;T, U&gt;). Close token is single '&gt;' even when source contains '&gt;&gt;'
    /// </summary>
    public sealed class DSharpTypeArgumentListNode(DSharpTokenNode open,
                                                   DSharpSeparatedListNode<DSharpTypeNode> arguments,
                                                   DSharpTokenNode close)
        : DSharpSyntaxNode(DSharpSyntaxKind.TypeArgumentList)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpSeparatedListNode<DSharpTypeNode> Arguments { get; } = arguments;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Arguments, CloseToken]);
    }
}
