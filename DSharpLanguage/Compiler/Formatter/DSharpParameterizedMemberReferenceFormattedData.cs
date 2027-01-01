using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpParameterizedMemberReferenceFormattedData(DSharpTypeContainedMemberReferenceFormattedData Member,
                                                                           IReadOnlyList<IDSharpParameterReference> Parameters);
}
