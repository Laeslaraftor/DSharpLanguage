using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        public static class Emitting
        {
            public const string MemberNotFoundId = "DS3001";

            public static DSharpDiagnosticMessage MemberNotFound(string name, IDSharpType? type, DSharpTextSpan span)
            {
                if (type == null)
                {
                    return Error(MemberNotFoundId, span, $"Unknown member \"{name}\".");
                }

                return Error(MemberNotFoundId, span, $"Unknown member \"{name}\" at \"{type}\".");
            }
        }
    }
}
