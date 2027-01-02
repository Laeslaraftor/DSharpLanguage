using DSharpLanguage.Compiler.Diagnostics;
using System.Collections.ObjectModel;
using System.Text;

namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Result of lexing. Tokens always cover full source text (with trivia), even when source is invalid
    /// </summary>
    public class DSharpLexResult(DSharpSourceText source,
                                 ReadOnlyCollection<DSharpSyntaxToken> tokens,
                                 ReadOnlyCollection<DSharpDiagnosticMessage> diagnostics)
    {
        /// <summary>
        /// Lexed source text
        /// </summary>
        public DSharpSourceText Source { get; } = source;
        /// <summary>
        /// All tokens including last EndOfFile token
        /// </summary>
        public ReadOnlyCollection<DSharpSyntaxToken> Tokens { get; } = tokens;
        /// <summary>
        /// All diagnostics found during lexing
        /// </summary>
        public ReadOnlyCollection<DSharpDiagnosticMessage> Diagnostics { get; } = diagnostics;
        /// <summary>
        /// Is any error diagnostic exists
        /// </summary>
        public bool HasErrors => Diagnostics.Any(static d => d.Severity == DSharpDiagnosticSeverity.Error);

        #region Controls

        /// <summary>
        /// Reconstruct full source text from tokens and trivia.
        /// Always equals to <see cref="DSharpSourceText.Text"/> - this is main lexer correctness invariant
        /// </summary>
        public string ToFullString()
        {
            StringBuilder builder = new();

            foreach (var token in Tokens)
            {
                builder.Append(token.GetFullText(Source));
            }

            return builder.ToString();
        }

        /// <summary>
        /// Get index of token which full span contains specified position, or -1
        /// </summary>
        public int GetTokenIndexAt(int position)
        {
            int low = 0;
            int high = Tokens.Count - 1;

            while (low <= high)
            {
                int middle = low + (high - low) / 2;
                var span = Tokens[middle].FullSpan;

                if (position < span.Start)
                {
                    high = middle - 1;
                }
                else if (position >= span.End)
                {
                    low = middle + 1;
                }
                else
                {
                    return middle;
                }
            }

            return -1;
        }

        public override string ToString() => $"{Tokens.Count} tokens, {Diagnostics.Count} diagnostics";

        #endregion
    }
}
