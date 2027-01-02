namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// using statement (with block or declaration form)
    /// </summary>
    public sealed class DSharpUsingStatementNode(DSharpTokenNode keyword,
                                                 DSharpTokenNode? open,
                                                 DSharpSyntaxNode resource,
                                                 DSharpTokenNode? close,
                                                 DSharpStatementNode? body)
        : DSharpStatementNode(DSharpSyntaxKind.UsingStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode? OpenToken { get; } = open;
        /// <summary>
        /// Variable declaration or expression
        /// </summary>
        public DSharpSyntaxNode Resource { get; } = resource;
        public DSharpTokenNode? CloseToken { get; } = close;
        public DSharpStatementNode? Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Resource, CloseToken, Body]);
    }
}
