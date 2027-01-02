namespace DSharpLanguage.Compiler.Binding
{
    public enum DSharpConversionKind
    {
        Identity,
        ImplicitNumeric,
        ImplicitReference,
        Boxing, 
        ImplicitNullable,
        ExplicitNumeric, 
        ExplicitReference,
        Unboxing,
        UserDefinedImplicit, 
        UserDefinedExplicit, 
        None
    }
}
