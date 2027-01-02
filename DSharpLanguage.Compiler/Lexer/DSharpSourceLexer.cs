using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Runtime;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// D# lexer. Never throws on invalid source: bad input produces BadToken and diagnostics.
    /// Minus is always an operator (negative literals are parser job).
    /// '&gt;&gt;' is never combined (generics closing), '&lt;&lt;' is combined.
    /// '1.' lexes as number + dot for member access on literals
    /// </summary>
    public class DSharpSourceLexer
    {
        /// <summary>
        /// Is lexer tokenizing now
        /// </summary>
        public bool IsBusy { get; private set; }

        private bool IsEndOfFile => _position >= _source.Length;

        private string _source = string.Empty;
        private int _position;
        private object? _value;
        private readonly List<DSharpSyntaxToken> _tokens = [];
        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];
        private readonly List<DSharpSyntaxTrivia> _leadingTrivia = [];
        private readonly List<DSharpSyntaxTrivia> _trailingTrivia = [];
        private readonly StringBuilder _builder = new();

        #region Controls

        /// <summary>
        /// Lex source code
        /// </summary>
        public DSharpLexResult Lex(string source) => Lex(new DSharpSourceText(source));
        /// <summary>
        /// Lex source text
        /// </summary>
        public DSharpLexResult Lex(DSharpSourceText source)
        {
            if (IsBusy)
            {
                throw new InvalidOperationException("Lexer is busy now");
            }

            IsBusy = true;

            _source = source.Text;
            _position = 0;
            _tokens.Clear();
            _diagnostics.Clear();

            try
            {
                TokenizeImplementation();
            }
            finally
            {
                IsBusy = false;
            }

            return new(source, new([.. _tokens]), new([.. _diagnostics]));
        }

        private void TokenizeImplementation()
        {
            while (true)
            {
                ScanTrivia(trailing: false);

                if (IsEndOfFile)
                {
                    AddToken(DSharpTokenKind.EndOfFile, new(_position, 0));
                    break;
                }

                int start = _position;
                var kind = ScanToken();

                AddToken(kind, DSharpTextSpan.FromBounds(start, _position));
                ScanTrivia(trailing: true);
            }
        }

        private DSharpTokenKind ScanToken()
        {
            char current = Peek();

            if (current == '_' || char.IsLetter(current))
            {
                return ScanIdentifierOrKeyword(false);
            }
            if (current == '@')
            {
                GetNext();

                if (Peek() == '"')
                {
                    return ScanString(true);
                }
                if (Peek() == '_' || char.IsLetter(Peek()))
                {
                    return ScanIdentifierOrKeyword(true);
                }

                AddDiagnostic(DSharpDiagnostics.Lexer.UnexpectedCharacter('@', new(_position - 1, 1)));

                return DSharpTokenKind.BadToken;
            }
            if (char.IsAsciiDigit(current))
            {
                return ScanNumber();
            }
            if (current == '"')
            {
                return ScanString(false);
            }
            if (current == '\'')
            {
                return ScanChar();
            }

            return ScanOperatorOrPunctuation();
        }
        #endregion

        #region Trivia
        private void ScanTrivia(bool trailing)
        {
            var target = trailing ? _trailingTrivia : _leadingTrivia;

            while (!IsEndOfFile)
            {
                char current = Peek();

                if (current == '\r' || current == '\n')
                {
                    int start = _position;

                    GetNext();

                    if (current == '\r' && Peek() == '\n')
                    {
                        GetNext();
                    }

                    target.Add(new(DSharpTriviaKind.EndOfLine, SpanFrom(start)));

                    if (trailing)
                    {
                        break;
                    }

                    continue;
                }
                if (char.IsWhiteSpace(current))
                {
                    int start = _position;

                    while (!IsEndOfFile && char.IsWhiteSpace(Peek()) && Peek() != '\r' && Peek() != '\n')
                    {
                        GetNext();
                    }

                    target.Add(new(DSharpTriviaKind.Whitespace, SpanFrom(start)));

                    continue;
                }
                if (current == '/' && Peek(1) == '/')
                {
                    int start = _position;
                    _position += 2;

                    while (!IsEndOfFile && Peek() != '\r' && Peek() != '\n')
                    {
                        GetNext();
                    }

                    target.Add(new(DSharpTriviaKind.SingleLineComment, SpanFrom(start)));

                    continue;
                }
                if (current == '/' && Peek(1) == '*')
                {
                    int start = _position;
                    _position += 2;
                    bool hasNewLine = false;
                    bool closed = false;

                    while (!IsEndOfFile)
                    {
                        if (Peek() == '*' && Peek(1) == '/')
                        {
                            _position += 2;
                            closed = true;
                            break;
                        }

                        char c = GetNext();
                        hasNewLine |= c == '\r' || c == '\n';
                    }
                    if (!closed)
                    {
                        AddDiagnostic(DSharpDiagnostics.Lexer.UnterminatedComment(SpanFrom(start)));
                    }

                    target.Add(new(DSharpTriviaKind.MultiLineComment, SpanFrom(start)));

                    if (trailing && hasNewLine)
                    {
                        break;
                    }

                    continue;
                }

                break;
            }
        }
        #endregion

        #region Identifiers
        private DSharpTokenKind ScanIdentifierOrKeyword(bool verbatim)
        {
            int start = _position;

            while (!IsEndOfFile && (char.IsLetterOrDigit(Peek()) || Peek() == '_'))
            {
                GetNext();
            }

            string text = _source[start.._position];
            _value = text;

            if (!verbatim && Keywords.TryGetValue(text, out var keyword))
            {
                _value = keyword switch
                {
                    DSharpTokenKind.True => (DSharpLiteralValue)true,
                    DSharpTokenKind.False => (DSharpLiteralValue)false,
                    DSharpTokenKind.Null => DSharpLiteralValue.Null,
                    _ => null
                };

                return keyword;
            }

            return DSharpTokenKind.Identifier;
        }
        #endregion

        #region Numbers
        private DSharpTokenKind ScanNumber()
        {
            int start = _position;
            int radix = 10;

            if (Peek() == '0')
            {
                char prefix = char.ToLowerInvariant(Peek(1));
                radix = prefix switch
                {
                    'x' => 16,
                    'b' => 2,
                    'o' => 8,
                    _ => 10
                };

                if (radix != 10)
                {
                    _position += 2;
                }
            }

            ulong value = 0;
            bool overflow = false;
            int digitCount = 0;
            bool hasDot = false;
            bool hasExponent = false;

            while (!IsEndOfFile)
            {
                char current = Peek();

                if (current == '_')
                {
                    GetNext();
                    continue;
                }

                int digit = GetDigitValue(current);

                if (digit < 0)
                {
                    break;
                }
                if (digit >= radix)
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.InvalidNumber(SpanFrom(start), $"digit '{current}' is not valid for base {radix}"));
                    SwallowIdentifierTail();
                    _value = null;

                    return DSharpTokenKind.NumberLiteral;
                }

                unchecked
                {
                    if (value > (ulong.MaxValue - (ulong)digit) / (ulong)radix)
                    {
                        overflow = true;
                    }

                    value = value * (ulong)radix + (ulong)digit;
                }

                digitCount++;

                GetNext();
            }
            if (radix == 10)
            {
                if (Peek() == '.' && char.IsAsciiDigit(Peek(1)))
                {
                    hasDot = true;

                    GetNext();
                    ScanFractionDigits();
                }
                if ((Peek() == 'e' || Peek() == 'E') && IsExponentAhead())
                {
                    hasExponent = true;

                    GetNext();

                    if (Peek() == '+' || Peek() == '-')
                    {
                        GetNext();
                    }

                    ScanFractionDigits();
                }
            }

            string suffix = ScanNumberSuffix();

            if (char.IsLetterOrDigit(Peek()) || Peek() == '_')
            {
                AddDiagnostic(DSharpDiagnostics.Lexer.InvalidNumber(SpanFrom(start), "unexpected characters after number"));
                SwallowIdentifierTail();

                _value = null;

                return DSharpTokenKind.NumberLiteral;
            }
            if (digitCount == 0)
            {
                AddDiagnostic(DSharpDiagnostics.Lexer.InvalidNumber(SpanFrom(start), "no digits"));

                _value = null;

                return DSharpTokenKind.NumberLiteral;
            }

            bool isFloating = hasDot || hasExponent || suffix is "f" or "d" or "m";

            if (isFloating)
            {
                if (suffix is "u" or "l" or "ul")
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.InvalidNumberSuffix(SpanFrom(start), suffix));
                }

                _value = ParseFloatingNumber(start, suffix);
            }
            else
            {
                if (overflow)
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.NumberOverflow(SpanFrom(start)));
                    _value = null;
                }
                else
                {
                    _value = CreateIntegerLiteral(value, suffix);
                }
            }

            return DSharpTokenKind.NumberLiteral;
        }

        private void ScanFractionDigits()
        {
            while (!IsEndOfFile && (char.IsAsciiDigit(Peek()) || Peek() == '_'))
            {
                GetNext();
            }
        }
        private bool IsExponentAhead()
        {
            int offset = 1;

            if (Peek(offset) == '+' || Peek(offset) == '-')
            {
                offset++;
            }

            return char.IsAsciiDigit(Peek(offset));
        }
        private string ScanNumberSuffix()
        {
            char a = char.ToLowerInvariant(Peek());
            char b = char.ToLowerInvariant(Peek(1));

            if (a is 'f' or 'd' or 'm')
            {
                GetNext();
                return a.ToString();
            }
            if (a == 'u' && b == 'l' || a == 'l' && b == 'u')
            {
                _position += 2;
                return "ul";
            }
            if (a is 'u' or 'l')
            {
                GetNext();
                return a.ToString();
            }

            return string.Empty;
        }
        private void SwallowIdentifierTail()
        {
            while (!IsEndOfFile && (char.IsLetterOrDigit(Peek()) || Peek() == '_'))
            {
                GetNext();
            }
        }

        private DSharpLiteralValue CreateIntegerLiteral(ulong value, string suffix)
        {
            switch (suffix)
            {
                case "u":
                    return value <= uint.MaxValue ? (DSharpLiteralValue)(uint)value : (DSharpLiteralValue)value;
                case "l":
                    return value <= long.MaxValue ? (DSharpLiteralValue)(long)value : (DSharpLiteralValue)value;
                case "ul":
                    return (DSharpLiteralValue)value;
                default:
                    if (value <= int.MaxValue)
                    {
                        return (DSharpLiteralValue)(int)value;
                    }
                    if (value <= uint.MaxValue)
                    {
                        return (DSharpLiteralValue)(uint)value;
                    }
                    if (value <= long.MaxValue)
                    {
                        return (DSharpLiteralValue)(long)value;
                    }

                    return (DSharpLiteralValue)value;
            }
        }
        private DSharpLiteralValue? ParseFloatingNumber(int start, string suffix)
        {
            var text = _source[start..(_position - suffix.Length)];

            if (text.Contains('_'))
            {
                text = text.Replace("_", string.Empty);
            }

            const NumberStyles Styles = NumberStyles.Float;
            var culture = CultureInfo.InvariantCulture;
            var span = DSharpTextSpan.FromBounds(start, _position);

            bool Set(Func<DSharpLiteralValue> fabric)
            {
                _value = fabric();
                return true;
            }

            bool parsed = suffix switch
            {
                "f" => float.TryParse(text, Styles, culture, out var f) && Set(() => (DSharpLiteralValue)f),
                "m" => decimal.TryParse(text, Styles, culture, out var m) && Set(() => (DSharpLiteralValue)m),
                _ => double.TryParse(text, Styles, culture, out var d) && Set(() => (DSharpLiteralValue)d)
            };

            if (!parsed)
            {
                AddDiagnostic(DSharpDiagnostics.Lexer.InvalidNumber(span, "unable to parse floating point number"));
                return null;
            }

            return (DSharpLiteralValue?)_value;
        }
        private static int GetDigitValue(char c)
        {
            if (char.IsAsciiDigit(c))
            {
                return c - '0';
            }
            if (c is >= 'a' and <= 'f')
            {
                return c - 'a' + 10;
            }
            if (c is >= 'A' and <= 'F')
            {
                return c - 'A' + 10;
            }

            return -1;
        }

        #endregion

        #region Strings and chars

        private DSharpTokenKind ScanString(bool verbatim)
        {
            int start = _position;

            GetNext(); // opening quote

            int contentStart = _position;

            _builder.Clear();

            bool escaped = false;
            bool closed = false;

            while (true)
            {
                if (IsEndOfFile)
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.UnterminatedString(SpanFrom(start)));
                    break;
                }

                char current = Peek();

                if (!verbatim && (current == '\r' || current == '\n'))
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.NewLineInString(SpanFrom(start)));
                    break;
                }
                if (current == '"')
                {
                    if (verbatim && Peek(1) == '"')
                    {
                        _builder.Append('"');
                        escaped = true;
                        _position += 2;
                        continue;
                    }

                    GetNext();
                    closed = true;

                    break;
                }
                if (!verbatim && current == '\\')
                {
                    GetNext();
                    escaped = true;
                    ScanEscapeSequence();
                    continue;
                }

                _builder.Append(GetNext());
            }

            int contentEnd = closed ? _position - 1 : _position;
            string text = escaped ? _builder.ToString() : _source[contentStart..contentEnd];
            _value = (DSharpLiteralValue)text;

            return DSharpTokenKind.StringLiteral;
        }
        private DSharpTokenKind ScanChar()
        {
            int start = _position;

            GetNext(); // opening quote
            _builder.Clear();

            if (Peek() == '\'')
            {
                GetNext();
                AddDiagnostic(DSharpDiagnostics.Lexer.EmptyCharLiteral(SpanFrom(start)));
                _value = (DSharpLiteralValue)'\0';

                return DSharpTokenKind.CharLiteral;
            }
            if (Peek() == '\\')
            {
                GetNext();
                ScanEscapeSequence();
            }
            else if (!IsEndOfFile && Peek() != '\r' && Peek() != '\n')
            {
                _builder.Append(GetNext());
            }
            if (Peek() != '\'')
            {
                if (IsEndOfFile || Peek() == '\r' || Peek() == '\n')
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.UnterminatedChar(SpanFrom(start)));
                }
                else
                {
                    AddDiagnostic(DSharpDiagnostics.Lexer.MultipleCharsInLiteral(SpanFrom(start)));

                    while (!IsEndOfFile && Peek() != '\'' && Peek() != '\r' && Peek() != '\n')
                    {
                        GetNext();
                    }
                    if (Peek() == '\'')
                    {
                        GetNext();
                    }
                }
            }
            else
            {
                GetNext();
            }

            _value = (DSharpLiteralValue)(_builder.Length > 0 ? _builder[0] : '\0');

            return DSharpTokenKind.CharLiteral;
        }
        private void ScanEscapeSequence()
        {
            int start = _position - 1;

            if (IsEndOfFile)
            {
                AddDiagnostic(DSharpDiagnostics.Lexer.InvalidEscapeSequence(SpanFrom(start), '\\'));
                return;
            }

            char escape = GetNext();

            switch (escape)
            {
                case 'n':
                    _builder.Append('\n');
                    break;
                case 'r':
                    _builder.Append('\r');
                    break;
                case 't':
                    _builder.Append('\t');
                    break;
                case '0':
                    _builder.Append('\0');
                    break;
                case 'a':
                    _builder.Append('\a');
                    break;
                case 'b':
                    _builder.Append('\b');
                    break;
                case 'f':
                    _builder.Append('\f');
                    break;
                case 'v':
                    _builder.Append('\v');
                    break;
                case '\\':
                    _builder.Append('\\');
                    break;
                case '"':
                    _builder.Append('"');
                    break;
                case '\'':
                    _builder.Append('\'');
                    break;
                case 'u':
                    ScanUnicodeEscape(start, 4, 4);
                    break;
                case 'U':
                    ScanUnicodeEscape(start, 8, 8);
                    break;
                case 'x':
                    ScanUnicodeEscape(start, 1, 4);
                    break;
                default:
                    AddDiagnostic(DSharpDiagnostics.Lexer.InvalidEscapeSequence(SpanFrom(start), escape));
                    _builder.Append(escape);
                    break;
            }
        }
        private void ScanUnicodeEscape(int start, int minDigits, int maxDigits)
        {
            uint code = 0;
            int digits = 0;

            while (digits < maxDigits)
            {
                int digit = GetDigitValue(Peek());

                if (digit < 0 || digit > 15)
                {
                    break;
                }

                code = code * 16 + (uint)digit;
                digits++;

                GetNext();
            }
            if (digits < minDigits || code > 0x10FFFF || code is >= 0xD800 and <= 0xDFFF)
            {
                AddDiagnostic(DSharpDiagnostics.Lexer.InvalidUnicodeEscape(DSharpTextSpan.FromBounds(start, _position)));
                return;
            }
            if (code <= 0xFFFF)
            {
                _builder.Append((char)code);
            }
            else
            {
                _builder.Append(char.ConvertFromUtf32((int)code));
            }
        }

        #endregion

        #region Operators

        private DSharpTokenKind ScanOperatorOrPunctuation()
        {
            int start = _position;
            char current = GetNext();
            char next = Peek();

            switch (current)
            {
                case '=':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.Equal;
                    }
                    if (next == '>')
                    {
                        GetNext();
                        return DSharpTokenKind.Lambda;
                    }

                    return DSharpTokenKind.Assign;
                case '!':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.NotEqual;
                    }

                    return DSharpTokenKind.Not;
                case '<':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.LessEqual;
                    }
                    if (next == '<')
                    {
                        GetNext();
                        return DSharpTokenKind.ShiftLeft;
                    }

                    return DSharpTokenKind.Less;
                case '>':
                    // '>>' is not combined: generics closing (List<List<int>>)
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.GreaterEqual;
                    }

                    return DSharpTokenKind.Greater;
                case '&':
                    if (next == '&')
                    {
                        GetNext();
                        return DSharpTokenKind.LogicalAnd;
                    }
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.AndAssign;
                    }

                    return DSharpTokenKind.And;
                case '|':
                    if (next == '|')
                    {
                        GetNext();
                        return DSharpTokenKind.LogicalOr;
                    }
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.OrAssign;
                    }

                    return DSharpTokenKind.Or;
                case '+':
                    if (next == '+')
                    {
                        GetNext();
                        return DSharpTokenKind.Increment;
                    }
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.PlusAssign;
                    }

                    return DSharpTokenKind.Plus;
                case '-':
                    if (next == '-')
                    {
                        GetNext();
                        return DSharpTokenKind.Decrement;
                    }
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.MinusAssign;
                    }
                    if (next == '>')
                    {
                        GetNext();
                        return DSharpTokenKind.Arrow;
                    }

                    return DSharpTokenKind.Minus;
                case '*':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.MultiplyAssign;
                    }

                    return DSharpTokenKind.Multiply;
                case '/':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.DivideAssign;
                    }

                    return DSharpTokenKind.Divide;
                case '%':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.ModAssign;
                    }

                    return DSharpTokenKind.Mod;
                case '^':
                    if (next == '=')
                    {
                        GetNext();
                        return DSharpTokenKind.XorAssign;
                    }

                    return DSharpTokenKind.Xor;
                case '?':
                    if (next == '?')
                    {
                        GetNext();
                        if (Peek() == '=')
                        {
                            GetNext();
                            return DSharpTokenKind.AssignIfNull;
                        }

                        return DSharpTokenKind.IfNull;
                    }
                    if (next == '.')
                    {
                        GetNext();
                        return DSharpTokenKind.QuestionDot;
                    }

                    return DSharpTokenKind.Question;
                case '(':
                    return DSharpTokenKind.LeftParen;
                case ')':
                    return DSharpTokenKind.RightParen;
                case '{':
                    return DSharpTokenKind.LeftBrace;
                case '}':
                    return DSharpTokenKind.RightBrace;
                case '[':
                    return DSharpTokenKind.LeftBracket;
                case ']':
                    return DSharpTokenKind.RightBracket;
                case ',':
                    return DSharpTokenKind.Comma;
                case '.':
                    return DSharpTokenKind.Dot;
                case ';':
                    return DSharpTokenKind.Semicolon;
                case ':':
                    return DSharpTokenKind.Colon;
                case '~':
                    return DSharpTokenKind.Tilde;
                default:
                    AddDiagnostic(DSharpDiagnostics.Lexer.UnexpectedCharacter(current, SpanFrom(start)));
                    return DSharpTokenKind.BadToken;
            }
        }
        #endregion

        #region Extra

        private char Peek(int offset = 0)
        {
            int index = _position + offset;
            return (uint)index < (uint)_source.Length ? _source[index] : '\0';
        }

        private char GetNext() => _source[_position++];
        private DSharpTextSpan SpanFrom(int start) => DSharpTextSpan.FromBounds(start, _position);

        private void AddDiagnostic(DSharpDiagnosticMessage diagnostic) => _diagnostics.Add(diagnostic);
        private void AddToken(DSharpTokenKind kind, DSharpTextSpan span)
        {
            DSharpSyntaxTrivia[] leading = _leadingTrivia.Count > 0 ? [.. _leadingTrivia] : [];
            DSharpSyntaxTrivia[] trailing = _trailingTrivia.Count > 0 ? [.. _trailingTrivia] : [];
            _tokens.Add(new(kind, span, leading, trailing, _value));
            _leadingTrivia.Clear();
            _trailingTrivia.Clear();
            _value = null;
        }

        #endregion

        #region Static

        private static ReadOnlyDictionary<string, DSharpTokenKind> Keywords
        {
            get
            {
                if (field == null)
                {
                    Dictionary<string, DSharpTokenKind> keywords = [];

                    foreach (var info in DSharpTokenKindHelper.Values.Values)
                    {
                        if (info.Keyword != null)
                        {
                            keywords.Add(info.Keyword.Name, info.Value);
                        }
                    }

                    field = new(keywords);
                }
                return field;
            }
        }

        /// <summary>
        /// Lex source code with new lexer instance
        /// </summary>
        public static DSharpLexResult LexSource(string source) => new DSharpSourceLexer().Lex(source);
        /// <summary>
        /// Lex source file with new lexer instance
        /// </summary>
        public static DSharpLexResult LexFile(string filePath) => new DSharpSourceLexer().Lex(DSharpSourceText.FromFile(filePath));

        #endregion
    }
}
