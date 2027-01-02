namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// switch statement
    /// </summary>
    public sealed class DSharpSwitchStatementNode(DSharpTokenNode keyword,
                                                  DSharpTokenNode open,
                                                  DSharpExpressionNode expression,
                                                  DSharpTokenNode close,
                                                  DSharpTokenNode openBrace,
                                                  DSharpSyntaxListNode<DSharpSwitchSectionNode> sections,
                                                  DSharpTokenNode closeBrace)
        : DSharpStatementNode(DSharpSyntaxKind.SwitchStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpTokenNode OpenBrace { get; } = openBrace;
        public DSharpSyntaxListNode<DSharpSwitchSectionNode> Sections { get; } = sections;
        public DSharpTokenNode CloseBrace { get; } = closeBrace;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Expression, CloseToken, OpenBrace, Sections, CloseBrace]);
    }
}
