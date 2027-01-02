namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Element access (a[i])
    /// </summary>
    public sealed class DSharpElementAccessExpressionNode(DSharpExpressionNode target, DSharpArgumentListNode arguments)
        : DSharpExpressionNode(DSharpSyntaxKind.ElementAccessExpression)
    {
        public DSharpExpressionNode Target { get; } = target;
        public DSharpArgumentListNode Arguments { get; } = arguments;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Target, Arguments]);
    }
}
