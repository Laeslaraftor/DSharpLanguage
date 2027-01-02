using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Pointer type T*
    /// </summary>
    public sealed class DSharpPointerTypeSymbol(DSharpCompilation compilation, DSharpTypeSymbol pointeeType)
        : DSharpTypeSymbol(compilation, pointeeType.Name + "*")
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Pointer;
        public DSharpTypeSymbol PointeeType { get; } = pointeeType;
        public override DSharpSymbol? ContainingSymbol => null;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];
        public override bool IsImplicitlyDeclared => true;
        public override bool IsValueType => true;
        public override string ToDisplayString() => PointeeType.ToDisplayString() + "*";
    }
}
