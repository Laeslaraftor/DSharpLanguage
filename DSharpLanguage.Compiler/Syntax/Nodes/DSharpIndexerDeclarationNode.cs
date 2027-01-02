using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// this[int index] { get; set; }
    /// </summary>
    public sealed class DSharpIndexerDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                     DSharpSyntaxListNode<DSharpTokenNode> modifiers,
                                                     DSharpTypeNode type,
                                                     DSharpTokenNode thisKeyword,
                                                     DSharpParameterListNode parameters,
                                                     DSharpAccessorListNode? accessors,
                                                     DSharpTokenNode? arrow,
                                                     DSharpExpressionNode? expressionBody,
                                                     DSharpTokenNode semicolon) 
        : DSharpMemberDeclarationNode(DSharpSyntaxKind.IndexerDeclaration, attributes, modifiers)
    {
        public DSharpTypeNode Type { get; } = type;
        public DSharpTokenNode ThisKeyword { get; } = thisKeyword;
        public DSharpParameterListNode Parameters { get; } = parameters;
        public DSharpAccessorListNode? AccessorList { get; } = accessors;
        public DSharpTokenNode? ArrowToken { get; } = arrow;
        public DSharpExpressionNode? ExpressionBody { get; } = expressionBody;
        public DSharpTokenNode Semicolon { get; } = semicolon;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() =>
            Children([AttributeLists, Modifiers, Type, ThisKeyword, Parameters, AccessorList, ArrowToken, ExpressionBody, Semicolon]);
    }
}
