using DSharpLanguage.Runtime.Executor.TypesInfo;

namespace DSharpLanguage.Runtime.Executor.Bytecode.Instructions
{
    /// <summary>
    /// Base implementation of instruction executor that have field metadata token as single argument
    /// </summary>
    public abstract class DSharpFieldInstructionExecutor : DSharpMetadataTokenInstructionExecutor<DSharpRuntimeFieldInfo>
    {
        #region Controls

        protected override unsafe DSharpRuntimeFieldInfo* GetRuntimeInformation(DSharpRuntimeInformationProvider typesProvider, in DSharpInstructionArgumentsParseArgs args, DSharpMetadataToken metadataToken)
        {
            return typesProvider.GetField(args.Assembly, metadataToken);
        }

        #endregion
    }
}
