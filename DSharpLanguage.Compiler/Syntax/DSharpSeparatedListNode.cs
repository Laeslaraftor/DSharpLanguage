using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// List of nodes with separators (arguments, parameters, declarators).
    /// Separators count is always Count - 1 or Count when trailing separator exists
    /// </summary>
    public sealed class DSharpSeparatedListNode<T>(IReadOnlyList<T> nodes, IReadOnlyList<DSharpTokenNode> separators)
        : DSharpSyntaxNode(DSharpSyntaxKind.SeparatedList)
        where T : DSharpSyntaxNode
    {
        /// <summary>
        /// List items
        /// </summary>
        public IReadOnlyList<T> Nodes { get; } = nodes;
        /// <summary>
        /// Separator tokens (commas)
        /// </summary>
        public IReadOnlyList<DSharpTokenNode> Separators { get; } = separators;
        /// <summary>
        /// Items count
        /// </summary>
        public int Count => Nodes.Count;
        public T this[int index] => Nodes[index];

        #region Controls

        public override string ToString() => $"{Kind}({Count}) {Span}";

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren()
        {
            for (int i = 0; i < Nodes.Count; i++)
            {
                yield return Nodes[i];
                if (i < Separators.Count)
                {
                    yield return Separators[i];
                }
            }
        }

        #endregion
    }
}
