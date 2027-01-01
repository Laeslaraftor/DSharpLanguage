namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpMethodReferenceFormattedData(DSharpParameterizedMemberReferenceFormattedData ParameterizedData,
                                                              int GenericParametersCount);
}
