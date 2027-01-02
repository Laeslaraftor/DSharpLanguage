using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Single member declaration found in specific tree
    /// </summary>
    public sealed record DSharpMemberDeclarationEntry(DSharpSyntaxTree Tree, DSharpMemberDeclarationNode Declaration);

}
