namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Nullable type suffix (T?)
    /// </summary>
    public sealed class DSharpNullableTypeNode(DSharpTypeNode elementType, DSharpTokenNode question)
        : DSharpTypeNode(DSharpSyntaxKind.NullableType)
    {
        public DSharpTypeNode ElementType { get; } = elementType;
        public DSharpTokenNode QuestionToken { get; } = question;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([ElementType, QuestionToken]);
    }
}
