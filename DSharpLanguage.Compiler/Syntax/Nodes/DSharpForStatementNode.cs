namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// for statement
    /// </summary>
    public sealed class DSharpForStatementNode(DSharpTokenNode keyword,
                                               DSharpTokenNode open,
                                               DSharpSyntaxNode? initializer,
                                               DSharpTokenNode firstSemicolon,
                                               DSharpExpressionNode? condition,
                                               DSharpTokenNode secondSemicolon,
                                               DSharpSeparatedListNode<DSharpExpressionNode>? incrementors,
                                               DSharpTokenNode close,
                                               DSharpStatementNode body)
        : DSharpStatementNode(DSharpSyntaxKind.ForStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpSyntaxNode? Initializer { get; } = initializer;
        public DSharpTokenNode FirstSemicolon { get; } = firstSemicolon;
        public DSharpExpressionNode? Condition { get; } = condition;
        public DSharpTokenNode SecondSemicolon { get; } = secondSemicolon;
        public DSharpSeparatedListNode<DSharpExpressionNode>? Incrementors { get; } = incrementors;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpStatementNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([Keyword, OpenToken, Initializer, FirstSemicolon, Condition, SecondSemicolon, Incrementors, CloseToken, Body]);
    }
}
