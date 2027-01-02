using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Method scope: method type parameters and parameters
    /// </summary>
    internal sealed class DSharpMethodBinder(DSharpMethodSymbol method, DSharpBinder next) : DSharpBinder(method.Compilation, next)
    {
        public DSharpMethodSymbol Method { get; } = method;
        public override DSharpSymbol? ContainingSymbol => Method;

        public override ImmutableArray<DSharpSymbol> LookupLocal(string name, int arity)
        {
            if (arity != 0)
            {
                return [];
            }
            List<DSharpSymbol> result = [];
            foreach (var parameter in Method.TypeParameters)
            {
                if (parameter.Name == name)
                {
                    result.Add(parameter);
                }
            }
            foreach (var parameter in Method.Parameters)
            {
                if (parameter.Name == name)
                {
                    result.Add(parameter);
                }
            }
            return [.. result];
        }

        public override DSharpTypeSymbol BindType(DSharpTypeNode node) => Method.CreateResolver().Resolve(node);
    }
}
