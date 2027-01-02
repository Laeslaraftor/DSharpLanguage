namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of type syntax
    /// </summary>
    public abstract class DSharpTypeNode(DSharpSyntaxKind kind) : DSharpSyntaxNode(kind);
}
