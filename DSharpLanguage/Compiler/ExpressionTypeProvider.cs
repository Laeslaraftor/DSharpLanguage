using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler
{
    internal class ExpressionTypeProvider(DSharpAssemblyBuilder assembly, ExpressionNode expression) : IDSharpTypeProvider
    {
        public IDSharpType GetType(DSharpCompilerContext context, params object?[] parameters)
        {
            IDSharpType? directRequiredType = null;

            if (parameters != null && parameters.Length == 1 && parameters[0] is IDSharpType typeParameter)
            {
                directRequiredType = typeParameter;
            }

            return expression.GetRealExpressionType(assembly, context, directRequiredType);
        }
    }
}
