namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// event Type Name; or event Type Name { add {} remove {} }
    /// </summary>
    public sealed class DSharpEventDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                   DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                   DSharpTokenNode eventKeyword,
                                                   DSharpTypeNode type,
                                                   DSharpTokenNode name,
                                                   DSharpAccessorListNode? accessors,
                                                   DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(DSharpSyntaxKind.EventDeclaration, attributes, modifiers)
    {
        public DSharpTokenNode EventKeyword { get; } = eventKeyword;
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode Name { get; } = name;
        public DSharpAccessorListNode? AccessorList { get; } = accessors;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, EventKeyword, Type, Name, AccessorList, Semicolon]);
    }
}
