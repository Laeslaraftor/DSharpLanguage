namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Block of statements
    /// </summary>
    public sealed class DSharpBlockNode(DSharpTokenNode open, DSharpSyntaxListNode<DSharpStatementNode> statements, DSharpTokenNode close)
        : DSharpStatementNode(DSharpSyntaxKind.Block)
    {
        public DSharpTokenNode OpenBrace { get; } = open;
        public DSharpSyntaxListNode<DSharpStatementNode> Statements { get; } = statements;
        public DSharpTokenNode CloseBrace { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBrace, Statements, CloseBrace]);
    }
}
