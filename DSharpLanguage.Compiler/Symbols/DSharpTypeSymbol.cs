namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Base of type symbols
    /// </summary>
    public abstract class DSharpTypeSymbol(DSharpCompilation compilation, string name) : DSharpSymbol(compilation, name)
    {
        public abstract bool IsValueType { get; }
        public virtual bool IsReferenceType => !IsValueType;
        public virtual DSharpSpecialType SpecialType => DSharpSpecialType.None;

        /// <summary>
        /// Is this type an error placeholder produced by failed binding
        /// </summary>
        public bool IsErrorType => Kind == DSharpSymbolKind.Error;

        #region Static
        /// <summary>
        /// Map metadata name to special type
        /// </summary>
        public static DSharpSpecialType GetSpecialType(string metadataName) => metadataName switch
        {
            "System.Object" => DSharpSpecialType.System_Object,
            "System.String" => DSharpSpecialType.System_String,
            "System.Boolean" => DSharpSpecialType.System_Boolean,
            "System.Char" => DSharpSpecialType.System_Char,
            "System.SByte" => DSharpSpecialType.System_SByte,
            "System.Byte" => DSharpSpecialType.System_Byte,
            "System.Int16" => DSharpSpecialType.System_Int16,
            "System.UInt16" => DSharpSpecialType.System_UInt16,
            "System.Int32" => DSharpSpecialType.System_Int32,
            "System.UInt32" => DSharpSpecialType.System_UInt32,
            "System.Int64" => DSharpSpecialType.System_Int64,
            "System.UInt64" => DSharpSpecialType.System_UInt64,
            "System.IntPtr" => DSharpSpecialType.System_IntPtr,
            "System.UIntPtr" => DSharpSpecialType.System_UIntPtr,
            "System.Single" => DSharpSpecialType.System_Single,
            "System.Double" => DSharpSpecialType.System_Double,
            "System.Decimal" => DSharpSpecialType.System_Decimal,
            "System.Void" => DSharpSpecialType.System_Void,
            "System.Nullable`1" => DSharpSpecialType.System_Nullable_T,
            "System.Array" => DSharpSpecialType.System_Array,
            "System.Delegate" => DSharpSpecialType.System_Delegate,
            "System.Enum" => DSharpSpecialType.System_Enum,
            "System.ValueType" => DSharpSpecialType.System_ValueType,
            "System.IDisposable" => DSharpSpecialType.System_IDisposable,
            _ => DSharpSpecialType.None
        };
        #endregion
    }
}
