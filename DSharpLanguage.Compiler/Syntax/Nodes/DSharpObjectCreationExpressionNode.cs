namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Object creation (new T(args) { ... }, new(args))
    /// </summary>
    public sealed class DSharpObjectCreationExpressionNode(DSharpTokenNode newToken,
                                                           DSharpTypeNode? type,
                                                           DSharpArgumentListNode? arguments,
                                                           DSharpInitializerExpressionNode? initializer)
        : DSharpExpressionNode(DSharpSyntaxKind.ObjectCreationExpression)
    {
        public DSharpTokenNode NewToken { get; } = newToken;
        public DSharpTypeNode? Type { get; } = type;
        public DSharpArgumentListNode? Arguments { get; } = arguments;
        public DSharpInitializerExpressionNode? Initializer { get; } = initializer;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([NewToken, Type, Arguments, Initializer]);
    }
}
