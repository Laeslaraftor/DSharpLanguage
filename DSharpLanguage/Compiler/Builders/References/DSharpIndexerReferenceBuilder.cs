using DSharpLanguage.Compiler.Formatter;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Builders.References
{
    internal class DSharpIndexerReferenceBuilder(IDSharpReferencesProvider referencesProvider, IDSharpIndexerInfo indexerInfo)
        : DSharpParameterizedMemberReferenceBuilder<IDSharpIndexerInfo>(referencesProvider, indexerInfo)
    {
        public override DSharpMetadataTokenType MemberType => DSharpMetadataTokenType.Indexer;

        protected override void WriteImpl(IDSharpAssembly assembly, Stream stream) => DSharpReferenceFormatter.WriteParameterized(assembly, this, stream);
    }
}
