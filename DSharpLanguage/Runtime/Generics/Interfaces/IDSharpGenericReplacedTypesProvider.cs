using System.Diagnostics.CodeAnalysis;

namespace DSharpLanguage.Runtime.Generics
{
    internal interface IDSharpGenericReplacedTypesProvider
    {
        public IDSharpAssembly CurrentAssembly { get; }

        public bool TryGetReplacedType(IDSharpType genericType, [NotNullWhen(true)] out IDSharpType? result);
    }
}
