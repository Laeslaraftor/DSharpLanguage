using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Runtime
{
    /// <summary>
    /// D# property accessor
    /// </summary>
    public enum DSharpPropertyAccessor
    {
        /// <summary>
        /// Get accessor
        /// </summary>
        Getter = DSharpTokenType.Get,
        /// <summary>
        /// Set accessor
        /// </summary>
        Setter = DSharpTokenType.Set,
    }
}
