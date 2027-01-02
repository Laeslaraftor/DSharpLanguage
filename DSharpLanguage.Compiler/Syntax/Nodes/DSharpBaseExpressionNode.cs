namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// base keyword
    /// </summary>
    public sealed class DSharpBaseExpressionNode(DSharpTokenNode token) : DSharpExpressionNode(DSharpSyntaxKind.BaseExpression)
    {
        public DSharpTokenNode Token { get; } = token;
        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Token]);
    }
}
