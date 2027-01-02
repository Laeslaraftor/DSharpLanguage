using DSharpLanguage.Runtime;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Thin wrapper of referenced (metadata) type as symbol
    /// </summary>
    public sealed class DSharpMetadataTypeSymbol : DSharpTypeSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.NamedType;
        public IDSharpType MetadataType { get; }
        public DSharpTypeKind TypeKind { get; }
        public override DSharpSymbol? ContainingSymbol => null;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences => [];
        public override bool IsValueType => MetadataType.IsValueType();
        public override bool IsReferenceType => !IsValueType;

        private DSharpMetadataTypeSymbol(DSharpCompilation compilation, IDSharpType type) : base(compilation, type.Name)
        {
            MetadataType = type;
            TypeKind = type.ObjectType switch
            {
                DSharpObjectType.Struct => DSharpTypeKind.Struct,
                DSharpObjectType.Interface => DSharpTypeKind.Interface,
                DSharpObjectType.Enum => DSharpTypeKind.Enum,
                DSharpObjectType.Delegate => DSharpTypeKind.Delegate,
                _ => DSharpTypeKind.Class
            };
        }

        public static DSharpMetadataTypeSymbol Create(DSharpCompilation compilation, IDSharpType type) => new(compilation, type);
    }
}
