namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Declared accessibility of symbol
    /// </summary>
    public enum DSharpAccessibility : byte
    {
        NotApplicable, 
        Private,
        ProtectedAndInternal,
        Protected, 
        Internal,
        ProtectedOrInternal,
        Public
    }
}
