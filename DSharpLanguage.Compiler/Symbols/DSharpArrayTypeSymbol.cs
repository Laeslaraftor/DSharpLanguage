using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Array type T[]
    /// </summary>
    public sealed class DSharpArrayTypeSymbol(DSharpCompilation compilation, DSharpTypeSymbol elementType, int rank)
        : DSharpTypeSymbol(compilation, elementType.Name + "[]")
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Array;
        public DSharpTypeSymbol ElementType { get; } = elementType;
        public int Rank { get; } = rank;
        public override DSharpSymbol? ContainingSymbol => null;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];
        public override bool IsImplicitlyDeclared => true;
        public override bool IsValueType => false;
        public override string ToDisplayString() => ElementType.ToDisplayString() + "[" + new string(',', Rank - 1) + "]";
    }
}
