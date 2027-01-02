using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Namespace merged across all trees. Members are lazy.
    /// </summary>
    public sealed class DSharpNamespaceSymbol(DSharpCompilation compilation, string fullName)
        : DSharpSymbol(compilation, fullName.Length == 0 ? "<global>" : fullName)
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Namespace;
        public string FullName { get; } = fullName;
        public bool IsGlobalNamespace => FullName.Length == 0;
        public override DSharpSymbol? ContainingSymbol => IsGlobalNamespace ? Compilation.Assembly : Compilation.GetOrCreateNamespace(ParentName);
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];

        private string ParentName
        {
            get
            {
                int index = FullName.LastIndexOf('.');
                return index < 0 ? "" : FullName[..index];
            }
        }

        /// <summary>
        /// Types declared directly in this namespace (all partial parts merged)
        /// </summary>
        public ImmutableArray<DSharpNamedTypeSymbol> GetTypeMembers()
        {
            var builder = ImmutableArray.CreateBuilder<DSharpNamedTypeSymbol>();
            foreach (var pair in Compilation.Declarations.Types)
            {
                if (pair.Key.Namespace == FullName && pair.Key.ContainingTypePath.Length == 0)
                {
                    builder.Add(Compilation.GetOrCreateTypeSymbol(pair.Key));
                }
            }
            return builder.ToImmutable();
        }

        public DSharpNamedTypeSymbol? GetType(string name, int arity = 0)
        {
            var key = new DSharpDeclarationKey(FullName, "", name, arity);
            return Compilation.Declarations.Types.ContainsKey(key) ? Compilation.GetOrCreateTypeSymbol(key) : null;
        }
    }
}
