using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler
{
    public delegate void BinaryExpressionCompileHandler(DSharpBinaryExpressionSide left, DSharpBinaryExpressionSide right, DSharpBinaryOperator @operator, ref DSharpMethodCompileSettings settings);
}
