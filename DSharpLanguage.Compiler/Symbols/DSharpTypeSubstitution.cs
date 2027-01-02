using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Type parameter to type argument map. Applied to member signatures of constructed types
    /// </summary>
    internal sealed class DSharpTypeSubstitution
    {
        public static readonly DSharpTypeSubstitution Empty = new([]);

        private readonly Dictionary<DSharpTypeParameterSymbol, DSharpTypeSymbol> _map;

        public DSharpTypeSubstitution(IEnumerable<KeyValuePair<DSharpTypeParameterSymbol, DSharpTypeSymbol>> pairs)
        {
            _map = new(pairs);
        }

        public bool IsEmpty => _map.Count == 0;

        #region Controls
        /// <summary>
        /// Apply substitution to type. Returns same instance when nothing changed
        /// </summary>
        public DSharpTypeSymbol Substitute(DSharpTypeSymbol type)
        {
            switch (type)
            {
                case DSharpTypeParameterSymbol parameter:
                    return _map.TryGetValue(parameter, out var argument) ? argument : parameter;
                case DSharpArrayTypeSymbol array:
                    {
                        var element = Substitute(array.ElementType);
                        return element == array.ElementType ? array : array.Compilation.GetArrayType(element, array.Rank);
                    }
                case DSharpPointerTypeSymbol pointer:
                    {
                        var pointee = Substitute(pointer.PointeeType);
                        return pointee == pointer.PointeeType ? pointer : pointer.Compilation.GetPointerType(pointee);
                    }
                case DSharpNamedTypeSymbol named:
                    {
                        var arguments = named.TypeArguments;
                        if (arguments.Length == 0)
                        {
                            return named;
                        }
                        DSharpTypeSymbol[]? newArguments = null;
                        for (int i = 0; i < arguments.Length; i++)
                        {
                            var substituted = Substitute(arguments[i]);
                            if (substituted == arguments[i])
                            {
                                continue;
                            }
                            newArguments ??= [.. arguments];
                            newArguments[i] = substituted;
                        }
                        return newArguments == null ? named : named.OriginalDefinition.Construct([.. newArguments]);
                    }
                default:
                    return type;
            }
        }

        /// <summary>
        /// Create substitution that also contains all pairs of other substitution
        /// </summary>
        public DSharpTypeSubstitution With(DSharpTypeSubstitution other)
        {
            if (other.IsEmpty)
            {
                return this;
            }
            if (IsEmpty)
            {
                return other;
            }
            Dictionary<DSharpTypeParameterSymbol, DSharpTypeSymbol> pairs = new(_map);
            foreach (var pair in other._map)
            {
                pairs[pair.Key] = pair.Value;
            }
            return new(pairs);
        }

        /// <summary>
        /// Create substitution from type parameters and arguments
        /// </summary>
        public static DSharpTypeSubstitution Create(ImmutableArray<DSharpTypeParameterSymbol> parameters, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            if (parameters.Length == 0 || parameters.Length != arguments.Length)
            {
                return Empty;
            }
            Dictionary<DSharpTypeParameterSymbol, DSharpTypeSymbol> pairs = new(parameters.Length);
            for (int i = 0; i < parameters.Length; i++)
            {
                pairs.Add(parameters[i], arguments[i]);
            }
            return new(pairs);
        }
        #endregion
    }
}
