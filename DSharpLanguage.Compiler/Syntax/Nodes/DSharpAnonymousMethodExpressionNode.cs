namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Anonymous method (delegate (params) { ... })
    /// </summary>
    public sealed class DSharpAnonymousMethodExpressionNode(DSharpTokenNode? unsafeToken,
        DSharpTokenNode delegateToken,
        DSharpParameterListNode? parameters,
        DSharpBlockNode body)
        : DSharpExpressionNode(DSharpSyntaxKind.AnonymousMethodExpression)
    {
        public DSharpTokenNode? UnsafeToken { get; } = unsafeToken;
        public DSharpTokenNode DelegateToken { get; } = delegateToken;
        public DSharpParameterListNode? Parameters { get; } = parameters;
        public DSharpBlockNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([UnsafeToken, DelegateToken, Parameters, Body]);
    }
}
