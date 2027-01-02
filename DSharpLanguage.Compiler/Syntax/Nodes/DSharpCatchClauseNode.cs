namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// catch clause with optional exception declaration
    /// </summary>
    public sealed class DSharpCatchClauseNode(DSharpTokenNode keyword,
                                              DSharpTokenNode? open,
                                              DSharpTypeNode? type,
                                              DSharpTokenNode? name,
                                              DSharpTokenNode? close,
                                              DSharpBlockNode body)
        : DSharpSyntaxNode(DSharpSyntaxKind.CatchClause)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode? OpenToken { get; } = open;
        public DSharpTypeNode? Type { get; } = type;
        public DSharpTokenNode? Name { get; } = name;
        public DSharpTokenNode? CloseToken { get; } = close;
        public DSharpBlockNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Type, Name, CloseToken, Body]);
    }
}
