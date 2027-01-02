using DSharpLanguage.Compiler.Ast;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Extensions for token kinds
    /// </summary>
    public static class DSharpLexerExtensions
    {
        extension(DSharpTokenKind kind)
        {
            /// <summary>
            /// Is kind a keyword (including true/false/null)
            /// </summary>
            public bool IsKeyword() => kind is >= DSharpTokenKind.Var and <= DSharpTokenKind.Null;
            /// <summary>
            /// Is kind a literal
            /// </summary>
            public bool IsLiteral() => kind is DSharpTokenKind.NumberLiteral or
                                               DSharpTokenKind.StringLiteral or
                                               DSharpTokenKind.CharLiteral or
                                               DSharpTokenKind.True or
                                               DSharpTokenKind.False or
                                               DSharpTokenKind.Null;
            /// <summary>
            /// Is kind an operator or punctuation
            /// </summary>
            public bool IsOperatorOrPunctuation() => kind is >= DSharpTokenKind.Assign and <= DSharpTokenKind.Tilde;
            /// <summary>
            /// Map token to binary operator. Returns null when kind is not a binary operator
            /// </summary>
            public DSharpBinaryOperator? ToBinaryOperator() => kind switch
            {
                DSharpTokenKind.Plus => DSharpBinaryOperator.Plus,
                DSharpTokenKind.Minus => DSharpBinaryOperator.Minus,
                DSharpTokenKind.Multiply => DSharpBinaryOperator.Multiply,
                DSharpTokenKind.Divide => DSharpBinaryOperator.Divide,
                DSharpTokenKind.Mod => DSharpBinaryOperator.Mod,
                DSharpTokenKind.ShiftLeft => DSharpBinaryOperator.ShiftLeft,
                DSharpTokenKind.ShiftRight => DSharpBinaryOperator.ShiftRight,
                DSharpTokenKind.And => DSharpBinaryOperator.And,
                DSharpTokenKind.Or => DSharpBinaryOperator.Or,
                DSharpTokenKind.Xor => DSharpBinaryOperator.LogicalXor,
                DSharpTokenKind.LogicalAnd => DSharpBinaryOperator.LogicalAnd,
                DSharpTokenKind.LogicalOr => DSharpBinaryOperator.LogicalOr,
                DSharpTokenKind.Equal => DSharpBinaryOperator.LogicalEquals,
                DSharpTokenKind.NotEqual => DSharpBinaryOperator.LogicalNotEquals,
                DSharpTokenKind.Less => DSharpBinaryOperator.LogicalLess,
                DSharpTokenKind.LessEqual => DSharpBinaryOperator.LogicalLessOrEquals,
                DSharpTokenKind.Greater => DSharpBinaryOperator.LogicalGreater,
                DSharpTokenKind.GreaterEqual => DSharpBinaryOperator.LogicalGreaterOrEquals,
                _ => null
            };
            /// <summary>
            /// Map token to unary operator. Returns null when kind is not an unary operator
            /// </summary>
            public DSharpUnaryOperator? ToUnaryOperator() => kind switch
            {
                DSharpTokenKind.Not => DSharpUnaryOperator.Not,
                DSharpTokenKind.Minus => DSharpUnaryOperator.Minus,
                DSharpTokenKind.Increment => DSharpUnaryOperator.Increment,
                DSharpTokenKind.Decrement => DSharpUnaryOperator.Decrement,
                DSharpTokenKind.Tilde => DSharpUnaryOperator.BitInvert,
                DSharpTokenKind.And => DSharpUnaryOperator.AddressOf,
                DSharpTokenKind.Multiply => DSharpUnaryOperator.Dereference,
                _ => null
            };
            /// <summary>
            /// Map token to assignment operator. Returns null when kind is not an assignment operator
            /// </summary>
            public DSharpAssignmentOperator? ToAssignmentOperator() => kind switch
            {
                DSharpTokenKind.Assign => DSharpAssignmentOperator.Assign,
                DSharpTokenKind.AssignIfNull => DSharpAssignmentOperator.AssignIfNull,
                DSharpTokenKind.PlusAssign => DSharpAssignmentOperator.PlusAssign,
                DSharpTokenKind.MinusAssign => DSharpAssignmentOperator.MinusAssign,
                DSharpTokenKind.DivideAssign => DSharpAssignmentOperator.DivideAssign,
                DSharpTokenKind.MultiplyAssign => DSharpAssignmentOperator.MultiplyAssign,
                DSharpTokenKind.ModAssign => DSharpAssignmentOperator.ModAssign,
                DSharpTokenKind.AndAssign => DSharpAssignmentOperator.AndAssign,
                DSharpTokenKind.OrAssign => DSharpAssignmentOperator.OrAssign,
                DSharpTokenKind.XorAssign => DSharpAssignmentOperator.XorAssign,
                _ => null
            };
            /// <summary>
            /// Get fixed text for keywords, operators and punctuation.
            /// Returns null for kinds with variable text (identifiers, literals)
            /// </summary>
            public string? GetFixedText()
            {
                if (kind.IsKeyword())
                {
                    return DSharpTokenKindHelper.Values[kind].Keyword?.Name;
                }
                return kind switch
                {
                    DSharpTokenKind.Assign => "=",
                    DSharpTokenKind.AssignIfNull => "??=",
                    DSharpTokenKind.IfNull => "??",
                    DSharpTokenKind.Plus => "+",
                    DSharpTokenKind.Minus => "-",
                    DSharpTokenKind.Multiply => "*",
                    DSharpTokenKind.Divide => "/",
                    DSharpTokenKind.Mod => "%",
                    DSharpTokenKind.ShiftLeft => "<<",
                    DSharpTokenKind.ShiftRight => ">>",
                    DSharpTokenKind.Xor => "^",
                    DSharpTokenKind.Equal => "==",
                    DSharpTokenKind.NotEqual => "!=",
                    DSharpTokenKind.Less => "<",
                    DSharpTokenKind.Greater => ">",
                    DSharpTokenKind.LessEqual => "<=",
                    DSharpTokenKind.GreaterEqual => ">=",
                    DSharpTokenKind.LogicalAnd => "&&",
                    DSharpTokenKind.LogicalOr => "||",
                    DSharpTokenKind.And => "&",
                    DSharpTokenKind.Or => "|",
                    DSharpTokenKind.Not => "!",
                    DSharpTokenKind.Increment => "++",
                    DSharpTokenKind.Decrement => "--",
                    DSharpTokenKind.PlusAssign => "+=",
                    DSharpTokenKind.MinusAssign => "-=",
                    DSharpTokenKind.DivideAssign => "/=",
                    DSharpTokenKind.MultiplyAssign => "*=",
                    DSharpTokenKind.ModAssign => "%=",
                    DSharpTokenKind.OrAssign => "|=",
                    DSharpTokenKind.AndAssign => "&=",
                    DSharpTokenKind.XorAssign => "^=",
                    DSharpTokenKind.Lambda => "=>",
                    DSharpTokenKind.Arrow => "->",
                    DSharpTokenKind.LeftParen => "(",
                    DSharpTokenKind.RightParen => ")",
                    DSharpTokenKind.LeftBrace => "{",
                    DSharpTokenKind.RightBrace => "}",
                    DSharpTokenKind.LeftBracket => "[",
                    DSharpTokenKind.RightBracket => "]",
                    DSharpTokenKind.Comma => ",",
                    DSharpTokenKind.Dot => ".",
                    DSharpTokenKind.Semicolon => ";",
                    DSharpTokenKind.Colon => ":",
                    DSharpTokenKind.Question => "?",
                    DSharpTokenKind.QuestionDot => "?.",
                    DSharpTokenKind.Tilde => "~",
                    DSharpTokenKind.EndOfFile => string.Empty,
                    _ => null
                };
            }
        }
    }
}
