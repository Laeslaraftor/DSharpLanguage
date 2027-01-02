namespace DSharpLanguage.Compiler.Diagnostics
{
    /// <summary>
    /// Severity of diagnostic
    /// </summary>
    public enum DSharpDiagnosticSeverity
    {
        /// <summary>
        /// Informational message
        /// </summary>
        Info,
        /// <summary>
        /// Warning. Compilation can be continued
        /// </summary>
        Warning,
        /// <summary>
        /// Error. Result code is invalid, but parsing can be continued
        /// </summary>
        Error
    }
}
