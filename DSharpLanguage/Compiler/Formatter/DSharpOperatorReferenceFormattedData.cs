using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpOperatorReferenceFormattedData(DSharpParameterizedMemberReferenceFormattedData ParameterizedData,
                                                                DSharpOperatorType Type,
                                                                DSharpBinaryOperator? BinaryOperator,
                                                                DSharpUnaryOperator? UnaryOperator);
}
