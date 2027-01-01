using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpTypeContainedMemberReferenceFormattedData(DSharpMetadataTokenType MemberType,
                                                                           IDSharpAssemblyDescription Assembly,
                                                                           string Name,
                                                                           IDSharpTypeReference? DeclaringTypeReference);
}
