namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Absolute span of text (start position and length in characters)
    /// </summary>
    public readonly struct DSharpTextSpan(int start, int length) : IEquatable<DSharpTextSpan>
    {
        /// <summary>
        /// Start position of this span in characters
        /// </summary>
        public int Start { get; } = start;
        /// <summary>
        /// Length of this span in characters
        /// </summary>
        public int Length { get; } = length;
        /// <summary>
        /// Position of first character after this span
        /// </summary>
        public int End => Start + Length;
        /// <summary>
        /// Is this span empty
        /// </summary>
        public bool IsEmpty => Length == 0;

        #region Controls

        /// <summary>
        /// Check position on containing in this span
        /// </summary>
        public bool Contains(int position) => position >= Start && position < End;
        /// <summary>
        /// Check span on fully containing in this span
        /// </summary>
        public bool Contains(DSharpTextSpan span) => span.Start >= Start && span.End <= End;
        /// <summary>
        /// Check span on overlapping with this span
        /// </summary>
        public bool OverlapsWith(DSharpTextSpan span) => Start < span.End && span.Start < End;

        public bool Equals(DSharpTextSpan other) => Start == other.Start && Length == other.Length;
        public override bool Equals(object? obj) => obj is DSharpTextSpan other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Start, Length);
        public override string ToString() => $"[{Start}..{End})";

        #endregion

        #region Operators

        public static bool operator ==(DSharpTextSpan l, DSharpTextSpan r) => l.Equals(r);
        public static bool operator !=(DSharpTextSpan l, DSharpTextSpan r) => !l.Equals(r);

        #endregion

        #region Static

        /// <summary>
        /// Create span from start and end positions
        /// </summary>
        public static DSharpTextSpan FromBounds(int start, int end) => new(start, end - start);

        #endregion
    }
}
