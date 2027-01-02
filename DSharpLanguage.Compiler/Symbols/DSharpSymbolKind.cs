namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Kind of symbol
    /// </summary>
    public enum DSharpSymbolKind : byte
    {
        Assembly, 
        Namespace, 
        NamedType, 
        TypeParameter, 
        Array,
        Pointer,
        Method, 
        Parameter,
        Field,
        Property,
        Event, 
        Local, 
        Error
    }
}
