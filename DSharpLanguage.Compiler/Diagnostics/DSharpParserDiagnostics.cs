using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        public static class Parser
        {
            public const string ExpectedTokenId = "DS1001";
            public const string UnexpectedTokenId = "DS1002";
            public const string UnterminatedBlockId = "DS1003";
            public const string InvalidExpressionStartId = "DS1004";
            public const string InvalidTypeId = "DS1005";
            public const string InvalidPatternId = "DS1006";
            public const string SkippedTokensId = "DS1007";
            public const string InvalidModifierId = "DS1008";
            public const string MissingCatchOrFinallyId = "DS1009";

            public static DSharpDiagnosticMessage ExpectedToken(DSharpTokenKind expected, DSharpTokenKind actual, int position)
                => Error(ExpectedTokenId, new(position, 0), $"Expected '{expected.GetFixedText() ?? expected.ToString()}', got '{actual.GetFixedText() ?? actual.ToString()}'");
            public static DSharpDiagnosticMessage UnexpectedToken(DSharpTokenKind actual, int position)
                => Error(UnexpectedTokenId, new(position, 0), $"Unexpected token '{actual.GetFixedText() ?? actual.ToString()}'");
            public static DSharpDiagnosticMessage UnterminatedBlock(DSharpTextSpan span)
                => Error(UnterminatedBlockId, span, "Unterminated block, '}' expected");
            public static DSharpDiagnosticMessage InvalidExpressionStart(DSharpTokenKind actual, int position)
                => Error(InvalidExpressionStartId, new(position, 0), $"Expression expected, got '{actual.GetFixedText() ?? actual.ToString()}'");
            public static DSharpDiagnosticMessage InvalidType(int position)
                => Error(InvalidTypeId, new(position, 0), "Type expected");
            public static DSharpDiagnosticMessage InvalidPattern(int position)
                => Error(InvalidPatternId, new(position, 0), "Pattern expected");
            public static DSharpDiagnosticMessage SkippedTokens(DSharpTextSpan span, int count)
                => Error(SkippedTokensId, span, $"{count} token(s) skipped during error recovery");
            public static DSharpDiagnosticMessage InvalidModifier(DSharpTokenKind modifier, DSharpTextSpan span)
                => Error(InvalidModifierId, span, $"Modifier '{modifier.GetFixedText()}' is not valid in this context");
            public static DSharpDiagnosticMessage MissingCatchOrFinally(DSharpTextSpan span)
                => Error(MissingCatchOrFinallyId, span, "Try statement requires at least one catch or finally clause");
        }
    }
}
