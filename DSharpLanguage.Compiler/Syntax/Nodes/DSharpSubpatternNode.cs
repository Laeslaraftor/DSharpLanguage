namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Single subpattern (Name: expression)
    /// </summary>
    public sealed class DSharpSubpatternNode(DSharpTokenNode name, DSharpTokenNode colon, DSharpExpressionNode expression)
        : DSharpSyntaxNode(DSharpSyntaxKind.Subpattern)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode ColonToken { get; } = colon;
        public DSharpExpressionNode Expression { get; } = expression;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name, ColonToken, Expression]);
    }
}
