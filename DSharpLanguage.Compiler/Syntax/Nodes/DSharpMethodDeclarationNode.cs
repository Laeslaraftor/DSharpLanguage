namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Method or global function
    /// </summary>
    public sealed class DSharpMethodDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                    DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                    DSharpTypeNode returnType,
                                                    DSharpTokenNode name,
                                                    DSharpTypeParameterListNode? typeParameters,
                                                    DSharpParameterListNode parameters,
                                                    DSharpSyntaxListNode<DSharpWhereClauseNode> constraints,
                                                    DSharpTokenNode? arrow,
                                                    DSharpSyntaxNode? body,
                                                    DSharpTokenNode semicolon) 
        : DSharpBaseMethodDeclarationNode(DSharpSyntaxKind.MethodDeclaration, attributes, modifiers, parameters, constraints, arrow, body, semicolon)
    {
        public DSharpTypeNode ReturnType { get; } = returnType;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTypeParameterListNode? TypeParameters { get; } = typeParameters;
        public string NameText => Name.ValueText;
        public int Arity => TypeParameters?.Count ?? 0;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, ReturnType, Name, TypeParameters, Parameters, ConstraintClauses, ArrowToken, Body, Semicolon]);
    }
}
