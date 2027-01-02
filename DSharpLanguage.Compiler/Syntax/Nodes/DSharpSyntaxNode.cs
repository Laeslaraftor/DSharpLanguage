using DSharpLanguage.Compiler.Lexer;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of all syntax nodes. Nodes are immutable after creation,
    /// parent is set once by syntax tree finalization
    /// </summary>
    public abstract class DSharpSyntaxNode(DSharpSyntaxKind kind)
    {
        /// <summary>
        /// Kind of this node
        /// </summary>
        public DSharpSyntaxKind Kind { get; } = kind;
        /// <summary>
        /// Parent node. Set once when tree is created
        /// </summary>
        public DSharpSyntaxNode? Parent { get; internal set; }
        /// <summary>
        /// Tree that owns this node
        /// </summary>
        public DSharpSyntaxTree? Tree { get; internal set; }
        /// <summary>
        /// Child nodes and tokens in source order
        /// </summary>
        public IEnumerable<DSharpSyntaxNode> ChildNodes
        {
            get
            {
                field ??= [.. EnumerateChildren()];
                return field;
            }
        }
        /// <summary>
        /// Span of this node without edge trivia
        /// </summary>
        public DSharpTextSpan Span
        {
            get
            {
                _span ??= ComputeSpan(false);
                return _span.Value;
            }
        }
        /// <summary>
        /// Span of this node with all trivia
        /// </summary>
        public DSharpTextSpan FullSpan
        {
            get
            {
                _fullSpan ??= ComputeSpan(true);
                return _fullSpan.Value;
            }
        }
        /// <summary>
        /// Is this node synthesized by parser as missing
        /// </summary>
        public virtual bool IsMissing => false;
        /// <summary>
        /// Width of node text without trivia
        /// </summary>
        public int Width => Span.Length;

        private DSharpTextSpan? _span;
        private DSharpTextSpan? _fullSpan;
        private DSharpTokenNode? _firstToken;
        private DSharpTokenNode? _lastToken;
        private bool _tokensResolved;

        #region Controls

        /// <summary>
        /// Accept syntax visitor
        /// </summary>
        public virtual void Accept(DSharpSyntaxVisitor visitor) => visitor.DefaultVisit(this);
        /// <summary>
        /// Get first token of this node
        /// </summary>
        public DSharpTokenNode? GetFirstToken()
        {
            ResolveTokens();
            return _firstToken;
        }
        /// <summary>
        /// Get last token of this node
        /// </summary>
        public DSharpTokenNode? GetLastToken()
        {
            ResolveTokens();
            return _lastToken;
        }
        /// <summary>
        /// Check this node on containing other node
        /// </summary>
        public bool Contains(DSharpSyntaxNode node)
        {
            var current = node;

            while (current != null)
            {
                if (current == this)
                {
                    return true;
                }

                current = current.Parent;
            }

            return false;
        }

        /// <summary>
        /// Enumerate all descendant nodes
        /// </summary>
        public IEnumerable<DSharpSyntaxNode> DescendantNodes()
        {
            foreach (var child in ChildNodes)
            {
                yield return child;
                foreach (var descendant in child.DescendantNodes())
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>
        /// Enumerate all descendant tokens
        /// </summary>
        public IEnumerable<DSharpTokenNode> DescendantTokens()
        {
            if (this is DSharpTokenNode token)
            {
                yield return token;
                yield break;
            }
            foreach (var child in ChildNodes)
            {
                foreach (var descendant in child.DescendantTokens())
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>
        /// Get node text without edge trivia
        /// </summary>
        public string GetText(DSharpSourceText source) => source.GetText(Span);

        /// <summary>
        /// Reconstruct node text with all trivia
        /// </summary>
        public string ToFullString(DSharpSourceText source)
        {
            StringBuilder builder = new();

            foreach (var token in DescendantTokens())
            {
                builder.Append(token.Token.GetFullText(source));
            }

            return builder.ToString();
        }

        public override string ToString() => $"{Kind} {Span}";

        /// <summary>
        /// Enumerate direct children in source order. Nulls should be skipped by implementation
        /// </summary>
        protected abstract IEnumerable<DSharpSyntaxNode> EnumerateChildren();

        #endregion

        #region Extra

        /// <summary>
        /// Create children enumeration and skip nulls
        /// </summary>
        protected static IEnumerable<DSharpSyntaxNode> Children(params DSharpSyntaxNode?[] children)
        {
            foreach (var child in children)
            {
                if (child != null)
                {
                    yield return child;
                }
            }
        }

        private void ResolveTokens()
        {
            if (_tokensResolved)
            {
                return;
            }
            _tokensResolved = true;

            if (this is DSharpTokenNode token)
            {
                _firstToken = token;
                _lastToken = token;
                return;
            }

            foreach (var child in ChildNodes)
            {
                var first = child.GetFirstToken();
                var last = child.GetLastToken();

                if (first != null)
                {
                    _firstToken ??= first;
                    _lastToken = last;
                }
            }
        }

        private DSharpTextSpan ComputeSpan(bool full)
        {
            var first = GetFirstToken();
            var last = GetLastToken();

            if (first == null || last == null)
            {
                return new(0, 0);
            }

            return full ? DSharpTextSpan.FromBounds(first.Token.FullSpan.Start, last.Token.FullSpan.End)
                        : DSharpTextSpan.FromBounds(first.Token.Span.Start, last.Token.Span.End);
        }
        #endregion
    }
}
