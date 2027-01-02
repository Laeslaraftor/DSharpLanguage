namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// try-catch-finally statement
    /// </summary>
    public sealed class DSharpTryStatementNode(DSharpTokenNode keyword,
                                               DSharpBlockNode body,
                                               DSharpSyntaxListNode<DSharpCatchClauseNode> catches,
                                               DSharpFinallyClauseNode? finallyClause)
        : DSharpStatementNode(DSharpSyntaxKind.TryStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpBlockNode Body { get; } = body;
        public DSharpSyntaxListNode<DSharpCatchClauseNode> Catches { get; } = catches;
        public DSharpFinallyClauseNode? Finally { get; } = finallyClause;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Body, Catches, Finally]);
    }
}
