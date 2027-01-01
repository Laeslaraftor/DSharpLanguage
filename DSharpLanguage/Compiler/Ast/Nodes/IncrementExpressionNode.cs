using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Ast.Nodes
{
    /// <summary>
    /// Node that represents increment of value by 1
    /// </summary>
    /// <param name="token">Token that represents increment operator</param>
    public partial class IncrementExpressionNode(DSharpToken token) : ExpressionNode(token)
    {
        /// <summary>
        /// Expression that incrementing
        /// </summary>
        public ExpressionNode? Expression { get; set; }
    }
}
