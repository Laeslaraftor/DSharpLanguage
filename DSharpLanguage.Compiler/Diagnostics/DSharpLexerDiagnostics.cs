using DSharpLanguage.Compiler.Lexer;


namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        public static class Lexer
        {
            public const string UnexpectedCharacterId = "DS0001";
            public const string UnterminatedStringId = "DS0002";
            public const string NewLineInStringId = "DS0003";
            public const string UnterminatedCharId = "DS0004";
            public const string EmptyCharLiteralId = "DS0005";
            public const string MultipleCharsInLiteralId = "DS0006";
            public const string InvalidEscapeSequenceId = "DS0007";
            public const string InvalidUnicodeEscapeId = "DS0008";
            public const string UnterminatedCommentId = "DS0009";
            public const string InvalidNumberId = "DS0010";
            public const string NumberOverflowId = "DS0011";
            public const string InvalidNumberSuffixId = "DS0012";

            public static DSharpDiagnosticMessage UnexpectedCharacter(char character, DSharpTextSpan span) => Error(UnexpectedCharacterId, span, $"Unexpected character '{character}'");
            public static DSharpDiagnosticMessage UnterminatedString(DSharpTextSpan span) => Error(UnterminatedStringId, span, "Unterminated string literal");
            public static DSharpDiagnosticMessage NewLineInString(DSharpTextSpan span) => Error(NewLineInStringId, span, "New line in regular string literal, use verbatim string (@\"...\") instead");
            public static DSharpDiagnosticMessage UnterminatedChar(DSharpTextSpan span) => Error(UnterminatedCharId, span, "Unterminated char literal");
            public static DSharpDiagnosticMessage EmptyCharLiteral(DSharpTextSpan span) => Error(EmptyCharLiteralId, span, "Empty char literal");
            public static DSharpDiagnosticMessage MultipleCharsInLiteral(DSharpTextSpan span) => Error(MultipleCharsInLiteralId, span, "Char literal should contain exactly one character");
            public static DSharpDiagnosticMessage InvalidEscapeSequence(DSharpTextSpan span, char escape) => Error(InvalidEscapeSequenceId, span, $"Unrecognized escape sequence '\\{escape}'");
            public static DSharpDiagnosticMessage InvalidUnicodeEscape(DSharpTextSpan span) => Error(InvalidUnicodeEscapeId, span, "Invalid unicode escape sequence");
            public static DSharpDiagnosticMessage UnterminatedComment(DSharpTextSpan span) => Error(UnterminatedCommentId, span, "Unterminated multi line comment");
            public static DSharpDiagnosticMessage InvalidNumber(DSharpTextSpan span, string reason) => Error(InvalidNumberId, span, $"Invalid number literal: {reason}");
            public static DSharpDiagnosticMessage NumberOverflow(DSharpTextSpan span) => Error(NumberOverflowId, span, "Number literal is too large");
            public static DSharpDiagnosticMessage InvalidNumberSuffix(DSharpTextSpan span, string suffix) => Error(InvalidNumberSuffixId, span, $"Invalid number suffix '{suffix}' for this number kind");
        }
    }
}
