using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Enum member: Name or Name = value
    /// </summary>
    public sealed class DSharpEnumMemberDeclarationNode(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
        DSharpTokenNode name,
        DSharpTokenNode? equals,
        DSharpExpressionNode? value) : DSharpMemberDeclarationNode(DSharpSyntaxKind.EnumMemberDeclaration, attributes,
            new DSharpSyntaxListNode<DSharpTokenNode>([]))
    {
        public DSharpTokenNode Name { get; } = name;
        public DSharpTokenNode? EqualsToken { get; } = equals;
        public DSharpExpressionNode? Value { get; } = value;
        public string NameText => Name.ValueText;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([AttributeLists, Name, EqualsToken, Value]);
    }
}
