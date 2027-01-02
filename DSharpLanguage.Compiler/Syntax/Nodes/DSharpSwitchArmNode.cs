namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Switch expression arm (pattern =&gt; value)
    /// </summary>
    public sealed class DSharpSwitchArmNode(DSharpPatternNode pattern, DSharpTokenNode arrow, DSharpExpressionNode value)
        : DSharpSyntaxNode(DSharpSyntaxKind.SwitchExpressionArm)
    {
        public DSharpPatternNode Pattern { get; } = pattern;
        public DSharpTokenNode ArrowToken { get; } = arrow;
        public DSharpExpressionNode Value { get; } = value;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Pattern, ArrowToken, Value]);
    }
}
