namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Qualified type name (System.String, Outer.Inner)
    /// </summary>
    public sealed class DSharpQualifiedTypeNode(DSharpTypeNode left, DSharpTokenNode dot, DSharpNameTypeNode right)
        : DSharpTypeNode(DSharpSyntaxKind.QualifiedType)
    {
        public DSharpTypeNode Left { get; } = left;
        public DSharpTokenNode Dot { get; } = dot;
        public DSharpNameTypeNode Right { get; } = right;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Left, Dot, Right]);
    }
}
