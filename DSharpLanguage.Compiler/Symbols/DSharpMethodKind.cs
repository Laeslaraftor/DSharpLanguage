namespace DSharpLanguage.Compiler.Symbols
{
    public enum DSharpMethodKind : byte
    {
        Ordinary,
        Constructor, 
        StaticConstructor,
        Destructor,
        LocalFunction,
        PropertyGet, 
        PropertySet, 
        EventAdd, 
        EventRemove, 
        UserDefinedOperator,
        Conversion,
        DelegateInvoke
    }
}
