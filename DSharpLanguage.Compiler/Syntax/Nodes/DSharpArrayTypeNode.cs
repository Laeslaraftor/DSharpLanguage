namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Array type suffix (T[], T[,])
    /// </summary>
    public sealed class DSharpArrayTypeNode(DSharpTypeNode elementType, DSharpArrayRankNode rank)
        : DSharpTypeNode(DSharpSyntaxKind.ArrayType)
    {
        public DSharpTypeNode ElementType { get; } = elementType;
        public DSharpArrayRankNode Rank { get; } = rank;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([ElementType, Rank]);
    }
}
