using DSharpLanguage.Compiler.Symbols;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    public readonly struct DSharpSymbolInfo(DSharpSymbol? symbol, ImmutableArray<DSharpSymbol> candidates)
    {
        public DSharpSymbol? Symbol { get; } = symbol;
        public ImmutableArray<DSharpSymbol> CandidateSymbols { get; } = candidates;
    }
}
