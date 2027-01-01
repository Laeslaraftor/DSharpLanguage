using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler
{
    internal class ResolverTypeProvider(DSharpAssemblyBuilder assembly, TypeInfoNode typeInfo) : IDSharpTypeProvider
    {
        public IDSharpType GetType(DSharpCompilerContext context, params object?[] parameters)
        {
            return (IDSharpType)assembly.GetType(context.ResolveType(typeInfo));
        }
    }
}
