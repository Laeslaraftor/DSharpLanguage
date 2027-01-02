namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// foreach statement
    /// </summary>
    public sealed class DSharpForEachStatementNode(DSharpTokenNode keyword,
                                                   DSharpTokenNode open,
                                                   DSharpTypeNode? type,
                                                   DSharpTokenNode name,
                                                   DSharpTokenNode inKeyword,
                                                   DSharpExpressionNode expression,
                                                   DSharpTokenNode close,
                                                   DSharpStatementNode body)
        : DSharpStatementNode(DSharpSyntaxKind.ForEachStatement)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpTypeNode? Type { get; } = type;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode InKeyword { get; } = inKeyword;
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode CloseToken { get; } = close;
        public DSharpStatementNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, OpenToken, Type, Name, InKeyword, Expression, CloseToken, Body]);
    }
}
