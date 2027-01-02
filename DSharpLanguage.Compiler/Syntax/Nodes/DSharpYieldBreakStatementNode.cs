namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// yield break statement
    /// </summary>
    public sealed class DSharpYieldBreakStatementNode(DSharpTokenNode yield, DSharpTokenNode @break, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.YieldBreakStatement)
    {
        public DSharpTokenNode YieldKeyword { get; } = yield;
        public DSharpTokenNode BreakKeyword { get; } = @break;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([YieldKeyword, BreakKeyword, Semicolon]);
    }
}
