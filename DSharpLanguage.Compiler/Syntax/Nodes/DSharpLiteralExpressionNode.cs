using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Literal value (number, string, char, true, false, null)
    /// </summary>
    public sealed class DSharpLiteralExpressionNode(DSharpTokenNode token)
        : DSharpExpressionNode(DSharpSyntaxKind.LiteralExpression)
    {
        public DSharpTokenNode Token { get; } = token;
        public DSharpLiteralValue Value => Token.Token.TryGetLiteral(out var literal) ? literal : DSharpLiteralValue.Null;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Token]);
    }
}
