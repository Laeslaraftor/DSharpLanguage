using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// get / set / add / remove accessor
    /// </summary>
    public sealed class DSharpAccessorDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                      DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                      DSharpTokenNode keyword,
                                                      DSharpTokenNode? arrow,
                                                      DSharpSyntaxNode? body,
                                                      DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(DSharpSyntaxKind.AccessorDeclaration, attributes, modifiers)
    {
        public DSharpTokenNode Keyword { get; } = keyword;
        public DSharpTokenNode? ArrowToken { get; } = arrow;
        public DSharpSyntaxNode? Body { get; } = body;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, Keyword, ArrowToken, Body, Semicolon]);
    }
}
