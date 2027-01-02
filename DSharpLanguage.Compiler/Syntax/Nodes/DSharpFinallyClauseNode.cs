namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// finally clause
    /// </summary>
    public sealed class DSharpFinallyClauseNode(DSharpTokenNode keyword, DSharpBlockNode body) : DSharpSyntaxNode(DSharpSyntaxKind.FinallyClause)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpBlockNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Body]);
    }
}
