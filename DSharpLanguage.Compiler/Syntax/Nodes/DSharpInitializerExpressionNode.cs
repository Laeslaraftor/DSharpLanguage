namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Brace initializer ({ ... }) for objects, arrays and collections
    /// </summary>
    public sealed class DSharpInitializerExpressionNode(DSharpTokenNode open,
        DSharpSeparatedListNode<DSharpExpressionNode> expressions,
        DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.InitializerExpression)
    {
        public DSharpTokenNode OpenBrace { get; } = open;
        public DSharpSeparatedListNode<DSharpExpressionNode> Expressions { get; } = expressions;
        public DSharpTokenNode CloseBrace { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBrace, Expressions, CloseBrace]);
    }
}
