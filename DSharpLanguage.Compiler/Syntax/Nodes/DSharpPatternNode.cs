namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of patterns
    /// </summary>
    public abstract class DSharpPatternNode(DSharpSyntaxKind kind) : DSharpSyntaxNode(kind);
}
