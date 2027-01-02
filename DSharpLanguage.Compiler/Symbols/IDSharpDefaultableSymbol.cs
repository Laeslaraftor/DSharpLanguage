namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Interface of symbol that can be invalid or valid
    /// </summary>
    public interface IDSharpDefaultableSymbol
    {
        /// <summary>
        /// Is valid symbol
        /// </summary>
        public bool IsDefault { get; }
    }
}
