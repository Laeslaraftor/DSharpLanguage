using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Reference to declaration in specific tree. Partial types have many references
    /// </summary>
    public sealed record DSharpSyntaxReference(DSharpSyntaxTree Tree, DSharpSyntaxNode Node)
    {
        public DSharpTextSpan Span => Node.Span;
        public DSharpTextLocation GetLocation(int tabSize = 1) => Tree.GetLocation(Span.Start, tabSize);
        public string GetText() => Node.GetText(Tree.Source);
    }
}
