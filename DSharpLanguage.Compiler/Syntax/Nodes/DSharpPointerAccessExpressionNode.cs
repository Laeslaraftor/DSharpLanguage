namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Pointer member access (a-&gt;b)
    /// </summary>
    public sealed class DSharpPointerAccessExpressionNode(DSharpExpressionNode target, DSharpTokenNode arrow, DSharpExpressionNode name)
        : DSharpExpressionNode(DSharpSyntaxKind.PointerAccessExpression)
    {
        public DSharpExpressionNode Target { get; } = target;
        public DSharpTokenNode ArrowToken { get; } = arrow;
        public DSharpExpressionNode Name { get; } = name;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Target, ArrowToken, Name]);
    }
}
