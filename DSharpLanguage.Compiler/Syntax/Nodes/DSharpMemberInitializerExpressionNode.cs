namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Member initializer inside object initializer (Name = value)
    /// </summary>
    public sealed class DSharpMemberInitializerExpressionNode(DSharpTokenNode name, DSharpTokenNode equals, DSharpExpressionNode value)
        : DSharpExpressionNode(DSharpSyntaxKind.MemberInitializerExpression)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode EqualsToken { get; } = equals;
        public DSharpExpressionNode Value { get; } = value;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name, EqualsToken, Value]);
    }
}
