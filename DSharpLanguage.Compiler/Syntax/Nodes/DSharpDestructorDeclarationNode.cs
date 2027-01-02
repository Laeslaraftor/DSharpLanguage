namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// ~Type() { }
    /// </summary>
    public sealed class DSharpDestructorDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                        DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                        DSharpTokenNode tilde,
                                                        DSharpTokenNode name,
                                                        DSharpParameterListNode parameters,
                                                        DSharpSyntaxNode? body,
                                                        DSharpTokenNode semicolon) 
        : DSharpBaseMethodDeclarationNode(DSharpSyntaxKind.DestructorDeclaration, attributes, modifiers, parameters,
            new DSharpSyntaxListNode<DSharpWhereClauseNode>([]), null, body, semicolon)
    {
        public DSharpTokenNode TildeToken { get; } = tilde;
        public DSharpTokenNode Name { get; } = name;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, TildeToken, Name, Parameters, Body, Semicolon]);
    }
}
