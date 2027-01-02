using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Type scope: type parameters, members, nested types, base types
    /// </summary>
    internal sealed class DSharpTypeBinder(DSharpNamedTypeSymbol type, DSharpBinder next) : DSharpBinder(type.Compilation, next)
    {
        public DSharpNamedTypeSymbol Type { get; } = type;
        public override DSharpSymbol? ContainingSymbol => Type;

        public override ImmutableArray<DSharpSymbol> LookupLocal(string name, int arity)
        {
            List<DSharpSymbol> result = [];
            foreach (var parameter in Type.TypeParameters)
            {
                if (parameter.Name == name)
                {
                    result.Add(parameter);
                }
            }
            HashSet<DSharpNamedTypeSymbol> visited = [];
            var current = Type;
            while (current != null && visited.Add(current))
            {
                foreach (var member in current.GetMembers(name))
                {
                    if (member is DSharpNamedTypeSymbol nested && nested.Arity != arity)
                    {
                        continue;
                    }
                    result.Add(member);
                }
                current = current.BaseType as DSharpNamedTypeSymbol;
            }
            return [.. result];
        }

        public override DSharpTypeSymbol BindType(DSharpTypeNode node) => new DSharpTypeResolver(Type).Resolve(node);
    }
}
