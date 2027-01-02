using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Creates member symbols from declarations. Declaration headers only, bodies are never bound here
    /// </summary>
    internal static class DSharpSymbolFactory
    {
        #region Members
        public static ImmutableArray<DSharpSymbol> CreateMembers(DSharpNamedTypeSymbol type)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpSymbol>();
            foreach (var entry in type.MemberEntries)
            {
                CreateMember(type, entry.Tree, entry.Declaration, builder);
            }
            AddNestedTypes(type, builder);
            return builder.ToImmutable();
        }

        /// <summary>
        /// Add nested types from declaration table. Nested path includes arity,
        /// so Outer&lt;T&gt;.Inner and Outer.Inner do not collide
        /// </summary>
        private static void AddNestedTypes(DSharpNamedTypeSymbol type, ImmutableArray<DSharpSymbol>.Builder builder)
        {
            if (type.IsScriptClass)
            {
                return;
            }
            var nestedPath = (type.Key.ContainingTypePath.Length == 0 ? "" : type.Key.ContainingTypePath + ".") + type.MetadataName;
            foreach (var pair in type.Compilation.Declarations.Types)
            {
                if (pair.Key.Namespace == type.Key.Namespace && pair.Key.ContainingTypePath == nestedPath)
                {
                    builder.Add(type.Compilation.GetOrCreateTypeSymbol(pair.Key));
                }
            }
        }

        private static void CreateMember(DSharpNamedTypeSymbol type, DSharpSyntaxTree tree, DSharpMemberDeclarationNode node, ImmutableArray<DSharpSymbol>.Builder builder)
        {
            switch (node)
            {
                case DSharpMethodDeclarationNode method:
                    builder.Add(new DSharpMethodSymbol(type, tree, method, method.NameText, DSharpMethodKind.Ordinary,
                        method.ReturnType, [.. method.ConstraintClauses.Nodes]));
                    break;
                case DSharpConstructorDeclarationNode ctor:
                    {
                        var kind = ctor.IsStatic ? DSharpMethodKind.StaticConstructor : DSharpMethodKind.Constructor;
                        builder.Add(new DSharpMethodSymbol(type, tree, ctor, kind == DSharpMethodKind.StaticConstructor ? ".cctor" : ".ctor", kind, null, []));
                        break;
                    }
                case DSharpDestructorDeclarationNode dtor:
                    builder.Add(new DSharpMethodSymbol(type, tree, dtor, "Finalize", DSharpMethodKind.Destructor, null, []));
                    break;
                case DSharpOperatorDeclarationNode op:
                    builder.Add(new DSharpMethodSymbol(type, tree, op, "op_" + op.OperatorToken.TokenKind, DSharpMethodKind.UserDefinedOperator, op.ReturnType, []));
                    break;
                case DSharpConversionOperatorDeclarationNode conv:
                    {
                        var name = conv.ImplicitOrExplicitKeyword.TokenKind == DSharpTokenKind.Implicit ? "op_Implicit" : "op_Explicit";
                        builder.Add(new DSharpMethodSymbol(type, tree, conv, name, DSharpMethodKind.Conversion, conv.TargetType, []));
                        break;
                    }
                case DSharpFieldDeclarationNode field:
                    {
                        var accessibility = GetAccessibility(field.Modifiers, DSharpAccessibility.Private);
                        bool isReadOnly = field.HasModifier(DSharpTokenKind.ReadOnly);
                        foreach (var declarator in field.Declaration.Declarators.Nodes)
                        {
                            builder.Add(new DSharpFieldSymbol(type, tree, declarator, declarator.Name.ValueText,
                                field.Declaration.Type, accessibility, field.IsStatic, isReadOnly, false, false,
                                declarator.Initializer, field.AttributeLists));
                        }
                        break;
                    }
                case DSharpEnumMemberDeclarationNode enumMember:
                    builder.Add(new DSharpFieldSymbol(type, tree, enumMember, enumMember.NameText, null,
                        DSharpAccessibility.Public, true, true, true, false, enumMember.Value, enumMember.AttributeLists));
                    break;
                case DSharpPropertyDeclarationNode property:
                    builder.Add(CreateProperty(type, tree, property, property.Name.ValueText, property.Type, false, property.AccessorList));
                    break;
                case DSharpIndexerDeclarationNode indexer:
                    builder.Add(CreateProperty(type, tree, indexer, "Item", indexer.Type, true, indexer.AccessorList));
                    break;
                case DSharpEventDeclarationNode eventNode:
                    builder.Add(CreateEvent(type, tree, eventNode));
                    break;
            }
        }

        private static DSharpPropertySymbol CreateProperty(DSharpNamedTypeSymbol type, DSharpSyntaxTree tree,
            DSharpMemberDeclarationNode declaration, string name, DSharpTypeNode propertyType, bool isIndexer, DSharpAccessorListNode? accessors)
        {
            var property = new DSharpPropertySymbol(type, tree, declaration, name, propertyType, isIndexer);
            if (accessors != null)
            {
                foreach (var accessor in accessors.Accessors.Nodes)
                {
                    bool isGetter = accessor.Keyword.TokenKind == DSharpTokenKind.Get;
                    var kind = isGetter ? DSharpMethodKind.PropertyGet : DSharpMethodKind.PropertySet;
                    var method = CreateAccessor(type, tree, accessor, (isGetter ? "get_" : "set_") + name, kind,
                        isGetter ? propertyType : null, isIndexer ? (declaration as DSharpIndexerDeclarationNode)?.Parameters : null);
                    method.AssociatedSymbol = property;
                    if (isGetter)
                    {
                        property.GetMethod = method;
                    }
                    else
                    {
                        property.SetMethod = method;
                    }
                }
            }
            else
            {
                var getter = new DSharpMethodSymbol(type, tree, new DSharpAccessorAsMethod(declaration), "get_" + name,
                    DSharpMethodKind.PropertyGet, propertyType, []);
                getter.AssociatedSymbol = property;
                property.GetMethod = getter;
            }
            return property;
        }

        private static DSharpEventSymbol CreateEvent(DSharpNamedTypeSymbol type, DSharpSyntaxTree tree, DSharpEventDeclarationNode declaration)
        {
            var @event = new DSharpEventSymbol(type, tree, declaration);
            if (declaration.AccessorList != null)
            {
                foreach (var accessor in declaration.AccessorList.Accessors.Nodes)
                {
                    bool isAdd = accessor.Keyword.TokenKind == DSharpTokenKind.Add;
                    var method = CreateAccessor(type, tree, accessor, (isAdd ? "add_" : "remove_") + @event.Name,
                        isAdd ? DSharpMethodKind.EventAdd : DSharpMethodKind.EventRemove, null, null);
                    method.AssociatedSymbol = @event;
                    if (isAdd)
                    {
                        @event.AddMethod = method;
                    }
                    else
                    {
                        @event.RemoveMethod = method;
                    }
                }
            }
            return @event;
        }

        private static DSharpMethodSymbol CreateAccessor(DSharpNamedTypeSymbol type, DSharpSyntaxTree tree,
            DSharpAccessorDeclarationNode accessor, string name, DSharpMethodKind kind,
            DSharpTypeNode? returnType, DSharpParameterListNode? indexerParameters)
        {
            var wrapper = new DSharpAccessorAsMethod(accessor, indexerParameters);
            return new DSharpMethodSymbol(type, tree, wrapper, name, kind, returnType, []);
        }
        #endregion

        #region Attributes
        /// <summary>
        /// Create attribute data from attribute lists. Attribute type is resolved silently first,
        /// then retried with "Attribute" suffix (like old compiler did)
        /// </summary>
        public static ImmutableArray<DSharpAttributeData> CreateAttributes(DSharpCompilation compilation,
            DSharpSyntaxTree tree, DSharpSyntaxListNode<DSharpAttributeListNode> lists, DSharpTypeResolver resolver)
        {
            if (lists.Count == 0)
            {
                return [];
            }
            var builder = ImmutableArray.CreateBuilder<DSharpAttributeData>();
            foreach (var list in lists.Nodes)
            {
                foreach (var attribute in list.Attributes.Nodes)
                {
                    var type = resolver.ResolveSilently(attribute.Type);
                    if (type.IsErrorType &&
                        attribute.Type is DSharpNameTypeNode { TypeArguments: null } name &&
                        !name.NameText.EndsWith("Attribute"))
                    {
                        var token = new DSharpSyntaxToken(DSharpTokenKind.Identifier, name.Name.Span, [], [], name.NameText + "Attribute");
                        type = resolver.ResolveSilently(new DSharpNameTypeNode(new DSharpTokenNode(token), null));
                    }
                    if (type is DSharpNamedTypeSymbol named && !named.IsErrorType)
                    {
                        builder.Add(new DSharpAttributeData(named, new DSharpSyntaxReference(tree, attribute)));
                    }
                    else
                    {
                        compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.TypeNotFound(attribute.Type.GetText(tree.Source), attribute.Type.Span));
                    }
                }
            }
            return builder.ToImmutable();
        }
        #endregion

        #region Extra
        public static DSharpAccessibility GetAccessibility(DSharpSyntaxListNode<DSharpTokenNode> modifiers, DSharpAccessibility @default)
        {
            bool isPublic = false, isPrivate = false, isProtected = false, isInternal = false;
            foreach (var modifier in modifiers.Nodes)
            {
                switch (modifier.TokenKind)
                {
                    case DSharpTokenKind.Public: isPublic = true; break;
                    case DSharpTokenKind.Private: isPrivate = true; break;
                    case DSharpTokenKind.Protected: isProtected = true; break;
                    case DSharpTokenKind.Internal: isInternal = true; break;
                }
            }
            return (isPublic, isPrivate, isProtected, isInternal) switch
            {
                (true, _, _, _) => DSharpAccessibility.Public,
                (_, true, _, _) => DSharpAccessibility.Private,
                (_, _, true, true) => DSharpAccessibility.ProtectedAndInternal,
                (_, _, true, false) => DSharpAccessibility.Protected,
                (_, _, false, true) => DSharpAccessibility.Internal,
                _ => @default
            };
        }
        #endregion
    }
}
