namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Source text with lazy line map for fast position-to-location resolving
    /// </summary>
    public class DSharpSourceText(string text, string? filePath)
    {
        public DSharpSourceText(string text)
            : this(text, null)
        {
        }

        /// <summary>
        /// Raw source text
        /// </summary>
        public string Text { get; } = text;
        /// <summary>
        /// Path to source file if text was loaded from file
        /// </summary>
        public string? FilePath { get; } = filePath;
        /// <summary>
        /// Length of source text in characters
        /// </summary>
        public int Length => Text.Length;
        /// <summary>
        /// Source text as span
        /// </summary>
        public ReadOnlySpan<char> Span => Text.AsSpan();
        /// <summary>
        /// Amount of lines in source text
        /// </summary>
        public int LinesCount => LineStarts.Length;

        private int[] LineStarts
        {
            get
            {
                field ??= BuildLineStarts();
                return field;
            }
        }

        #region Controls

        /// <summary>
        /// Get text of specified span
        /// </summary>
        public string GetText(DSharpTextSpan span) => Text.Substring(span.Start, span.Length);
        /// <summary>
        /// Get span of source text
        /// </summary>
        public ReadOnlySpan<char> GetSpan(DSharpTextSpan span) => Span.Slice(span.Start, span.Length);
        /// <summary>
        /// Get location for absolute position. Line lookup is O(log n), column is O(line length)
        /// </summary>
        /// <param name="position">Absolute position in characters</param>
        /// <param name="tabSize">Tab size for column expanding. 1 means no expanding</param>
        public DSharpTextLocation GetLocation(int position, int tabSize = 1)
        {
            position = Math.Clamp(position, 0, Length);

            int lineIndex = GetLineIndex(position);
            int lineStart = LineStarts[lineIndex];
            int column;

            if (tabSize <= 1)
            {
                column = position - lineStart + 1;
            }
            else
            {
                column = 1;

                for (int i = lineStart; i < position; i++)
                {
                    if (Text[i] == '\t')
                    {
                        column += tabSize - (column - 1) % tabSize;
                    }
                    else
                    {
                        column++;
                    }
                }
            }

            return new(lineIndex + 1, column, position);
        }

        private int GetLineIndex(int position)
        {
            var starts = LineStarts;
            int low = 0;
            int high = starts.Length - 1;

            while (low <= high)
            {
                int middle = low + (high - low) / 2;

                if (starts[middle] <= position)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle - 1;
                }
            }

            return high;
        }

        private int[] BuildLineStarts()
        {
            List<int> starts = [0];

            for (int i = 0; i < Text.Length; i++)
            {
                char c = Text[i];

                if (c == '\r')
                {
                    if (i + 1 < Text.Length && Text[i + 1] == '\n')
                    {
                        i++;
                    }

                    starts.Add(i + 1);
                }
                else if (c == '\n')
                {
                    starts.Add(i + 1);
                }
            }

            return [.. starts];
        }

        #endregion

        #region Static

        /// <summary>
        /// Load source text from file
        /// </summary>
        public static DSharpSourceText FromFile(string filePath)
        {
            return new(File.ReadAllText(filePath), filePath);
        }

        #endregion
    }
}