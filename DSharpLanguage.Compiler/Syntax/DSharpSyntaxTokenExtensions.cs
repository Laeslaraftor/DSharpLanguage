using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Extensions for syntax tokens that used by parser
    /// </summary>
    internal static class DSharpSyntaxTokenExtensions
    {
        extension(DSharpSyntaxToken token)
        {
            /// <summary>
            /// Is this token placed immediately after other token (no text between them)
            /// </summary>
            public bool IsAdjacentTo(DSharpSyntaxToken other) => other.Span.End == token.Span.Start;
            /// <summary>
            /// Add skipped tokens span into leading trivia.
            /// Skipped spans always placed before original leading trivia and ordered by appearance
            /// </summary>
            public DSharpSyntaxToken WithSkippedTokens(DSharpTextSpan span)
            {
                var leading = token.LeadingTrivia;
                int insertIndex = 0;

                while (insertIndex < leading.Length && leading[insertIndex].Kind == DSharpTriviaKind.SkippedTokens)
                {
                    insertIndex++;
                }

                DSharpSyntaxTrivia[] newLeading = new DSharpSyntaxTrivia[leading.Length + 1];

                for (int i = 0; i < insertIndex; i++)
                {
                    newLeading[i] = leading[i];
                }

                newLeading[insertIndex] = new(DSharpTriviaKind.SkippedTokens, span);

                for (int i = insertIndex; i < leading.Length; i++)
                {
                    newLeading[i + 1] = leading[i];
                }

                return new(token.Kind, token.Span, newLeading, [.. token.TrailingTrivia], token.Value);
            }
        }
        /// <summary>
        /// Combine two adjacent tokens into one. Used only for '&gt;&gt;' in binary operator position.
        /// Tokens should be adjacent, otherwise trivia between them will be lost
        /// </summary>
        public static DSharpSyntaxToken Combine(DSharpSyntaxToken first, DSharpSyntaxToken second, DSharpTokenKind kind)
        {
            return new(kind,
                       DSharpTextSpan.FromBounds(first.Span.Start, second.Span.End),
                       [.. first.LeadingTrivia],
                       [.. second.TrailingTrivia]);
        }
    }
}
