using DSharpLanguage.Compiler.Symbols;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    public readonly struct DSharpTypeInfo(DSharpTypeSymbol? type, DSharpTypeSymbol? convertedType)
    {
        public DSharpTypeSymbol? Type { get; } = type;
        public DSharpTypeSymbol? ConvertedType { get; } = convertedType;
    }
}
