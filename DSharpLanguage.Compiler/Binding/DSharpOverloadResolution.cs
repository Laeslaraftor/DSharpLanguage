using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Symbols;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Overload resolution with generic construction: explicit type arguments or inference.
    /// Standalone pure component, can be tested in isolation
    /// </summary>
    internal static class DSharpOverloadResolution
    {
        #region Controls
        public static DSharpOverloadResolutionResult Resolve(ImmutableArray<DSharpMethodSymbol> candidates,
            ImmutableArray<DSharpTypeSymbol> argumentTypes,
            DSharpTextSpan span,
            DSharpCompilation compilation,
            ImmutableArray<DSharpTypeSymbol> typeArguments = default)
        {
            List<DSharpMethodSymbol> applicable = [];
            foreach (var original in candidates)
            {
                var candidate = original;
                if (candidate.Arity > 0)
                {
                    if (!typeArguments.IsDefaultOrEmpty && typeArguments.Length == candidate.Arity)
                    {
                        candidate = candidate.Construct(typeArguments);
                    }
                    else if (DSharpTypeInference.Infer(candidate, argumentTypes, out var inferred))
                    {
                        candidate = candidate.Construct(inferred);
                    }
                    else
                    {
                        continue;
                    }
                }
                else if (!typeArguments.IsDefaultOrEmpty)
                {
                    continue; // explicit type arguments on non-generic method
                }
                if (IsApplicable(candidate, argumentTypes))
                {
                    applicable.Add(candidate);
                }
            }
            if (applicable.Count == 0)
            {
                compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.NoOverload(candidates.Length > 0 ? candidates[0].Name : "<method>", argumentTypes.Length, span));
                return new(null, candidates, false);
            }
            if (applicable.Count == 1)
            {
                return new(applicable[0], candidates, false);
            }
            var best = PickBest(applicable, argumentTypes);
            if (best.Count > 1)
            {
                compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.AmbiguousOverload(applicable[0].Name, span));
                return new(null, candidates, true);
            }
            return new(best[0], candidates, false);
        }
        #endregion

        #region Extra
        private static bool IsApplicable(DSharpMethodSymbol method, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            var parameters = method.Parameters;
            int required = parameters.Count(p => !p.HasExplicitDefaultValue && p.RefKind != DSharpRefKind.Params);
            if (arguments.Length < required)
            {
                return false;
            }
            if (!method.IsParamsMethod && arguments.Length > parameters.Length)
            {
                return false;
            }
            for (int i = 0; i < arguments.Length; i++)
            {
                var parameterType = i < parameters.Length ? parameters[i].Type : GetParamsElementType(parameters[^1].Type);
                if (parameterType == null || !DSharpConversions.Classify(arguments[i], parameterType).IsImplicit)
                {
                    return false;
                }
            }
            return true;
        }

        private static List<DSharpMethodSymbol> PickBest(List<DSharpMethodSymbol> candidates, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            List<DSharpMethodSymbol> best = [.. candidates];
            for (int i = 0; i < candidates.Count; i++)
            {
                if (!best.Contains(candidates[i]))
                {
                    continue;
                }
                for (int j = 0; j < candidates.Count; j++)
                {
                    if (i == j || !best.Contains(candidates[j]))
                    {
                        continue;
                    }
                    if (Compare(candidates[i], candidates[j], arguments) < 0)
                    {
                        best.Remove(candidates[i]);
                        break;
                    }
                }
            }
            return best;
        }

        private static int Compare(DSharpMethodSymbol first, DSharpMethodSymbol second, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            int wins = 0, losses = 0;
            for (int i = 0; i < arguments.Length; i++)
            {
                var firstType = GetParameterType(first, i);
                var secondType = GetParameterType(second, i);
                if (firstType == null || secondType == null)
                {
                    continue;
                }
                int better = DSharpConversions.BetterConversion(arguments[i], firstType, secondType);
                if (better > 0)
                {
                    wins++;
                }
                else if (better < 0)
                {
                    losses++;
                }
            }
            return wins > 0 && losses == 0 ? 1 : losses > 0 && wins == 0 ? -1 : 0;
        }

        private static DSharpTypeSymbol? GetParameterType(DSharpMethodSymbol method, int index)
        {
            var parameters = method.Parameters;
            return index < parameters.Length ? parameters[index].Type
                : method.IsParamsMethod ? GetParamsElementType(parameters[^1].Type) : null;
        }

        private static DSharpTypeSymbol? GetParamsElementType(DSharpTypeSymbol type)
            => type is DSharpArrayTypeSymbol array ? array.ElementType : null;
        #endregion
    }
}
