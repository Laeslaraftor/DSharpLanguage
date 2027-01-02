namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// ReturnType operator +(a, b)
    /// </summary>
    public sealed class DSharpOperatorDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                      DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                      DSharpTypeNode returnType,
                                                      DSharpTokenNode operatorKeyword,
                                                      DSharpTokenNode operatorToken,
                                                      DSharpParameterListNode parameters,
                                                      DSharpTokenNode? arrow,
                                                      DSharpSyntaxNode? body,
                                                      DSharpTokenNode semicolon) 
        : DSharpBaseMethodDeclarationNode(DSharpSyntaxKind.OperatorDeclaration, attributes, modifiers, parameters,
            new DSharpSyntaxListNode<DSharpWhereClauseNode>([]), arrow, body, semicolon)
    {
        public DSharpTypeNode ReturnType { get; } = returnType;
        public DSharpTokenNode OperatorKeyword { get; } = operatorKeyword;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, ReturnType, OperatorKeyword, OperatorToken, Parameters, ArrowToken, Body, Semicolon]);
    }
}
