using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Binary operator precedence table (C# compatible)
    /// </summary>
    internal static class DSharpOperatorPrecedence
    {
        public const int None = 0;
        public const int Assignment = 1;
        public const int Conditional = 2;
        public const int Switch = 2;
        public const int NullCoalescing = 3;
        public const int LogicalOr = 4;
        public const int LogicalAnd = 5;
        public const int BitwiseOr = 6;
        public const int BitwiseXor = 7;
        public const int BitwiseAnd = 8;
        public const int Equality = 9;
        public const int Relational = 10;
        public const int Shift = 11;
        public const int Additive = 12;
        public const int Multiplicative = 13;
        public const int Unary = 14;
        public const int Postfix = 15;

        /// <summary>
        /// Get precedence of binary operator token
        /// </summary>
        public static int Get(DSharpTokenKind kind) => kind switch
        {
            DSharpTokenKind.Assign or DSharpTokenKind.PlusAssign or DSharpTokenKind.MinusAssign or
            DSharpTokenKind.MultiplyAssign or DSharpTokenKind.DivideAssign or DSharpTokenKind.ModAssign or
            DSharpTokenKind.AndAssign or DSharpTokenKind.OrAssign or DSharpTokenKind.XorAssign or
            DSharpTokenKind.AssignIfNull => Assignment,
            DSharpTokenKind.IfNull => NullCoalescing,
            DSharpTokenKind.LogicalOr => LogicalOr,
            DSharpTokenKind.LogicalAnd => LogicalAnd,
            DSharpTokenKind.Or => BitwiseOr,
            DSharpTokenKind.Xor => BitwiseXor,
            DSharpTokenKind.And => BitwiseAnd,
            DSharpTokenKind.Equal or DSharpTokenKind.NotEqual => Equality,
            DSharpTokenKind.Less or DSharpTokenKind.Greater or
            DSharpTokenKind.LessEqual or DSharpTokenKind.GreaterEqual or
            DSharpTokenKind.Is or DSharpTokenKind.As => Relational,
            DSharpTokenKind.ShiftLeft or DSharpTokenKind.ShiftRight => Shift,
            DSharpTokenKind.Plus or DSharpTokenKind.Minus => Additive,
            DSharpTokenKind.Multiply or DSharpTokenKind.Divide or DSharpTokenKind.Mod => Multiplicative,
            _ => None
        };
        /// <summary>
        /// Is operator with this precedence right associative
        /// </summary>
        public static bool IsRightAssociative(int precedence) => precedence is Assignment or Conditional or NullCoalescing;
        /// <summary>
        /// Is token a prefix unary operator
        /// </summary>
        public static bool IsPrefixUnary(DSharpTokenKind kind) => kind is
            DSharpTokenKind.Not or DSharpTokenKind.Minus or DSharpTokenKind.Tilde or
            DSharpTokenKind.Increment or DSharpTokenKind.Decrement or
            DSharpTokenKind.And or DSharpTokenKind.Multiply or DSharpTokenKind.Await;
        /// <summary>
        /// Is token a postfix unary operator
        /// </summary>
        public static bool IsPostfixUnary(DSharpTokenKind kind) => kind is DSharpTokenKind.Increment or DSharpTokenKind.Decrement;
        /// <summary>
        /// Can token start an expression. Used for cast disambiguation
        /// </summary>
        public static bool CanStartExpression(DSharpTokenKind kind) => kind is
            DSharpTokenKind.Identifier or DSharpTokenKind.NumberLiteral or DSharpTokenKind.StringLiteral or
            DSharpTokenKind.CharLiteral or DSharpTokenKind.True or DSharpTokenKind.False or DSharpTokenKind.Null or
            DSharpTokenKind.LeftParen or DSharpTokenKind.LeftBracket or
            DSharpTokenKind.New or DSharpTokenKind.Stackalloc or DSharpTokenKind.Delegate or
            DSharpTokenKind.TypeOf or DSharpTokenKind.NameOf or DSharpTokenKind.SizeOf or
            DSharpTokenKind.This or DSharpTokenKind.Base or DSharpTokenKind.Throw or
            DSharpTokenKind.Not or DSharpTokenKind.Tilde or DSharpTokenKind.Minus or
            DSharpTokenKind.Increment or DSharpTokenKind.Decrement or
            DSharpTokenKind.And or DSharpTokenKind.Multiply or DSharpTokenKind.Await or
            DSharpTokenKind.Ref or DSharpTokenKind.Out;
    }
}
