namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Constructor with optional : this(...) / : base(...)
    /// </summary>
    public sealed class DSharpConstructorDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                         DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                         DSharpTokenNode name,
                                                         DSharpParameterListNode parameters,
                                                         DSharpConstructorInitializerNode? initializer,
                                                         DSharpSyntaxNode? body,
                                                         DSharpTokenNode semicolon) 
        : DSharpBaseMethodDeclarationNode(DSharpSyntaxKind.ConstructorDeclaration, attributes, modifiers, parameters,
            new DSharpSyntaxListNode<DSharpWhereClauseNode>([]), null, body, semicolon)
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpConstructorInitializerNode? Initializer { get; } = initializer;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, Name, Parameters, Initializer, Body, Semicolon]);
    }
}
