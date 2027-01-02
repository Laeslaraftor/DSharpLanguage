namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// &lt;T, U&gt; declaration list (with optional variance)
    /// </summary>
    public sealed class DSharpTypeParameterListNode(DSharpTokenNode open,
                                                    DSharpSeparatedListNode<DSharpTypeParameterNode> parameters,
                                                    DSharpTokenNode close) 
        : DSharpSyntaxNode(DSharpSyntaxKind.TypeParameterList)
    {
        public DSharpTokenNode OpenToken { get; } = open;
        public DSharpSeparatedListNode<DSharpTypeParameterNode> Parameters { get; } = parameters;
        public DSharpTokenNode CloseToken { get; } = close;
        public int Count => Parameters.Count;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenToken, Parameters, CloseToken]);
    }

}
