namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Local function statement
    /// </summary>
    public sealed class DSharpLocalFunctionStatementNode(DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                         DSharpTypeNode returnType,
                                                         DSharpTokenNode name,
                                                         DSharpTypeArgumentListNode? typeParameters,
                                                         DSharpParameterListNode parameters,
                                                         DSharpSyntaxListNode<DSharpWhereClauseNode> constraints,
                                                         DSharpTokenNode? arrow,
                                                         DSharpSyntaxNode? body,
                                                         DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.LocalFunctionStatement)
    {
        public DSharpSyntaxListNode<DSharpTokenNode> Modifiers { get; } = modifiers;
        public DSharpTypeNode ReturnType { get; } = returnType;
        public DSharpTokenNode Name { get; } = name;
        public DSharpTypeArgumentListNode? TypeParameters { get; } = typeParameters;
        public DSharpParameterListNode Parameters { get; } = parameters;
        public DSharpSyntaxListNode<DSharpWhereClauseNode> Constraints { get; } = constraints;
        public DSharpTokenNode? ArrowToken { get; } = arrow;
        /// <summary>
        /// Block, expression or null for declaration only
        /// </summary>
        public DSharpSyntaxNode? Body { get; } = body;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([Modifiers, ReturnType, Name, TypeParameters, Parameters, Constraints, ArrowToken, Body, Semicolon]);
    }
}
