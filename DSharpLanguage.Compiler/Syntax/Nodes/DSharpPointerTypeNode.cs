namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Pointer type suffix (T*)
    /// </summary>
    public sealed class DSharpPointerTypeNode(DSharpTypeNode elementType, DSharpTokenNode star)
        : DSharpTypeNode(DSharpSyntaxKind.PointerType)
    {
        public DSharpTypeNode ElementType { get; } = elementType;
        public DSharpTokenNode StarToken { get; } = star;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([ElementType, StarToken]);
    }
}
