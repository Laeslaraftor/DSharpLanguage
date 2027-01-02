using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Adapter that presents accessor or expression bodied member as method declaration
    /// </summary>
    internal sealed class DSharpAccessorAsMethod : DSharpBaseMethodDeclarationNode
    {
        public DSharpAccessorAsMethod(DSharpAccessorDeclarationNode accessor, DSharpParameterListNode? parameters)
            : base(DSharpSyntaxKind.AccessorDeclaration, accessor.AttributeLists, accessor.Modifiers,
                  parameters ?? EmptyParameters(accessor), EmptyConstraints(accessor), accessor.ArrowToken, accessor.Body, accessor.Semicolon)
        {
        }

        public DSharpAccessorAsMethod(DSharpMemberDeclarationNode member)
            : base(member.Kind, member.AttributeLists, member.Modifiers,
                  EmptyParameters(member), EmptyConstraints(member), null, null, DSharpTokenNode.Missing(DSharpTokenKind.Semicolon, member.Span.End))
        {
        }

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([Parameters, Body]);

        private static DSharpParameterListNode EmptyParameters(DSharpSyntaxNode node)
            => new(DSharpTokenNode.Missing(DSharpTokenKind.LeftParen, node.Span.Start),
                new([], []),
                DSharpTokenNode.Missing(DSharpTokenKind.RightParen, node.Span.Start));

        private static DSharpSyntaxListNode<DSharpWhereClauseNode> EmptyConstraints(DSharpSyntaxNode node) => new([]);
    }
}
