namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Discard pattern (_)
    /// </summary>
    public sealed class DSharpDiscardPatternNode(DSharpTokenNode token) : DSharpPatternNode(DSharpSyntaxKind.DiscardPattern)
    {
        public DSharpTokenNode Token { get; } = token;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Token]);
    }
}
