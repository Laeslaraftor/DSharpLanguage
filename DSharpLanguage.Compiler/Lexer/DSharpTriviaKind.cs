namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Kind of syntax trivia (non-significant text attached to tokens)
    /// </summary>
    public enum DSharpTriviaKind : byte
    {
        /// <summary>
        /// Whitespace without end of line
        /// </summary>
        Whitespace,
        /// <summary>
        /// End of line (\r\n, \n or \r)
        /// </summary>
        EndOfLine,
        /// <summary>
        /// Single line comment (// ...)
        /// </summary>
        SingleLineComment,
        /// <summary>
        /// Multi line comment (/* ... */)
        /// </summary>
        MultiLineComment,
        /// <summary>
        /// Tokens skipped by parser error recovery. Text is stored in source span
        /// </summary>
        SkippedTokens
    }
}
