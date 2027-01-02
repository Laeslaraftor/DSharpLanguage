namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base of method-like declarations (method/ctor/dtor/operator/conversion)
    /// </summary>
    public abstract class DSharpBaseMethodDeclarationNode(DSharpSyntaxKind kind,
                                                          DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                          DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                          DSharpParameterListNode parameters,
                                                          DSharpSyntaxListNode<DSharpWhereClauseNode> constraints,
                                                          DSharpTokenNode? arrow,
                                                          DSharpSyntaxNode? body,
                                                          DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(kind, attributes, modifiers)
    {
        public DSharpParameterListNode Parameters { get; } = parameters;
        public DSharpSyntaxListNode<DSharpWhereClauseNode> ConstraintClauses { get; } = constraints;
        public DSharpTokenNode? ArrowToken { get; } = arrow;
        /// <summary>Block, expression or null</summary>
        public DSharpSyntaxNode? Body { get; } = body;
        public DSharpTokenNode Semicolon { get; } = semicolon;
    }
}
