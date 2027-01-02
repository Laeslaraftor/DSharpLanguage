using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Leaf node that wraps syntax token
    /// </summary>
    public sealed class DSharpTokenNode(DSharpSyntaxToken token) : DSharpSyntaxNode(DSharpSyntaxKind.Token)
    {
        /// <summary>
        /// Wrapped token
        /// </summary>
        public DSharpSyntaxToken Token { get; } = token;
        /// <summary>
        /// Kind of wrapped token
        /// </summary>
        public DSharpTokenKind TokenKind => Token.Kind;
        /// <summary>
        /// Token text value (identifier name) or empty string
        /// </summary>
        public string ValueText => Token.ValueText;
        public override bool IsMissing => Token.IsMissing;

        #region Controls

        public override string ToString() => $"{Token.Kind} {Span}";

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => [];

        #endregion

        #region Operators

        public static implicit operator DSharpTokenNode(DSharpSyntaxToken token) => new(token);

        #endregion

        #region Static

        /// <summary>
        /// Create missing token node for error recovery
        /// </summary>
        public static DSharpTokenNode Missing(DSharpTokenKind kind, int position)
        {
            return new(DSharpSyntaxToken.Missing(kind, position));
        }

        #endregion
    }
}
