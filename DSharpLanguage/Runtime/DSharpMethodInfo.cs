using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Compiler.Formatter;

namespace DSharpLanguage.Runtime
{
    /// <summary>
    /// D# method information
    /// </summary>
    public abstract class DSharpMethodInfo(IDSharpAssembly assembly, DSharpCallableMemberFormattedInfo callableInfo)
        : DSharpCallableMember(assembly, callableInfo), IDSharpMethodInfo
    {
        public override bool CanBeCalledDirectly => true;
        public abstract DSharpMethodType MethodType { get; }
        public abstract IDSharpMethodInfo? OverrideMethod { get; }
        public abstract bool IsVirtual { get; }
        public abstract bool IsAbstract { get; }
        public abstract bool IsSealed { get; }
        public abstract bool IsExtern { get; }
        public abstract IDSharpMethodBytecode? Bytecode { get; }
        public abstract IReadOnlyList<IDSharpMethodInfo> ImplementedMethods { get; }


        #region Controls

        public override IEnumerable<IDSharpMethodInfo> GetMethods()
        {
            yield return this;
        }

        public abstract Dictionary<IDSharpMemberInfo, IDSharpMemberInfo> GetReplacedTypesByGenericParameters(DSharpAssemblyBuilder assemblyBuilder, IDSharpType[] genericParameters);

        #endregion
    }
}
