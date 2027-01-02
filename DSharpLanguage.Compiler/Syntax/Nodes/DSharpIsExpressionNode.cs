namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Type checking expression (x is T, x is not null, x is { A: 1 })
    /// </summary>
    public sealed class DSharpIsExpressionNode(DSharpExpressionNode expression, DSharpTokenNode isToken, DSharpTokenNode? notToken, DSharpPatternNode pattern)
        : DSharpExpressionNode(DSharpSyntaxKind.IsExpression)
    {
        public DSharpExpressionNode Expression { get; } = expression;
        public DSharpTokenNode IsToken { get; } = isToken;
        public DSharpTokenNode? NotToken { get; } = notToken;
        public DSharpPatternNode Pattern { get; } = pattern;
        public bool IsNegative => NotToken != null;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Expression, IsToken, NotToken, Pattern]);
    }
}
