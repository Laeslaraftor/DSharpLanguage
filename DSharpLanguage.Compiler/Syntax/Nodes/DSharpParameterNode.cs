namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Parameter declaration
    /// </summary>
    public sealed class DSharpParameterNode(DSharpSyntaxListNode<DSharpTokenNode> modifiers, DSharpTypeNode? type, DSharpTokenNode name, DSharpTokenNode? equals, DSharpExpressionNode? defaultValue)
        : DSharpSyntaxNode(DSharpSyntaxKind.Parameter)
    {
        public DSharpSyntaxListNode<DSharpTokenNode> Modifiers { get; } = modifiers;
        public DSharpTypeNode? Type { get; } = type;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode? EqualsToken { get; } = equals;
        public DSharpExpressionNode? DefaultValue { get; } = defaultValue;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Modifiers, Type, Name, EqualsToken, DefaultValue]);
    }
}
