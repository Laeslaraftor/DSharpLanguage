using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Formatter
{
    internal record struct DSharpAssemblyFormattedInfo(string Name, 
                                                       DSharpAssemblyVersion Version, 
                                                       DSharpAssemblyHeader[] Dependencies,
                                                       DSharpAssemblyHeader[] SecondaryDependencies);
}
