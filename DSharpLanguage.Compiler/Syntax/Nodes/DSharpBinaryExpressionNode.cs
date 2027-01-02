using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Binary expression
    /// </summary>
    public sealed class DSharpBinaryExpressionNode(DSharpExpressionNode left, DSharpTokenNode operatorToken, DSharpExpressionNode right)
        : DSharpExpressionNode(DSharpSyntaxKind.BinaryExpression)
    {
        public DSharpExpressionNode Left { get; } = left;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;
        public DSharpExpressionNode Right { get; } = right;
        public DSharpBinaryOperator Operator => OperatorToken.TokenKind.ToBinaryOperator().GetValueOrDefault();

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Left, OperatorToken, Right]);
    }
}
