using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Compiler.Scopes;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler
{
    public record struct DSharpCompiledDelegateInfo(DelegateExpressionNode Expression, DSharpCompilerMethodScope.CaptureInfo Closure, DSharpCustomDelegateType DelegateInfo, DSharpMethodBuilder DelegateMethod);
}
