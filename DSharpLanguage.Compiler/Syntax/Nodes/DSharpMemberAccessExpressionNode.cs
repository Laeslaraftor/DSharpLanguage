namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Member access (a.b)
    /// </summary>
    public sealed class DSharpMemberAccessExpressionNode(DSharpExpressionNode target, DSharpTokenNode dot, DSharpExpressionNode name)
        : DSharpExpressionNode(DSharpSyntaxKind.MemberAccessExpression)
    {
        public DSharpExpressionNode Target { get; } = target;
        public DSharpTokenNode OperatorToken { get; } = dot;
        public DSharpExpressionNode Name { get; } = name;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Target, OperatorToken, Name]);
    }
}
