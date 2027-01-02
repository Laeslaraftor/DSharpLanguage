using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Symbols
{
    public sealed record DSharpTypeDeclarationEntry(DSharpSyntaxTree Tree, DSharpTypeDeclarationNode Declaration);
}
