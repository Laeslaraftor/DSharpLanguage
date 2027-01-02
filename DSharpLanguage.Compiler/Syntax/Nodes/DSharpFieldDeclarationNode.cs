namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Field or global variable declaration
    /// </summary>
    public sealed class DSharpFieldDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                   DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                   DSharpVariableDeclarationNode declaration,
                                                   DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(DSharpSyntaxKind.FieldDeclaration, attributes, modifiers)
    {
        public DSharpVariableDeclarationNode Declaration { get; } = declaration;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([AttributeLists, Modifiers, Declaration, Semicolon]);
    }
}
