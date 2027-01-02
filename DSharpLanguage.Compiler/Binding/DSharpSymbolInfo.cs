using DSharpLanguage.Compiler.Symbols;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    public readonly struct DSharpSymbolInfo(DSharpSymbol? symbol, ImmutableArray<DSharpSymbol> candidates)
    {
        public DSharpSymbol? Symbol { get; } = symbol;
        public ImmutableArray<DSharpSymbol> CandidateSymbols { get; } = candidates;
    }
}
