using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        private static DSharpDiagnosticMessage Info(string id, DSharpTextSpan span, string message) => new(id, DSharpDiagnosticSeverity.Info, span, message);
        private static DSharpDiagnosticMessage Warning(string id, DSharpTextSpan span, string message) => new(id, DSharpDiagnosticSeverity.Warning, span, message);
        private static DSharpDiagnosticMessage Error(string id, DSharpTextSpan span, string message) => new(id, DSharpDiagnosticSeverity.Error, span, message);
    }
}
