namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// class / struct / interface / enum / delegate declaration.
    /// Kind is set from keyword. Delegate has no brace body.
    /// </summary>
    public sealed class DSharpTypeDeclarationNode(DSharpSyntaxKind kind,
                                                  DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                  DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                  DSharpTokenNode keyword,
                                                  DSharpTokenNode name,
                                                  DSharpTypeParameterListNode? typeParameters,
                                                  DSharpParameterListNode? parameters,
                                                  DSharpTypeNode? delegateReturnType,
                                                  DSharpBaseListNode? baseList,
                                                  DSharpSyntaxListNode<DSharpWhereClauseNode> constraints,
                                                  DSharpTokenNode? openBrace,
                                                  DSharpSyntaxListNode<DSharpMemberDeclarationNode> members,
                                                  DSharpTokenNode? closeBrace,
                                                  DSharpTokenNode? semicolon) 
        : DSharpMemberDeclarationNode(kind, attributes, modifiers)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTypeParameterListNode? TypeParameters { get; } = typeParameters;
        /// <summary>Primary constructor parameters (class/struct) or delegate parameters</summary>
        public DSharpParameterListNode? Parameters { get; } = parameters;
        public DSharpTypeNode? DelegateReturnType { get; } = delegateReturnType;
        public DSharpBaseListNode? BaseList { get; } = baseList;
        public DSharpSyntaxListNode<DSharpWhereClauseNode> ConstraintClauses { get; } = constraints;
        public DSharpTokenNode? OpenBrace { get; } = openBrace;
        public DSharpSyntaxListNode<DSharpMemberDeclarationNode> Members { get; } = members;
        public DSharpTokenNode? CloseBrace { get; } = closeBrace;
        public DSharpTokenNode? Semicolon { get; } = semicolon;

        public string NameText => Name.ValueText;
        public int Arity => TypeParameters?.Count ?? 0;
        public bool IsDelegate => Kind == DSharpSyntaxKind.DelegateDeclaration;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, Keyword, Name, TypeParameters, Parameters, DelegateReturnType,
                BaseList, ConstraintClauses, OpenBrace, Members, CloseBrace, Semicolon]);
    }
}
