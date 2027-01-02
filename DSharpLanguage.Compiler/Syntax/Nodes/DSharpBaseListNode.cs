namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// : Base, IFace1, IFace2
    /// </summary>
    public sealed class DSharpBaseListNode(DSharpTokenNode colon, DSharpSeparatedListNode<DSharpTypeNode> types)
        : DSharpSyntaxNode(DSharpSyntaxKind.BaseList)
    {
        public DSharpTokenNode ColonToken { get; } = colon;
        public DSharpSeparatedListNode<DSharpTypeNode> Types { get; } = types;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([ColonToken, Types]);
    }
}
