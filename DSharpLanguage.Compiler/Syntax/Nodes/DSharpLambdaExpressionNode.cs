namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Lambda expression (x =&gt; body, (int x) =&gt; body)
    /// </summary>
    public sealed class DSharpLambdaExpressionNode(DSharpTokenNode? unsafeToken,
                                                   DSharpParameterListNode? parameters,
                                                   DSharpTokenNode? singleParameter,
                                                   DSharpTokenNode arrow,
                                                   DSharpSyntaxNode body)
        : DSharpExpressionNode(DSharpSyntaxKind.LambdaExpression)
    {
        public DSharpTokenNode? UnsafeToken { get; } = unsafeToken;
        public DSharpParameterListNode? Parameters { get; } = parameters;
        public DSharpTokenNode? SingleParameter { get; } = singleParameter;
        public DSharpTokenNode ArrowToken { get; } = arrow;
        /// <summary>
        /// Block or expression
        /// </summary>
        public DSharpSyntaxNode Body { get; } = body;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([UnsafeToken, Parameters, SingleParameter, ArrowToken, Body]);
    }
}
