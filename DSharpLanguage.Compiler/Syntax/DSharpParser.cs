using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// D# parser. Never throws on invalid source: produces missing tokens and diagnostics.
    /// Expression parsing is Pratt based with single precedence table, postfix chain is parsed at primary level,
    /// so tree is never reparented after creation
    /// </summary>
    public partial class DSharpParser
    {
        /// <summary>
        /// Is parser working now
        /// </summary>
        public bool IsBusy { get; private set; }

        private DSharpParserStream _stream = null!;
        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];

        #region Controls
        /// <summary>
        /// Parse single expression from source
        /// </summary>
        public DSharpSyntaxTree ParseExpression(string source) => ParseExpression(DSharpSourceLexer.LexSource(source));

        /// <summary>
        /// Parse single expression from lex result
        /// </summary>
        public DSharpSyntaxTree ParseExpression(DSharpLexResult lexResult) => Parse(lexResult, static p => p.ParseExpressionCore());

        /// <summary>
        /// Parse single type from source
        /// </summary>
        public DSharpSyntaxTree ParseType(string source) => ParseType(DSharpSourceLexer.LexSource(source));

        /// <summary>
        /// Parse single type from lex result
        /// </summary>
        public DSharpSyntaxTree ParseType(DSharpLexResult lexResult) => Parse(lexResult, static p => p.ParseType());

        /// <summary>
        /// Parse block from source
        /// </summary>
        public DSharpSyntaxTree ParseBlock(string source) => ParseBlock(DSharpSourceLexer.LexSource(source));

        /// <summary>
        /// Parse block from lex result
        /// </summary>
        public DSharpSyntaxTree ParseBlock(DSharpLexResult lexResult) => Parse(lexResult, static p => p.ParseBlock());

        /// <summary>
        /// Parse statement list until end of file
        /// </summary>
        public DSharpSyntaxTree ParseStatements(DSharpLexResult lexResult) => Parse(lexResult, static p =>
        {
            var statements = p.ParseStatementList(DSharpTokenKind.EndOfFile);
            return new DSharpSyntaxListNode<DSharpStatementNode>(statements);
        });
        #endregion

        #region Extra
        private DSharpSyntaxTree Parse(DSharpLexResult lexResult, Func<DSharpParser, DSharpSyntaxNode> rootParser)
        {
            if (IsBusy)
            {
                throw new InvalidOperationException("Parser is busy now");
            }
            IsBusy = true;
            _diagnostics.Clear();
            _diagnostics.AddRange(lexResult.Diagnostics);
            _stream = new(lexResult, _diagnostics);
            try
            {
                var root = rootParser(this);
                if (!_stream.IsEndOfFile)
                {
                    _stream.AddDiagnostic(DSharpDiagnostics.Parser.UnexpectedToken(_stream.CurrentKind, _stream.CurrentPosition));
                    _stream.SkipTo(DSharpTokenKind.EndOfFile);
                }
                return new(lexResult.Source, root, _stream.GetEndOfFile(), new([.. _diagnostics]));
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Run parser speculatively. On failure position and diagnostics are restored.
        /// Speculative parsers must not use recovery (SkipTo/SkipOne), only Expect
        /// </summary>
        private bool Speculate<T>(Func<T?> parser, out T? result) where T : DSharpSyntaxNode
        {
            int position = _stream.Position;
            int diagnosticsCount = _diagnostics.Count;
            result = parser();
            if (result != null)
            {
                return true;
            }
            _stream.Position = position;
            if (_diagnostics.Count > diagnosticsCount)
            {
                _diagnostics.RemoveRange(diagnosticsCount, _diagnostics.Count - diagnosticsCount);
            }
            return false;
        }

        private DSharpSyntaxListNode<T> ListNode<T>(IReadOnlyList<T> nodes) where T : DSharpSyntaxNode
            => new(nodes);

        private DSharpSeparatedListNode<T> SeparatedList<T>(IReadOnlyList<T> nodes, IReadOnlyList<DSharpTokenNode> separators) where T : DSharpSyntaxNode
            => new(nodes, separators);
        #endregion

        #region Static

        public static DSharpSyntaxTree ParseSource(string source) => new DSharpParser().ParseCompilationUnit(DSharpSourceLexer.LexSource(source));
        public static DSharpSyntaxTree ParseFile(string filePath) => new DSharpParser().ParseCompilationUnit(DSharpSourceLexer.LexFile(filePath));
        public static DSharpSyntaxTree Parse(DSharpLexResult lexResult) => new DSharpParser().ParseCompilationUnit(lexResult);

        #endregion
    }
}
