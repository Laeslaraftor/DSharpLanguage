namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of all statements
    /// </summary>
    public abstract class DSharpStatementNode(DSharpSyntaxKind kind) : DSharpSyntaxNode(kind);

}
