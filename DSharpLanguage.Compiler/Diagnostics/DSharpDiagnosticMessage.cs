using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Diagnostics
{
    /// <summary>
    /// Diagnostic message. Errors are data, not exceptions
    /// </summary>
    public readonly struct DSharpDiagnosticMessage(string id,
                                                   DSharpDiagnosticSeverity severity,
                                                   DSharpTextSpan span,
                                                   string message)
    {
        /// <summary>
        /// Diagnostic identifier (e.g. DS0001)
        /// </summary>
        public string Id { get; } = id;
        /// <summary>
        /// Diagnostic severity
        /// </summary>
        public DSharpDiagnosticSeverity Severity { get; } = severity;
        /// <summary>
        /// Span of text that caused this diagnostic
        /// </summary>
        public DSharpTextSpan Span { get; } = span;
        /// <summary>
        /// Diagnostic message
        /// </summary>
        public string Message { get; } = message;

        /// <summary>
        /// Format diagnostic with source location
        /// </summary>
        public string ToString(DSharpSourceText source, int tabSize = 1)
        {
            var location = source.GetLocation(Span.Start, tabSize);
            var file = source.FilePath != null ? $"\"{source.FilePath}\" " : string.Empty;
            return $"{file}{location} [{Id}] {Severity}: {Message}";
        }

        public override string ToString() => $"[{Id}] {Severity} {Span}: {Message}";
    }
}
