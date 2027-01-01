using DSharpLanguage.Compiler.Formatter;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Builders.References
{
    internal class DSharpFieldReferenceBuilder(IDSharpReferencesProvider referencesProvider, IDSharpFieldInfo fieldInfo) 
        : DSharpMemberReferenceBuilder<IDSharpFieldInfo>(referencesProvider, fieldInfo)
    {
        public override DSharpMetadataTokenType MemberType => DSharpMetadataTokenType.Field;

        protected override void WriteImpl(IDSharpAssembly assembly, Stream stream) => DSharpReferenceFormatter.Write(assembly, this, stream);
    }
}
