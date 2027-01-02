using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Attribute attached to symbol. Argument values are bound later, on demand
    /// </summary>
    public sealed class DSharpAttributeData(DSharpNamedTypeSymbol attributeClass, DSharpSyntaxReference syntax) : IDSharpDefaultableSymbol
    {
        public DSharpNamedTypeSymbol AttributeClass { get; } = attributeClass;
        public DSharpSyntaxReference Syntax { get; } = syntax;
        public DSharpAttributeNode? AttributeSyntax => Syntax.Node as DSharpAttributeNode;
        public DSharpArgumentListNode? Arguments => AttributeSyntax?.Arguments;
        public bool IsDefault => !Syntax.Node.IsMissing && 
                                 AttributeClass.IsDefault && 
                                 AttributeSyntax?.IsMissing != false && 
                                 Arguments?.IsMissing != false;
    }
}
