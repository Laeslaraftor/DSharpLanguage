namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// if statement with optional else
    /// </summary>
    public sealed class DSharpIfStatementNode(DSharpTokenNode keyword,
                                              DSharpTokenNode open,
                                              DSharpExpressionNode condition,
                                              DSharpTokenNode close,
                                              DSharpStatementNode then,
                                              DSharpTokenNode? elseKeyword,
                                              DSharpStatementNode? otherwise)
        : DSharpStatementNode(DSharpSyntaxKind.IfStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpExpressionNode Condition { get; } = condition;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpStatementNode Then { get; } = then;
        public DSharpTokenNode? ElseKeyword { get; } = elseKeyword;
        public DSharpStatementNode? Otherwise { get; } = otherwise;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Condition, CloseToken, Then, ElseKeyword, Otherwise]);
    }

}
