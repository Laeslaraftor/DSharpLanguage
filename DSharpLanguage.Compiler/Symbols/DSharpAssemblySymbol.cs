using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Source assembly symbol
    /// </summary>
    public sealed class DSharpAssemblySymbol(DSharpCompilation compilation) : DSharpSymbol(compilation, compilation.AssemblyName)
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Assembly;
        public override DSharpSymbol? ContainingSymbol => null;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];
        public DSharpNamespaceSymbol GlobalNamespace => Compilation.GetOrCreateNamespace("");
    }
}
