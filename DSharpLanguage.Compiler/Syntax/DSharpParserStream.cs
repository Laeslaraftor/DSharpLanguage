using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Runtime.CompilerServices;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Token stream for parser. Provides lookahead, missing tokens and error recovery.
    /// Skipped tokens are attached to next token as trivia, so full fidelity is never lost
    /// </summary>
    public sealed class DSharpParserStream
    {
        /// <summary>
        /// Source text
        /// </summary>
        public DSharpSourceText Source { get; }

        /// <summary>
        /// Current position in tokens
        /// </summary>
        public int Position { get; set; }

        /// <summary>
        /// Current token
        /// </summary>
        public DSharpSyntaxToken Current => _tokens[Position];

        /// <summary>
        /// Kind of current token
        /// </summary>
        public DSharpTokenKind CurrentKind => Current.Kind;

        /// <summary>
        /// Is end of file reached
        /// </summary>
        public bool IsEndOfFile => CurrentKind == DSharpTokenKind.EndOfFile;

        /// <summary>
        /// Start position of current token text (without trivia)
        /// </summary>
        public int CurrentPosition => Current.Span.Start;

        /// <summary>
        /// Position for missing tokens. It is the boundary between previous token full span
        /// and current token full span (INCLUDING skipped trivia).
        /// Never use Span.Start for missing tokens - it points inside current token full span
        /// and breaks tokens tiling when current token has leading trivia or gets skipped
        /// </summary>
        public int MissingPosition => Current.FullSpan.Start;

        private readonly DSharpSyntaxToken[] _tokens;
        private readonly List<DSharpDiagnosticMessage> _diagnostics;

        public DSharpParserStream(DSharpLexResult lexResult, List<DSharpDiagnosticMessage> diagnostics)
        {
            Source = lexResult.Source;
            _tokens = [.. lexResult.Tokens];
            _diagnostics = diagnostics;
        }

        #region Controls
        /// <summary>
        /// Get token with offset from current position
        /// </summary>
        public DSharpSyntaxToken Peek(int offset = 1)
        {
            int index = Position + offset;
            if (index < 0)
            {
                return _tokens[0];
            }
            return index < _tokens.Length ? _tokens[index] : _tokens[^1];
        }

        /// <summary>
        /// Get kind of token with offset
        /// </summary>
        public DSharpTokenKind PeekKind(int offset = 1) => Peek(offset).Kind;

        /// <summary>
        /// Check kind of token with offset
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Check(DSharpTokenKind kind, int offset = 0) => Peek(offset).Kind == kind;

        /// <summary>
        /// Check current kind against any of provided kinds
        /// </summary>
        public bool CheckAny(params ReadOnlySpan<DSharpTokenKind> kinds) => kinds.Contains(CurrentKind);

        /// <summary>
        /// Consume current token unconditionally
        /// </summary>
        public DSharpTokenNode Eat()
        {
            DSharpTokenNode node = _tokens[Position];
            if (Position < _tokens.Length - 1)
            {
                Position++;
            }
            return node;
        }

        /// <summary>
        /// Create missing token at tokens boundary. Safe to use in speculative parsing
        /// </summary>
        public DSharpTokenNode CreateMissing(DSharpTokenKind kind)
        {
            return DSharpTokenNode.Missing(kind, MissingPosition);
        }

        /// <summary>
        /// Consume current token when it has required kind, otherwise create missing token and add diagnostic.
        /// Never skips tokens, so it is safe to use in speculative parsing
        /// </summary>
        public DSharpTokenNode Expect(DSharpTokenKind kind)
        {
            if (Check(kind))
            {
                return Eat();
            }
            _diagnostics.Add(DSharpDiagnostics.Parser.ExpectedToken(kind, CurrentKind, MissingPosition));
            return CreateMissing(kind);
        }

        /// <summary>
        /// Add diagnostic for current position
        /// </summary>
        public void AddDiagnostic(DSharpDiagnosticMessage diagnostic) => _diagnostics.Add(diagnostic);

        /// <summary>
        /// Skip tokens until specified position. Skipped text becomes trivia of next token.
        /// This is the only place where stream tokens are mutated
        /// </summary>
        public void SkipToPosition(int targetPosition)
        {
            int start = Position;
            while (Position < targetPosition && !IsEndOfFile)
            {
                Position++;
            }
            if (Position == start)
            {
                return;
            }
            var span = DSharpTextSpan.FromBounds(_tokens[start].FullSpan.Start, _tokens[Position - 1].FullSpan.End);
            _tokens[Position] = _tokens[Position].WithSkippedTokens(span);
            _diagnostics.Add(DSharpDiagnostics.Parser.SkippedTokens(span, Position - start));
        }

        /// <summary>
        /// Skip tokens until any of stop kinds or end of file
        /// </summary>
        public void SkipTo(params ReadOnlySpan<DSharpTokenKind> stopKinds)
        {
            int target = Position;
            while (target < _tokens.Length - 1 && !stopKinds.Contains(_tokens[target].Kind))
            {
                target++;
            }
            SkipToPosition(target);
        }

        /// <summary>
        /// Skip single token. Guarantees parsing progress
        /// </summary>
        public void SkipOne() => SkipToPosition(Position + 1);

        /// <summary>
        /// Get end of file token node
        /// </summary>
        public DSharpTokenNode GetEndOfFile() => _tokens[^1];
        #endregion
    }
}
