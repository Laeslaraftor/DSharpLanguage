namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Invocation (f(args))
    /// </summary>
    public sealed class DSharpInvocationExpressionNode(DSharpExpressionNode callee, DSharpArgumentListNode arguments)
        : DSharpExpressionNode(DSharpSyntaxKind.InvocationExpression)
    {
        public DSharpExpressionNode Callee { get; } = callee;
        public DSharpArgumentListNode Arguments { get; } = arguments;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Callee, Arguments]);
    }
}
