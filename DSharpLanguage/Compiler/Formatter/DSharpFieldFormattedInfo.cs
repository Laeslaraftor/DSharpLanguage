using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    /// <summary>
    /// Raw field formatted information
    /// </summary>
    /// <param name="MemberInfo">Raw information about field as member</param>
    /// <param name="FieldTypeToken">Metadata token of value type that field stores</param>
    /// <param name="IsReadOnly">Is field available only for reading</param>
    /// <param name="RawValue">Preset constant value</param>
    public record struct DSharpFieldFormattedInfo(DSharpMemberFormattedInfo MemberInfo,
                                                  DSharpMetadataToken FieldTypeToken,
                                                  bool IsReadOnly,
                                                  DSharpPresetValue? RawValue);
}
