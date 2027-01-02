using DSharpLanguage.Compiler.Symbols;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Result of name lookup
    /// </summary>
    public readonly struct DSharpLookupResult(ImmutableArray<DSharpSymbol> symbols)
    {
        public ImmutableArray<DSharpSymbol> Symbols { get; } = symbols;
        public bool IsEmpty => Symbols.Length == 0;
        public bool IsAmbiguous => Symbols.Length > 1;
        public DSharpSymbol? Symbol => Symbols.Length == 1 ? Symbols[0] : null;
        public static readonly DSharpLookupResult Empty = new([]);
    }
}
