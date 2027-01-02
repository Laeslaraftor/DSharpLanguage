namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// this keyword
    /// </summary>
    public sealed class DSharpThisExpressionNode(DSharpTokenNode token) : DSharpExpressionNode(DSharpSyntaxKind.ThisExpression)
    {
        public DSharpTokenNode Token { get; } = token;
        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Token]);
    }
}
