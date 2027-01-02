    using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// { get; set; } accessor list
    /// </summary>
    public sealed class DSharpAccessorListNode(DSharpTokenNode open,
                                               DSharpSyntaxListNode<DSharpAccessorDeclarationNode> accessors,
                                               DSharpTokenNode close) 
        : DSharpSyntaxNode(DSharpSyntaxKind.AccessorList)
    {
        public DSharpTokenNode OpenBrace { get; } = open;
        public DSharpSyntaxListNode<DSharpAccessorDeclarationNode> Accessors { get; } = accessors;
        public DSharpTokenNode CloseBrace { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBrace, Accessors, CloseBrace]);
    }
}
