namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Inline variable declaration (var x) used in out arguments and patterns
    /// </summary>
    public sealed class DSharpDeclarationExpressionNode(DSharpTypeNode type, DSharpTokenNode name)
        : DSharpExpressionNode(DSharpSyntaxKind.DeclarationExpression)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode Name { get; } = name;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Type, Name]);
    }
}
