using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Symbols
{
    public enum DSharpRefKind
    {
        None,
        Ref,
        Out,
        This,
        Params
    }

    public static class RefKindExtensions
    {
        extension(DSharpRefKind kind)
        {
            public DSharpMethodParameterMode ToParameterMode()
            {
                return kind switch
                {
                    DSharpRefKind.None => DSharpMethodParameterMode.Default,
                    DSharpRefKind.Ref => DSharpMethodParameterMode.Ref,
                    DSharpRefKind.Out => DSharpMethodParameterMode.Out,
                    DSharpRefKind.This => DSharpMethodParameterMode.This,
                    DSharpRefKind.Params => DSharpMethodParameterMode.Params,
                    _ => DSharpMethodParameterMode.Default
                };
            }
        }
    }
}
