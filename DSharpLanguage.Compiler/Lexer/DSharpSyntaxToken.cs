using DSharpLanguage.Runtime;
using System.Text;

namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Syntax token. Token text is stored in source, value contains identifier name or parsed literal
    /// </summary>
    public readonly struct DSharpSyntaxToken(DSharpTokenKind kind,
                                             DSharpTextSpan span,
                                             DSharpSyntaxTrivia[] leadingTrivia,
                                             DSharpSyntaxTrivia[] trailingTrivia,
                                             object? value = null)
    {
        /// <summary>
        /// Kind of this token
        /// </summary>
        public DSharpTokenKind Kind { get; } = kind;
        /// <summary>
        /// Span of token text without trivia
        /// </summary>
        public DSharpTextSpan Span { get; } = span;
        /// <summary>
        /// Token value: identifier name (string), parsed literal (DSharpLiteralValue) or null
        /// </summary>
        public object? Value { get; } = value;
        /// <summary>
        /// Trivia before this token
        /// </summary>
        public ReadOnlySpan<DSharpSyntaxTrivia> LeadingTrivia => leadingTrivia;
        /// <summary>
        /// Trivia after this token on same line (includes single end of line)
        /// </summary>
        public ReadOnlySpan<DSharpSyntaxTrivia> TrailingTrivia => trailingTrivia;
        /// <summary>
        /// Width of token text without trivia
        /// </summary>
        public int Width => Span.Length;
        /// <summary>
        /// Width of token with all trivia
        /// </summary>
        public int FullWidth => FullSpan.Length;
        /// <summary>
        /// Span of token with all trivia
        /// </summary>
        public DSharpTextSpan FullSpan
        {
            get
            {
                int start = leadingTrivia.Length > 0 ? leadingTrivia[0].Span.Start : Span.Start;
                int end = trailingTrivia.Length > 0 ? trailingTrivia[^1].Span.End : Span.End;
                return DSharpTextSpan.FromBounds(start, end);
            }
        }
        /// <summary>
        /// Is this token synthesized by parser as missing (zero width, not EOF)
        /// </summary>
        public bool IsMissing => Width == 0 && Kind != DSharpTokenKind.EndOfFile;
        /// <summary>
        /// Identifier name or empty string for other tokens
        /// </summary>
        public string ValueText => Value as string ?? string.Empty;

        #region Controls

        /// <summary>
        /// Try to get literal value of this token
        /// </summary>
        public bool TryGetLiteral(out DSharpLiteralValue literal)
        {
            if (Value is DSharpLiteralValue value)
            {
                literal = value;
                return true;
            }
            literal = default;
            return false;
        }

        /// <summary>
        /// Get token text without trivia
        /// </summary>
        public string GetText(DSharpSourceText source) => source.GetText(Span);
        /// <summary>
        /// Get token text with all trivia
        /// </summary>
        public string GetFullText(DSharpSourceText source)
        {
            if (leadingTrivia.Length == 0 && trailingTrivia.Length == 0)
            {
                return GetText(source);
            }
            StringBuilder builder = new();
            foreach (var trivia in leadingTrivia)
            {
                builder.Append(source.GetText(trivia.Span));
            }
            builder.Append(GetText(source));
            foreach (var trivia in trailingTrivia)
            {
                builder.Append(source.GetText(trivia.Span));
            }
            return builder.ToString();
        }

        public override string ToString()
        {
            var value = Value != null ? $"({Value})" : string.Empty;
            return $"{Kind}{value} {Span}";
        }

        #endregion

        #region Static

        /// <summary>
        /// Create missing token for parser error recovery
        /// </summary>
        public static DSharpSyntaxToken Missing(DSharpTokenKind kind, int position)
        {
            return new(kind, new(position, 0), [], []);
        }
        /// <summary>
        /// Combine two sequential tokens
        /// </summary>
        /// <param name="first">First combining token</param>
        /// <param name="second">Second combining token</param>
        /// <param name="kind">Kind of new token</param>
        /// <returns>Token that represents two combined tokens</returns>
        /// <exception cref="ArgumentException">Combining tokens should stay sequently</exception>
        public static DSharpSyntaxToken Combine(DSharpSyntaxToken first, DSharpSyntaxToken second, DSharpTokenKind kind)
        {
            if (first.Span.End != second.Span.Start)
            {
                if (second.Span.End == first.Span.Start)
                {
                    return Combine(second, first, kind);
                }

                throw new ArgumentException("Combining tokens should stay sequently");
            }

            return new(kind, new(first.Span.Start, first.Span.Length + second.Span.Length), [.. first.LeadingTrivia, .. second.LeadingTrivia], [.. second.TrailingTrivia], first.Value);
        }

        #endregion
    }
}
