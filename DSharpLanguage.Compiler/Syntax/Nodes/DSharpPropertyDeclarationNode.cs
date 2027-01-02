namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Property with accessor list or expression body
    /// </summary>
    public sealed class DSharpPropertyDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                      DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                      DSharpTypeNode type,
                                                      DSharpTokenNode name,
                                                      DSharpAccessorListNode? accessors,
                                                      DSharpTokenNode? arrow,
                                                      DSharpExpressionNode? expressionBody,
                                                      DSharpTokenNode? equals,
                                                      DSharpExpressionNode? initializer,
                                                      DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(DSharpSyntaxKind.PropertyDeclaration, attributes, modifiers)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode Name { get; } = name;
        public DSharpAccessorListNode? AccessorList { get; } = accessors;
        public DSharpTokenNode? ArrowToken { get; } = arrow;
        public DSharpExpressionNode? ExpressionBody { get; } = expressionBody;
        public DSharpTokenNode? EqualsToken { get; } = equals;
        public DSharpExpressionNode? Initializer { get; } = initializer;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, Type, Name, AccessorList, ArrowToken, ExpressionBody, EqualsToken, Initializer, Semicolon]);
    }
}
