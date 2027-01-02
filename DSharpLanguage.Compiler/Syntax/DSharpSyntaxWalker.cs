using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Visitor that walks through all children
    /// </summary>
    public class DSharpSyntaxWalker : DSharpSyntaxVisitor
    {
        public override void DefaultVisit(DSharpSyntaxNode node)
        {
            foreach (var child in node.ChildNodes)
            {
                Visit(child);
            }
        }
    }
}
