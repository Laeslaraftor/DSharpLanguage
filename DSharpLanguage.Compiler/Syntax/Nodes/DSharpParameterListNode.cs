namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Parameter list
    /// </summary>
    public sealed class DSharpParameterListNode(DSharpTokenNode open, DSharpSeparatedListNode<DSharpParameterNode> parameters, DSharpTokenNode close)
        : DSharpSyntaxNode(DSharpSyntaxKind.ParameterList)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpSeparatedListNode<DSharpParameterNode> Parameters { get; } = parameters;
        public DSharpTokenNode CloseToken { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Parameters, CloseToken]);
    }
}
