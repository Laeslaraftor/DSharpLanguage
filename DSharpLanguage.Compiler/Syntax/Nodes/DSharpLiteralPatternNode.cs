namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Constant pattern (null, 0, "text")
    /// </summary>
    public sealed class DSharpLiteralPatternNode(DSharpLiteralExpressionNode literal) : DSharpPatternNode(DSharpSyntaxKind.LiteralPattern)
    {
        public DSharpLiteralExpressionNode Literal { get; } = literal;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Literal]);
    }
}
