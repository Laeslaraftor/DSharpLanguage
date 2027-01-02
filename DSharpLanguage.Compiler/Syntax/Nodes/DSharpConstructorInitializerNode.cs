using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax.Nodes
{
    /// <summary>
    /// : this(args) / : base(args)
    /// </summary>
    public sealed class DSharpConstructorInitializerNode(DSharpTokenNode colon,
                                                         DSharpTokenNode thisOrBase,
                                                         DSharpArgumentListNode arguments) 
        : DSharpSyntaxNode(DSharpSyntaxKind.ConstructorInitializer)
    {
        public DSharpTokenNode ColonToken { get; } = colon;
        public DSharpTokenNode ThisOrBaseKeyword { get; } = thisOrBase;
        public DSharpArgumentListNode Arguments { get; } = arguments;

        protected override IEnumerable<DSharpSyntaxNode> EnumerateChildren() => Children([ColonToken, ThisOrBaseKeyword, Arguments]);
    }
}
