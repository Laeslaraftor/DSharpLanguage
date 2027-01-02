namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Block namespace or file-scoped namespace (Kind distinguishes)
    /// </summary>
    public sealed class DSharpNamespaceDeclarationNode(DSharpSyntaxKind kind,
                                                       DSharpTokenNode namespaceKeyword,
                                                       DSharpTypeNode name,
                                                       DSharpTokenNode? openBrace,
                                                       DSharpSyntaxListNode<DSharpUsingDirectiveNode> usings,
                                                       DSharpSyntaxListNode<DSharpMemberDeclarationNode> members,
                                                       DSharpTokenNode? closeBrace,
                                                       DSharpTokenNode? semicolon) 
        : DSharpMemberDeclarationNode(kind, new([]), new([]))
    {
        public DSharpTokenNode NamespaceKeyword { get; } = namespaceKeyword;
        public DSharpTypeNode Name { get; } = name;
        public DSharpTokenNode? OpenBrace { get; } = openBrace;
        public DSharpSyntaxListNode<DSharpUsingDirectiveNode> Usings { get; } = usings;
        public DSharpSyntaxListNode<DSharpMemberDeclarationNode> Members { get; } = members;
        public DSharpTokenNode? CloseBrace { get; } = closeBrace;
        public DSharpTokenNode? Semicolon { get; } = semicolon;
        public bool IsFileScoped => Kind == DSharpSyntaxKind.FileScopedNamespaceDeclaration;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([NamespaceKeyword, Name, OpenBrace, Usings, Members, CloseBrace, Semicolon]);
    }
}
