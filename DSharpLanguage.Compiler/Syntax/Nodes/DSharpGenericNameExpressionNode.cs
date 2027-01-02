namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Identifier with type arguments (Method&lt;T&gt;)
    /// </summary>
    public sealed class DSharpGenericNameExpressionNode(DSharpTokenNode name, DSharpTypeArgumentListNode typeArguments)
        : DSharpExpressionNode(DSharpSyntaxKind.GenericNameExpression)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTypeArgumentListNode TypeArguments { get; } = typeArguments;
        public string NameText => Name.ValueText;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Name, TypeArguments]);
    }
}
