using DSharpLanguage.Compiler.Symbols;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Conversion classifier. Pure component, no side effects
    /// </summary>
    internal static class DSharpConversions
    {
        #region Controls
        public static DSharpConversion Classify(DSharpTypeSymbol from, DSharpTypeSymbol to)
        {
            if (from.IsErrorType || to.IsErrorType)
            {
                return DSharpConversion.Identity; // do not produce cascading errors
            }
            if (Equals(from, to))
            {
                return DSharpConversion.Identity;
            }
            if (IsImplicitNumeric(from, to))
            {
                return new(DSharpConversionKind.ImplicitNumeric);
            }
            if (IsNumeric(from) && IsNumeric(to))
            {
                return new(DSharpConversionKind.ExplicitNumeric);
            }
            if (to.SpecialType == DSharpSpecialType.System_Object && from.IsValueType)
            {
                return new(DSharpConversionKind.Boxing);
            }
            if (from.SpecialType == DSharpSpecialType.System_Object && to.IsValueType)
            {
                return new(DSharpConversionKind.Unboxing);
            }
            if (IsDerivedFrom(from, to))
            {
                return new(DSharpConversionKind.ImplicitReference);
            }
            if (IsDerivedFrom(to, from))
            {
                return new(DSharpConversionKind.ExplicitReference);
            }
            if (to is DSharpNamedTypeSymbol { SpecialType: DSharpSpecialType.System_Nullable_T, IsConstructed: true } nullable &&
                Classify(from, nullable.TypeArguments[0]).IsImplicit)
            {
                return new(DSharpConversionKind.ImplicitNullable);
            }
            var userDefined = FindUserDefinedConversion(from, to);
            if (userDefined != null)
            {
                return new(userDefined.Value.Kind, userDefined.Value.Method);
            }
            return DSharpConversion.None;
        }

        /// <summary>
        /// Which of two target types is better conversion target from source type
        /// </summary>
        public static int BetterConversion(DSharpTypeSymbol from, DSharpTypeSymbol first, DSharpTypeSymbol second)
        {
            if (Equals(first, second))
            {
                return 0;
            }
            if (Equals(from, first))
            {
                return 1;
            }
            if (Equals(from, second))
            {
                return -1;
            }
            if (IsNumeric(first) && IsNumeric(second))
            {
                if (IsImplicitNumeric(first, second))
                {
                    return 1;
                }
                if (IsImplicitNumeric(second, first))
                {
                    return -1;
                }
                return 0;
            }
            if (IsDerivedFrom(first, second))
            {
                return 1;
            }
            if (IsDerivedFrom(second, first))
            {
                return -1;
            }
            return 0;
        }
        #endregion

        #region Extra
        private static bool IsDerivedFrom(DSharpTypeSymbol type, DSharpTypeSymbol baseType)
        {
            HashSet<DSharpTypeSymbol> visited = [];
            var current = type;
            while (current != null && visited.Add(current))
            {
                if (current is DSharpNamedTypeSymbol named)
                {
                    if (named.AllInterfaces.Contains(baseType))
                    {
                        return true;
                    }
                    current = named.BaseType;
                    continue;
                }
                return false;
            }
            return false;
        }

        private static bool IsNumeric(DSharpTypeSymbol type) => type.SpecialType is
            >= DSharpSpecialType.System_Char and <= DSharpSpecialType.System_Decimal;

        private static bool IsImplicitNumeric(DSharpTypeSymbol from, DSharpTypeSymbol to) => from.SpecialType switch
        {
            DSharpSpecialType.System_SByte => to.SpecialType is DSharpSpecialType.System_Int16 or DSharpSpecialType.System_Int32
                or DSharpSpecialType.System_Int64 or DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_Byte => to.SpecialType is DSharpSpecialType.System_Int16 or DSharpSpecialType.System_UInt16
                or DSharpSpecialType.System_Int32 or DSharpSpecialType.System_UInt32 or DSharpSpecialType.System_Int64 or DSharpSpecialType.System_UInt64
                or DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_Int16 => to.SpecialType is DSharpSpecialType.System_Int32 or DSharpSpecialType.System_Int64
                or DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_UInt16 or DSharpSpecialType.System_Char => to.SpecialType is DSharpSpecialType.System_Int32
                or DSharpSpecialType.System_UInt32 or DSharpSpecialType.System_Int64 or DSharpSpecialType.System_UInt64
                or DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_Int32 => to.SpecialType is DSharpSpecialType.System_Int64 or DSharpSpecialType.System_Single
                or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_UInt32 => to.SpecialType is DSharpSpecialType.System_Int64 or DSharpSpecialType.System_UInt64
                or DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_Int64 or DSharpSpecialType.System_UInt64 or DSharpSpecialType.System_IntPtr or DSharpSpecialType.System_UIntPtr
                => to.SpecialType is DSharpSpecialType.System_Single or DSharpSpecialType.System_Double or DSharpSpecialType.System_Decimal,
            DSharpSpecialType.System_Single => to.SpecialType == DSharpSpecialType.System_Double,
            _ => false
        };

        private static (DSharpConversionKind Kind, DSharpMethodSymbol Method)? FindUserDefinedConversion(DSharpTypeSymbol from, DSharpTypeSymbol to)
        {
            foreach (var type in new[] { from, to }.OfType<DSharpNamedTypeSymbol>())
            {
                foreach (var method in type.GetMembers().OfType<DSharpMethodSymbol>())
                {
                    if (method.MethodKind != DSharpMethodKind.Conversion || method.Parameters.Length != 1)
                    {
                        continue;
                    }
                    if (!Equals(method.Parameters[0].Type, from) || !Equals(method.ReturnType, to))
                    {
                        continue;
                    }
                    var kind = method.Name == "op_Implicit" ? DSharpConversionKind.UserDefinedImplicit : DSharpConversionKind.UserDefinedExplicit;
                    return (kind, method);
                }
            }
            return null;
        }
        #endregion
    }
}
