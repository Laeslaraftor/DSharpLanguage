using DSharpLanguage.Compiler.Formatter;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Builders.References
{
    internal class DSharpEventReferenceBuilder(IDSharpReferencesProvider referencesProvider, IDSharpEventInfo eventInfo)
        : DSharpMemberReferenceBuilder<IDSharpEventInfo>(referencesProvider, eventInfo)
    {
        public override DSharpMetadataTokenType MemberType => DSharpMetadataTokenType.Event;

        protected override void WriteImpl(IDSharpAssembly assembly, Stream stream) => DSharpReferenceFormatter.Write(assembly, this, stream);
    }
}
