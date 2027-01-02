namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// List of nodes without separators (statements, members)
    /// </summary>
    public sealed class DSharpSyntaxListNode<T>(IReadOnlyList<T> nodes) : DSharpSyntaxNode(DSharpSyntaxKind.List)
        where T : DSharpSyntaxNode
    {
        /// <summary>
        /// List items
        /// </summary>
        public IReadOnlyList<T> Nodes { get; } = nodes;
        /// <summary>
        /// Items count
        /// </summary>
        public int Count => Nodes.Count;
        public T this[int index] => Nodes[index];

        #region Controls

        public override string ToString() => $"{Kind}({Count}) {Span}";

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([.. Nodes]);

        #endregion
    }
}
