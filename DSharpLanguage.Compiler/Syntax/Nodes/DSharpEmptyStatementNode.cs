namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Empty statement (;)
    /// </summary>
    public sealed class DSharpEmptyStatementNode(DSharpTokenNode semicolon) : DSharpStatementNode(DSharpSyntaxKind.EmptyStatement)
    {
        public DSharpTokenNode Semicolon { get; } = semicolon;
        public override bool IsMissing => Semicolon.IsMissing;
        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Semicolon]);
    }
}
