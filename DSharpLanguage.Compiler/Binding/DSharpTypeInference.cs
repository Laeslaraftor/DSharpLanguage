using DSharpLanguage.Compiler.Symbols;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Type argument inference for generic method calls.
    /// Current algorithm is exact-match: T is inferred when argument type matches parameter type exactly
    /// (through arrays, pointers and constructed generics). Common-type widening is not implemented yet
    /// </summary>
    internal static class DSharpTypeInference
    {
        #region Controls
        /// <summary>
        /// Try to infer all method type arguments from calling argument types
        /// </summary>
        public static bool Infer(DSharpMethodSymbol method, ImmutableArray<DSharpTypeSymbol> argumentTypes, out ImmutableArray<DSharpTypeSymbol> inferred)
        {
            Dictionary<DSharpTypeParameterSymbol, DSharpTypeSymbol> map = [];
            var parameters = method.Parameters;
            int fixedCount = method.IsParamsMethod ? parameters.Length - 1 : parameters.Length;
            int count = Math.Min(argumentTypes.Length, fixedCount);
            for (int i = 0; i < count; i++)
            {
                if (!InferFrom(parameters[i].Type, argumentTypes[i], method, map))
                {
                    inferred = [];
                    return false;
                }
            }
            if (method.IsParamsMethod && argumentTypes.Length > fixedCount)
            {
                var elementType = (parameters[^1].Type as DSharpArrayTypeSymbol)?.ElementType;
                if (elementType != null)
                {
                    for (int i = fixedCount; i < argumentTypes.Length; i++)
                    {
                        if (!InferFrom(elementType, argumentTypes[i], method, map))
                        {
                            inferred = [];
                            return false;
                        }
                    }
                }
            }
            var builder = ImmutableArray.CreateBuilder<DSharpTypeSymbol>(method.Arity);
            foreach (var parameter in method.TypeParameters)
            {
                if (!map.TryGetValue(parameter, out var argument))
                {
                    inferred = [];
                    return false;
                }
                builder.Add(argument);
            }
            inferred = builder.ToImmutable();
            return true;
        }
        #endregion

        #region Extra
        private static bool InferFrom(DSharpTypeSymbol parameterType, DSharpTypeSymbol argumentType,
            DSharpMethodSymbol method, Dictionary<DSharpTypeParameterSymbol, DSharpTypeSymbol> map)
        {
            if (argumentType.IsErrorType)
            {
                return true; // do not fail inference on already broken arguments
            }
            if (parameterType is DSharpTypeParameterSymbol typeParameter)
            {
                if (typeParameter.Owner != method)
                {
                    return true; // outer type parameter is already known
                }
                if (map.TryGetValue(typeParameter, out var existing))
                {
                    return Equals(existing, argumentType);
                }
                map.Add(typeParameter, argumentType);
                return true;
            }
            switch (parameterType)
            {
                case DSharpArrayTypeSymbol parameterArray when argumentType is DSharpArrayTypeSymbol argumentArray && parameterArray.Rank == argumentArray.Rank:
                    return InferFrom(parameterArray.ElementType, argumentArray.ElementType, method, map);
                case DSharpPointerTypeSymbol parameterPointer when argumentType is DSharpPointerTypeSymbol argumentPointer:
                    return InferFrom(parameterPointer.PointeeType, argumentPointer.PointeeType, method, map);
                case DSharpNamedTypeSymbol parameterNamed when argumentType is DSharpNamedTypeSymbol argumentNamed &&
                    parameterNamed.OriginalDefinition == argumentNamed.OriginalDefinition &&
                    parameterNamed.TypeArguments.Length == argumentNamed.TypeArguments.Length:
                    {
                        // unbound definition uses its type parameters as "arguments"
                        var parameterArguments = parameterNamed.IsConstructed
                            ? parameterNamed.TypeArguments
                            : [.. parameterNamed.TypeParameters];
                        for (int i = 0; i < parameterArguments.Length; i++)
                        {
                            if (!InferFrom(parameterArguments[i], argumentNamed.TypeArguments[i], method, map))
                            {
                                return false;
                            }
                        }
                        return true;
                    }
                default:
                    return true;
            }
        }
        #endregion
    }
}
