namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Simple identifier
    /// </summary>
    public sealed class DSharpIdentifierExpressionNode(DSharpTokenNode name)
        : DSharpExpressionNode(DSharpSyntaxKind.IdentifierExpression)
    {
        public DSharpTokenNode Name { get; } = name;
        public string NameText => Name.ValueText;
        public override bool IsMissing => Name.IsMissing;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name]);
    }
}
