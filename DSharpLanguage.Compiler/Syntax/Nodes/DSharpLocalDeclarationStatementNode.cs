namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Local variable declaration statement
    /// </summary>
    public sealed class DSharpLocalDeclarationStatementNode(DSharpTokenNode? usingToken, DSharpVariableDeclarationNode declaration, DSharpTokenNode semicolon)
        : DSharpStatementNode(DSharpSyntaxKind.LocalDeclarationStatement)
    {
        public DSharpTokenNode? UsingToken { get; } = usingToken;
        public DSharpVariableDeclarationNode Declaration { get; } = declaration;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([UsingToken, Declaration, Semicolon]);
    }
}
