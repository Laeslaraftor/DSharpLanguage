using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.ObjectModel;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Syntax tree of single source. Owns root node, all tokens and diagnostics.
    /// Tokens always cover full source text including trivia and skipped tokens
    /// </summary>
    public sealed class DSharpSyntaxTree
    {
        internal DSharpSyntaxTree(DSharpSourceText source,
                                  DSharpSyntaxNode root,
                                  DSharpTokenNode endOfFileToken,
                                  ReadOnlyCollection<DSharpDiagnosticMessage> diagnostics)
        {
            Source = source;
            Root = root;
            EndOfFileToken = endOfFileToken;
            Diagnostics = diagnostics;
            List<DSharpTokenNode> tokens = [];
            Initialize(root, null, tokens);
            Initialize(endOfFileToken, null, tokens);
            //tokens.Sort(static (l, r) => l.FullSpan.Start.CompareTo(r.FullSpan.Start));
            Tokens = new(tokens);

#if DEBUG
            //VerifyCoverage();
#endif
        }

        /// <summary>
        /// Source text of this tree
        /// </summary>
        public DSharpSourceText Source { get; }
        /// <summary>
        /// Root node
        /// </summary>
        public DSharpSyntaxNode Root { get; }
        /// <summary>
        /// End of file token. Always placed after root
        /// </summary>
        public DSharpTokenNode EndOfFileToken { get; }
        /// <summary>
        /// All tokens in source order including end of file token
        /// </summary>
        public ReadOnlyCollection<DSharpTokenNode> Tokens { get; }
        /// <summary>
        /// All diagnostics from lexer and parser
        /// </summary>
        public ReadOnlyCollection<DSharpDiagnosticMessage> Diagnostics { get; }
        /// <summary>
        /// Is any error diagnostic exists
        /// </summary>
        public bool HasErrors => Diagnostics.Any(static d => d.Severity == DSharpDiagnosticSeverity.Error);

        #region Controls

        /// <summary>
        /// Reconstruct full source text. Always equals to <see cref="DSharpSourceText.Text"/>
        /// </summary>
        public string ToFullString()
        {
            System.Text.StringBuilder builder = new();
            foreach (var token in Tokens)
            {
                builder.Append(token.Token.GetFullText(Source));
            }
            return builder.ToString();
        }

        /// <summary>
        /// Find node with minimal span that contains specified position
        /// </summary>
        public DSharpSyntaxNode? FindNode(int position)
        {
            DSharpSyntaxNode? current = Root;

            if (!Root.FullSpan.Contains(position))
            {
                return null;
            }

            while (true)
            {
                DSharpSyntaxNode? next = null;

                foreach (var child in current.ChildNodes)
                {
                    if (child.FullSpan.Contains(position))
                    {
                        next = child;
                        break;
                    }
                }

                if (next == null)
                {
                    return current;
                }

                current = next;
            }
        }

        /// <summary>
        /// Get location in source for specified position
        /// </summary>
        public DSharpTextLocation GetLocation(int position, int tabSize = 1) => Source.GetLocation(position, tabSize);

        public override string ToString() => $"{Root.Kind}, {Tokens.Count} tokens, {Diagnostics.Count} diagnostics";

        #endregion

        #region Extra
        private void Initialize(DSharpSyntaxNode node, DSharpSyntaxNode? parent, List<DSharpTokenNode> tokens)
        {
            node.Parent = parent;
            node.Tree = this;

            if (node is DSharpTokenNode token)
            {
                tokens.Add(token);
                return;
            }

            foreach (var child in node.ChildNodes)
            {
                Initialize(child, node, tokens);
            }
        }

#if DEBUG
        private void VerifyCoverage()
        {
            int position = 0;

            foreach (var token in Tokens)
            {
                if (token.FullSpan.Start != position)
                {
                    throw new InvalidOperationException($"Syntax tree tokens are not contiguous at {position}: {token}");
                }

                position = token.FullSpan.End;
            }

            if (position != Source.Length)
            {
                throw new InvalidOperationException($"Syntax tree does not cover full source: {position} of {Source.Length}");
            }
        }
#endif

        #endregion
    }
}
