namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Single type parameter with optional variance (in/out)
    /// </summary>
    public sealed class DSharpTypeParameterNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
        DSharpTokenNode? variance,
        DSharpTokenNode name) : DSharpSyntaxNode(DSharpSyntaxKind.TypeParameter)
    {
        public DSharpSyntaxListNode<DSharpAttributeListNode> AttributeLists { get; } = attributes;
        public DSharpTokenNode? VarianceToken { get; } = variance;
        public DSharpTokenNode Name { get; } = name;
        public string NameText => Name.ValueText;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([AttributeLists, VarianceToken, Name]);
    }
}
