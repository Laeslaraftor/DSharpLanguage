using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler
{
    public delegate IDSharpMemberInfo? MemberAccessExpressionEndPointHandler(ExpressionNode? previous, ExpressionNode endPoint, ref DSharpMethodCompileSettings settings, DSharpCompilerContext context);
}
