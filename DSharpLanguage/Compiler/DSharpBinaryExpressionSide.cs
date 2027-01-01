using DSharpLanguage.Compiler.Ast.Nodes;

namespace DSharpLanguage.Compiler
{
    public readonly struct DSharpBinaryExpressionSide(ExpressionNode value, ExpressionNode? parent)
    {
        public ExpressionNode? Parent { get; } = parent;
        public ExpressionNode Value { get; } = value;
    }
}
