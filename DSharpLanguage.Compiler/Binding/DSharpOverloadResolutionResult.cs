using DSharpLanguage.Compiler.Symbols;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Result of overload resolution
    /// </summary>
    public readonly struct DSharpOverloadResolutionResult(DSharpMethodSymbol? method, ImmutableArray<DSharpMethodSymbol> candidates, bool isAmbiguous)
    {
        public DSharpMethodSymbol? Method { get; } = method;
        public ImmutableArray<DSharpMethodSymbol> Candidates { get; } = candidates;
        public bool IsAmbiguous { get; } = isAmbiguous;
        public bool IsSuccess => Method != null;
    }
}
