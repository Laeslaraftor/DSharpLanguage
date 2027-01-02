namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Generic constraint clause (where T : struct, new())
    /// </summary>
    public sealed class DSharpWhereClauseNode(DSharpTokenNode keyword, DSharpTokenNode name, DSharpTokenNode colon, DSharpSeparatedListNode<DSharpSyntaxNode> constraints)
        : DSharpSyntaxNode(DSharpSyntaxKind.WhereClause)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode ColonToken { get; } = colon;
        /// <summary>
        /// Types or 'new()' / 'struct' / 'notnull' tokens wrapped into nodes
        /// </summary>
        public DSharpSeparatedListNode<DSharpSyntaxNode> Constraints { get; } = constraints;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, Name, ColonToken, Constraints]);
    }
}
