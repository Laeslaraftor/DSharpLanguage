namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Location in source text. Line and column are 1-based
    /// </summary>
    public readonly struct DSharpTextLocation(int line, int column, int position)
    {
        /// <summary>
        /// Line number (1-based)
        /// </summary>
        public int Line { get; } = line;
        /// <summary>
        /// Column number (1-based, tabs expanded)
        /// </summary>
        public int Column { get; } = column;
        /// <summary>
        /// Absolute position in characters
        /// </summary>
        public int Position { get; } = position;

        public override string ToString() => $"{Line}:{Column}";
    }
}
