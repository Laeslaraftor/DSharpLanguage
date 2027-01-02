namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Switch expression (x switch { ... })
    /// </summary>
    public sealed class DSharpSwitchExpressionNode(DSharpExpressionNode expression,
                                                   DSharpTokenNode switchToken,
                                                   DSharpTokenNode open,
                                                   DSharpSeparatedListNode<DSharpSwitchArmNode> arms,
                                                   DSharpTokenNode close)
        : DSharpExpressionNode(DSharpSyntaxKind.SwitchExpression)
    {
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode SwitchToken { get; } = switchToken;
        public DSharpTokenNode OpenBrace { get; } = open;
        public DSharpSeparatedListNode<DSharpSwitchArmNode> Arms { get; } = arms;
        public DSharpTokenNode CloseBrace { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Expression, SwitchToken, OpenBrace, Arms, CloseBrace]);
    }
}
