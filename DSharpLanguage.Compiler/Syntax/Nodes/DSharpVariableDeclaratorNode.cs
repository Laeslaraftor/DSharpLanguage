namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Single variable declarator with optional initializer
    /// </summary>
    public sealed class DSharpVariableDeclaratorNode(DSharpTokenNode name, DSharpTokenNode? equals, DSharpExpressionNode? initializer)
        : DSharpSyntaxNode(DSharpSyntaxKind.VariableDeclarator)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode? EqualsToken { get; } = equals;
        public DSharpExpressionNode? Initializer { get; } = initializer;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name, EqualsToken, Initializer]);
    }
}
