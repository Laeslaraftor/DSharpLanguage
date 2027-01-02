using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// [Attr1, Attr2] attribute list
    /// </summary>
    public sealed class DSharpAttributeListNode(DSharpTokenNode open,
                                                DSharpSeparatedListNode<DSharpAttributeNode> attributes,
                                                DSharpTokenNode close) 
        : DSharpSyntaxNode(DSharpSyntaxKind.AttributeList)
    {
        public DSharpTokenNode OpenBracket { get; } = open;
        public DSharpSeparatedListNode<DSharpAttributeNode> Attributes { get; } = attributes;
        public DSharpTokenNode CloseBracket { get; } = close;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([OpenBracket, Attributes, CloseBracket]);
    }
}
