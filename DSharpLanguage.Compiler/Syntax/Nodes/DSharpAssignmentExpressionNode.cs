using DSharpLanguage.Compiler.Ast;
using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Assignment expression (=, +=, ??= and other)
    /// </summary>
    public sealed class DSharpAssignmentExpressionNode(DSharpExpressionNode left, DSharpTokenNode operatorToken, DSharpExpressionNode right)
        : DSharpExpressionNode(DSharpSyntaxKind.AssignmentExpression)
    {
        public DSharpExpressionNode Left { get; } = left;
        public DSharpTokenNode OperatorToken { get; } = operatorToken;
        public DSharpExpressionNode Right { get; } = right;
        public DSharpAssignmentOperator Operator => OperatorToken.TokenKind.ToAssignmentOperator().GetValueOrDefault();

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Left, OperatorToken, Right]);
    }
}
