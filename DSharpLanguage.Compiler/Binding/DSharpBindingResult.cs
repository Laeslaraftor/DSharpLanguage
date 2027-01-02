using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Result of expression binding. Will be replaced by bound nodes on next step
    /// </summary>
    public readonly struct DSharpBindingResult(DSharpSymbol? symbol,
                                      DSharpTypeSymbol? type,
                                      ImmutableArray<DSharpSymbol> candidates = default,
                                      DSharpLiteralValue? constantValue = null)
    {
        public DSharpSymbol? Symbol { get; } = symbol;
        public DSharpTypeSymbol? Type { get; } = type;
        public ImmutableArray<DSharpSymbol> Candidates { get; } = candidates.IsDefault ? [] : candidates;
        public DSharpLiteralValue? ConstantValue { get; } = constantValue;

        public static readonly DSharpBindingResult None = new(null, null);
    }
}
