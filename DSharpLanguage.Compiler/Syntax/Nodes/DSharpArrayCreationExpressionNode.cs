using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Array creation (new T[n], new T[] { ... }, stackalloc T[n])
    /// </summary>
    public sealed class DSharpArrayCreationExpressionNode(DSharpTokenNode keyword,
                                                          DSharpTypeNode? elementType,
                                                          DSharpSyntaxListNode<DSharpArrayRankNode> ranks,
                                                          DSharpInitializerExpressionNode? initializer)
        : DSharpExpressionNode(DSharpSyntaxKind.ArrayCreationExpression)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTypeNode? ElementType { get; } = elementType;
        public DSharpSyntaxListNode<DSharpArrayRankNode> Ranks { get; } = ranks;
        public DSharpInitializerExpressionNode? Initializer { get; } = initializer;
        public bool IsStackAlloc => Keyword.TokenKind == DSharpTokenKind.Stackalloc;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Keyword, ElementType, Ranks, Initializer]);
    }
}
