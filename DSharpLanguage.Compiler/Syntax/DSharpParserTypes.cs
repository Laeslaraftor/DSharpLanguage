using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    public partial class DSharpParser
    {
        #region Types
        /// <summary>
        /// Parse type with all suffixes
        /// </summary>
        private DSharpTypeNode ParseType(bool allowVar = true) => ParseTypeSuffixes(ParseTypeName(allowVar));

        private DSharpTypeNode ParseTypeSuffixes(DSharpTypeNode type, bool allowArraySuffixes = true)
        {
            while (true)
            {
                if (_stream.Check(DSharpTokenKind.Question))
                {
                    type = new DSharpNullableTypeNode(type, _stream.Eat());
                }
                else if (_stream.Check(DSharpTokenKind.Multiply))
                {
                    type = new DSharpPointerTypeNode(type, _stream.Eat());
                }
                else if (allowArraySuffixes && _stream.Check(DSharpTokenKind.LeftBracket) && IsEmptyRankAhead())
                {
                    var open = _stream.Eat();
                    while (_stream.Check(DSharpTokenKind.Comma))
                    {
                        _stream.Eat();
                    }
                    var close = _stream.Expect(DSharpTokenKind.RightBracket);
                    type = new DSharpArrayTypeNode(type, new(open, null, close));
                }
                else
                {
                    return type;
                }
            }
        }

        private DSharpTypeNode ParseTypeName(bool allowVar)
        {
            DSharpTypeNode type;
            if (IsPredefinedType(_stream.CurrentKind, allowVar))
            {
                type = new DSharpNameTypeNode(_stream.Eat(), null);
            }
            else if (_stream.Check(DSharpTokenKind.Identifier))
            {
                var name = _stream.Eat();
                Speculate(TryParseTypeArguments, out var arguments);
                type = new DSharpNameTypeNode(name, arguments);
            }
            else
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.InvalidType(_stream.CurrentPosition));
                return new DSharpNameTypeNode(DSharpTokenNode.Missing(DSharpTokenKind.Identifier, _stream.CurrentPosition), null);
            }
            while (_stream.Check(DSharpTokenKind.Dot) && _stream.Check(DSharpTokenKind.Identifier, 1))
            {
                var dot = _stream.Eat();
                var name = _stream.Eat();
                Speculate(TryParseTypeArguments, out var arguments);
                type = new DSharpQualifiedTypeNode(type, dot, new(name, arguments));
            }
            return type;
        }

        /// <summary>
        /// Try parse type argument list. Returns null when '&lt;' starts comparison instead of generics
        /// </summary>
        private DSharpTypeArgumentListNode? TryParseTypeArguments()
        {
            if (!_stream.Check(DSharpTokenKind.Less))
            {
                return null;
            }
            int start = _stream.Position;
            var open = _stream.Eat();
            List<DSharpTypeNode> arguments = [];
            List<DSharpTokenNode> separators = [];
            while (true)
            {
                if (!IsTypeStart(_stream.CurrentKind))
                {
                    _stream.Position = start;
                    return null;
                }
                arguments.Add(ParseType());
                if (_stream.Check(DSharpTokenKind.Comma))
                {
                    separators.Add(_stream.Eat());
                    continue;
                }
                break;
            }
            // closing always consumes single '>' so nested generics (List<List<int>>) work
            if (!_stream.Check(DSharpTokenKind.Greater))
            {
                _stream.Position = start;
                return null;
            }
            var close = _stream.Eat();
            if (!CanFollowTypeArguments(_stream.CurrentKind))
            {
                _stream.Position = start;
                return null;
            }
            return new(open, SeparatedList(arguments, separators), close);
        }

        private static bool CanFollowTypeArguments(DSharpTokenKind kind) => kind is
            DSharpTokenKind.Identifier or DSharpTokenKind.Dot or DSharpTokenKind.LeftParen or
            DSharpTokenKind.LeftBracket or DSharpTokenKind.RightParen or DSharpTokenKind.RightBracket or
            DSharpTokenKind.RightBrace or DSharpTokenKind.Comma or DSharpTokenKind.Semicolon or
            DSharpTokenKind.Colon or DSharpTokenKind.Question or DSharpTokenKind.QuestionDot or
            DSharpTokenKind.Lambda or DSharpTokenKind.Where or DSharpTokenKind.Assign or
            DSharpTokenKind.Equal or DSharpTokenKind.NotEqual or DSharpTokenKind.Less or
            DSharpTokenKind.Greater or DSharpTokenKind.Multiply or DSharpTokenKind.EndOfFile or
            DSharpTokenKind.Is or DSharpTokenKind.As or DSharpTokenKind.LeftBrace;

        private bool IsEmptyRankAhead()
        {
            int offset = 1;
            while (_stream.Check(DSharpTokenKind.Comma, offset))
            {
                offset++;
            }
            return _stream.Check(DSharpTokenKind.RightBracket, offset);
        }

        private static bool IsPredefinedType(DSharpTokenKind kind, bool allowVar) => kind is
            DSharpTokenKind.Object or DSharpTokenKind.String or DSharpTokenKind.Char or
            DSharpTokenKind.Bool or DSharpTokenKind.Byte or DSharpTokenKind.SByte or
            DSharpTokenKind.Short or DSharpTokenKind.UShort or DSharpTokenKind.Int or DSharpTokenKind.UInt or
            DSharpTokenKind.Long or DSharpTokenKind.ULong or DSharpTokenKind.Nint or DSharpTokenKind.Nuint or
            DSharpTokenKind.Float or DSharpTokenKind.Double or DSharpTokenKind.Decimal or DSharpTokenKind.Void ||
            (allowVar && kind == DSharpTokenKind.Var);

        private static bool IsTypeStart(DSharpTokenKind kind) => kind == DSharpTokenKind.Identifier || IsPredefinedType(kind, true);
        #endregion
    }
}
