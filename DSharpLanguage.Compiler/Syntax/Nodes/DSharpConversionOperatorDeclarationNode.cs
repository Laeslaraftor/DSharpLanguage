namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// implicit / explicit operator TargetType(value)
    /// </summary>
    public sealed class DSharpConversionOperatorDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                                DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                                DSharpTokenNode implicitOrExplicit,
                                                                DSharpTokenNode operatorKeyword,
                                                                DSharpTypeNode targetType,
                                                                DSharpParameterListNode parameters,
                                                                DSharpTokenNode? arrow,
                                                                DSharpSyntaxNode? body,
                                                                DSharpTokenNode semicolon) 
        : DSharpBaseMethodDeclarationNode(DSharpSyntaxKind.ConversionOperatorDeclaration, attributes, modifiers, parameters,
            new DSharpSyntaxListNode<DSharpWhereClauseNode>([]), arrow, body, semicolon)
    {
        public DSharpTokenNode ImplicitOrExplicitKeyword { get; } = implicitOrExplicit;
        public DSharpTokenNode OperatorKeyword { get; } = operatorKeyword;
        public DSharpTypeNode TargetType { get; } = targetType;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, ImplicitOrExplicitKeyword, OperatorKeyword, TargetType, Parameters, ArrowToken, Body, Semicolon]);
    }
}
