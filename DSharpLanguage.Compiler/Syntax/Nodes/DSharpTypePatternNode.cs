namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Type pattern with optional designation and property clause (T x { ... })
    /// </summary>
    public sealed class DSharpTypePatternNode(DSharpTypeNode type, DSharpTokenNode? designation, DSharpPropertyPatternNode? properties)
        : DSharpPatternNode(DSharpSyntaxKind.TypePattern)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode? Designation { get; } = designation;
        public DSharpPropertyPatternNode? Properties { get; } = properties;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Type, Designation, Properties]);
    }
}
