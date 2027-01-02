namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// switch section (one or more labels and statements)
    /// </summary>
    public sealed class DSharpSwitchSectionNode(DSharpSyntaxListNode<DSharpSyntaxNode> labels, DSharpSyntaxListNode<DSharpStatementNode> statements)
        : DSharpSyntaxNode(DSharpSyntaxKind.SwitchSection)
    {
        /// <summary>
        /// Case labels: pairs of keyword + optional expression + colon
        /// </summary>
        public DSharpSyntaxListNode<DSharpSyntaxNode> Labels { get; } = labels;
        public DSharpSyntaxListNode<DSharpStatementNode> Statements { get; } = statements;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Labels, Statements]);
    }
}
