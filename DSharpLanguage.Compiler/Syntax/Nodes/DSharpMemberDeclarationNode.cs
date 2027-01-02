using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// Base class of declarations that can carry attributes and modifiers
    /// </summary>
    public abstract class DSharpMemberDeclarationNode(DSharpSyntaxKind kind,
                                                      DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
                                                      DSharpSyntaxListNode<DSharpTokenNode> modifiers) 
        : DSharpSyntaxNode(kind)
    {
        public DSharpSyntaxListNode<DSharpAttributeListNode> AttributeLists { get; } = attributes;
        public DSharpSyntaxListNode<DSharpTokenNode> Modifiers { get; } = modifiers;

        public bool HasModifier(DSharpTokenKind kind)
        {
            foreach (var modifier in Modifiers.Nodes)
            {
                if (modifier.TokenKind == kind)
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsPartial => HasModifier(DSharpTokenKind.Partial);
        public bool IsStatic => HasModifier(DSharpTokenKind.Static);
        public bool IsAbstract => HasModifier(DSharpTokenKind.Abstract);
        public bool IsSealed => HasModifier(DSharpTokenKind.Sealed);
        public bool IsPublic => HasModifier(DSharpTokenKind.Public);
    }
}
