namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Variable declaration (type + declarators)
    /// </summary>
    public sealed class DSharpVariableDeclarationNode(DSharpTypeNode type, DSharpSeparatedListNode<DSharpVariableDeclaratorNode> declarators)
        : DSharpSyntaxNode(DSharpSyntaxKind.VariableDeclaration)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpSeparatedListNode<DSharpVariableDeclaratorNode> Declarators { get; } = declarators;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Type, Declarators]);
    }
}
