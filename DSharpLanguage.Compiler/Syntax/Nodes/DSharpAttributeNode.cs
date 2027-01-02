using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Single attribute with optional arguments (positional and named)
    /// </summary>
    public sealed class DSharpAttributeNode(DSharpTypeNode type, DSharpArgumentListNode? arguments)
        : DSharpSyntaxNode(DSharpSyntaxKind.Attribute)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpArgumentListNode? Arguments { get; } = arguments;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Type, Arguments]);
    }
}
