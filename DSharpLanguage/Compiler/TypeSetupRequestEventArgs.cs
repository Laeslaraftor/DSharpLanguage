using DSharpLanguage.Compiler.Builders;

namespace DSharpLanguage.Compiler
{
    internal class TypeSetupRequestEventArgs(DSharpTypeBuilder type) : EventArgs
    {
        public DSharpTypeBuilder Type { get; } = type;
        public bool SetupCompleted { get; set; }
    }
}
