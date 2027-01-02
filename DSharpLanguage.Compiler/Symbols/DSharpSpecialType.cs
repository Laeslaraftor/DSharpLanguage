namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Well known types. Used instead of string comparisons in binder
    /// </summary>
    public enum DSharpSpecialType
    {
        None,
        System_Object,
        System_String, 
        System_Boolean, 
        System_Char,
        System_SByte, 
        System_Byte,
        System_Int16,
        System_UInt16,
        System_Int32, 
        System_UInt32, 
        System_Int64, 
        System_UInt64,
        System_IntPtr, 
        System_UIntPtr, 
        System_Single, 
        System_Double, 
        System_Decimal,
        System_Void, 
        System_Nullable_T,
        System_Array, 
        System_Delegate,
        System_Enum, 
        System_ValueType, 
        System_IDisposable
    }
}
