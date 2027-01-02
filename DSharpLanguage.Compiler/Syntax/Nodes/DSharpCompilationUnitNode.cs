namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Root of single source file
    /// </summary>
    public sealed class DSharpCompilationUnitNode(DSharpSyntaxListNode<DSharpUsingDirectiveNode> usings,
        DSharpSyntaxListNode<DSharpMemberDeclarationNode> members) : DSharpSyntaxNode(DSharpSyntaxKind.CompilationUnit)
    {
        public DSharpSyntaxListNode<DSharpUsingDirectiveNode> Usings { get; } = usings;
        public DSharpSyntaxListNode<DSharpMemberDeclarationNode> Members { get; } = members;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Usings, Members]);
    }
}
