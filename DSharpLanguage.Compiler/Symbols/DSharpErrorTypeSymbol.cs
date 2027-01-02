using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Unresolved type. Keeps compilation going instead of throwing
    /// </summary>
    public sealed class DSharpErrorTypeSymbol(DSharpCompilation compilation, string name)
        : DSharpTypeSymbol(compilation, name)
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Error;
        public override DSharpSymbol? ContainingSymbol => null;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];
        public override bool IsImplicitlyDeclared => true;
        public override bool IsValueType => false;
    }
}
