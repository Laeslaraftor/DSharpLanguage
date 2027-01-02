namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Trivia attached to token. Trivia text is stored in source, not in this struct
    /// </summary>
    public readonly struct DSharpSyntaxTrivia(DSharpTriviaKind kind, DSharpTextSpan span)
    {
        /// <summary>
        /// Kind of this trivia
        /// </summary>
        public DSharpTriviaKind Kind { get; } = kind;
        /// <summary>
        /// Span of this trivia in source text
        /// </summary>
        public DSharpTextSpan Span { get; } = span;

        /// <summary>
        /// Get text of this trivia
        /// </summary>
        public string GetText(DSharpSourceText source) => source.GetText(Span);

        public override string ToString() => $"{Kind} {Span}";
    }
}
