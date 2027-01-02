using DSharpLanguage.Compiler.Symbols;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Conversion classification between types
    /// </summary>
    public readonly record struct DSharpConversion(DSharpConversionKind Kind, DSharpMethodSymbol? UserDefinedOperator = null)
    {
        public bool Exists => Kind != DSharpConversionKind.None;
        public bool IsImplicit => Kind is DSharpConversionKind.Identity or DSharpConversionKind.ImplicitNumeric
            or DSharpConversionKind.ImplicitReference or DSharpConversionKind.Boxing
            or DSharpConversionKind.ImplicitNullable or DSharpConversionKind.UserDefinedImplicit;
        public static readonly DSharpConversion None = new(DSharpConversionKind.None);
        public static readonly DSharpConversion Identity = new(DSharpConversionKind.Identity);
    }
}
