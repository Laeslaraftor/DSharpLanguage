namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Argument list with brackets or parens
    /// </summary>
    public sealed class DSharpArgumentListNode(DSharpTokenNode open,
                                               DSharpSeparatedListNode<DSharpExpressionNode> arguments,
                                               DSharpTokenNode close)
        : DSharpSyntaxNode(DSharpSyntaxKind.ArgumentList)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpSeparatedListNode<DSharpExpressionNode> Arguments { get; } = arguments;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Arguments, CloseToken]);
    }
}
