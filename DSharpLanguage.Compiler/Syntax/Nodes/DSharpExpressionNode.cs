namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of all expressions
    /// </summary>
    public abstract class DSharpExpressionNode(DSharpSyntaxKind kind) : DSharpSyntaxNode(kind);

}
