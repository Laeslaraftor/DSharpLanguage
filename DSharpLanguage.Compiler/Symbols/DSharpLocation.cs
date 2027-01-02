using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Source location of symbol declaration
    /// </summary>
    public readonly record struct DSharpLocation(DSharpSyntaxTree Tree, DSharpTextSpan Span)
    {
        public DSharpTextLocation GetLocation(int tabSize = 1) => Tree.GetLocation(Span.Start, tabSize);
        public override string ToString() => $"{Tree.Source.FilePath ?? "<source>"} {GetLocation()}";
    }
}
