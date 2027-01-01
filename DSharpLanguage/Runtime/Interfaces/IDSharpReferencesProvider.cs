namespace DSharpLanguage.Runtime
{
    internal interface IDSharpReferencesProvider
    {
        public IDSharpAssembly Owner { get; }

        public IDSharpMemberReference GetReference(IDSharpMemberInfo memberInfo);
    }
}
