using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpTypeReferenceFormattedData(DSharpTypeContainedMemberReferenceFormattedData MemberData, 
                                                            string? Namespace,
                                                            int GenericTypesCount,
                                                            int GenericIndex,
                                                            IDSharpTypeReference? GenericTemplate,
                                                            IReadOnlyList<IDSharpTypeReference>? GenericParameters);
}
