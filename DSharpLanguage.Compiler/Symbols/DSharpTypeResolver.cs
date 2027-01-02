using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Resolves type syntax to symbols. Context type, context method and tree are all optional:
    /// compilation-level resolution (attributes, script members) works without containing type.
    /// Qualified names are resolved as full names first, so namespace prefixes do not produce errors
    /// </summary>
    internal sealed class DSharpTypeResolver
    {
        private readonly DSharpCompilation _compilation;
        private readonly DSharpNamedTypeSymbol? _contextType;
        private readonly DSharpMethodSymbol? _contextMethod;
        private readonly DSharpSyntaxTree? _tree;

        public DSharpTypeResolver(DSharpNamedTypeSymbol contextType, DSharpMethodSymbol? contextMethod = null)
        {
            _compilation = contextType.Compilation;
            _contextType = contextType;
            _contextMethod = contextMethod;
        }

        public DSharpTypeResolver(DSharpCompilation compilation, DSharpSyntaxTree? tree = null, DSharpMethodSymbol? contextMethod = null)
        {
            _compilation = compilation;
            _tree = tree;
            _contextMethod = contextMethod;
            _contextType = contextMethod?.ContainingTypeSymbol;
        }

        #region Controls
        /// <summary>
        /// Resolve type syntax. Unresolved types produce diagnostic and error type symbol
        /// </summary>
        public DSharpTypeSymbol Resolve(DSharpTypeNode node) => Resolve(node, true);

        /// <summary>
        /// Resolve type syntax without diagnostics. Used for speculative lookups (attribute suffix, qualified names)
        /// </summary>
        public DSharpTypeSymbol ResolveSilently(DSharpTypeNode node) => Resolve(node, false);

        private DSharpTypeSymbol Resolve(DSharpTypeNode node, bool report)
        {
            var result = ResolveCore(node, report);
            return _contextType?.Substitution.Substitute(result) ?? result;
        }

        private DSharpTypeSymbol ResolveCore(DSharpTypeNode node, bool report)
        {
            switch (node)
            {
                case DSharpArrayTypeNode array:
                    return _compilation.GetArrayType(Resolve(array.ElementType, report), array.Rank.Rank);
                case DSharpPointerTypeNode pointer:
                    return _compilation.GetPointerType(Resolve(pointer.ElementType, report));
                case DSharpNullableTypeNode nullable:
                    {
                        var element = Resolve(nullable.ElementType, report);
                        if (element.IsValueType &&
                            _compilation.GetTypeByMetadataName("System.Nullable`1") is DSharpNamedTypeSymbol nullableType)
                        {
                            return nullableType.Construct(element);
                        }
                        return element;
                    }
                case DSharpNameTypeNode name:
                    return ResolveName(name.NameText, BindArguments(name.TypeArguments, report), name.Span, report);
                case DSharpQualifiedTypeNode qualified:
                    {
                        var arguments = BindArguments(qualified.Right.TypeArguments, report);
                        // full name first: System.Collections.Generic.List<int> is not a nested type of "System"
                        var byFullName = LookupByFullName(GetQualifiedName(qualified), arguments);
                        if (byFullName != null)
                        {
                            return byFullName;
                        }
                        var left = ResolveCore(qualified.Left, false);
                        if (left is DSharpNamedTypeSymbol named)
                        {
                            var nested = named.GetTypeMembers(qualified.Right.NameText, arguments.Length).FirstOrDefault();
                            if (nested != null)
                            {
                                return arguments.Length > 0 ? nested.Construct(arguments) : nested;
                            }
                        }
                        if (report)
                        {
                            _compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.TypeNotFound(GetQualifiedName(qualified), qualified.Span));
                        }
                        return new DSharpErrorTypeSymbol(_compilation, GetQualifiedName(qualified));
                    }
                default:
                    return new DSharpErrorTypeSymbol(_compilation, "<invalid type>");
            }
        }

        private DSharpTypeSymbol ResolveName(string name, ImmutableArray<DSharpTypeSymbol> arguments, DSharpTextSpan span, bool report)
        {
            if (string.IsNullOrEmpty(name))
            {
                return new DSharpErrorTypeSymbol(_compilation, "<missing>");
            }

            int arity = arguments.Length;
            // 1. method type parameters
            if (_contextMethod != null && arity == 0)
            {
                foreach (var parameter in _contextMethod.TypeParameters)
                {
                    if (parameter.Name == name)
                    {
                        return parameter;
                    }
                }
            }
            // 2. type parameters of context and containing types
            var current = _contextType;
            while (current != null)
            {
                foreach (var parameter in current.TypeParameters)
                {
                    if (parameter.Name == name && arity == 0)
                    {
                        return parameter;
                    }
                }
                current = current.ContainingType;
            }
            // 3. predefined types
            if (arity == 0 && TryResolvePredefined(name) is { } predefined)
            {
                return predefined;
            }
            // 4. nested and containing types (with base types)
            if (LookupInTypeChain(name, arity) is { } nested)
            {
                return arity > 0 ? nested.Construct(arguments) : nested;
            }
            // 5. namespaces with usings and references
            if (LookupByFullName(name, arguments) is { } found)
            {
                return found;
            }
            if (report)
            {
                _compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.TypeNotFound(name, span));
            }
            return new DSharpErrorTypeSymbol(_compilation, name);
        }
        #endregion

        #region Lookup
        private DSharpNamedTypeSymbol? LookupInTypeChain(string name, int arity)
        {
            HashSet<DSharpNamedTypeSymbol> visited = [];
            var current = _contextType;
            while (current != null)
            {
                var type = current;
                while (type != null && visited.Add(type))
                {
                    var member = type.GetTypeMembers(name, arity).FirstOrDefault();
                    if (member != null)
                    {
                        return member;
                    }
                    type = type.BaseType as DSharpNamedTypeSymbol;
                }
                current = current.ContainingType;
            }
            return null;
        }

        private DSharpTypeSymbol? LookupByFullName(string name, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            int arity = arguments.Length;
            var fullName = arity > 0 && !name.Contains('`') ? name + "`" + arity : name;
            // namespace chain of context
            var ns = _contextType?.ContainingNamespace ?? _compilation.GlobalNamespace;
            while (ns != null)
            {
                if (ns.GetType(name, arity) is { } type)
                {
                    return arity > 0 ? type.Construct(arguments) : type;
                }
                ns = ns.IsGlobalNamespace ? null : ns.ContainingNamespace;
            }
            // usings
            foreach (var usingNamespace in GetUsings())
            {
                if (_compilation.GetOrCreateNamespace(usingNamespace).GetType(name, arity) is { } type)
                {
                    return arity > 0 ? type.Construct(arguments) : type;
                }
                var fullUsingName = usingNamespace.Length == 0 ? fullName : usingNamespace + "." + fullName;
                foreach (var reference in _compilation.References)
                {
                    if (reference.TryGetType(fullUsingName, out var referenced))
                    {
                        return _compilation.GetOrCreateMetadataType(referenced);
                    }
                }
            }
            // source by metadata name, then references
            if (_compilation.GetTypeByMetadataName(fullName) is { } byMetadata)
            {
                return byMetadata;
            }
            foreach (var reference in _compilation.References)
            {
                if (reference.TryGetType(fullName, out var referenced))
                {
                    return _compilation.GetOrCreateMetadataType(referenced);
                }
            }
            return null;
        }

        private IEnumerable<string> GetUsings()
        {
            if (_contextType != null)
            {
                foreach (var entry in _contextType.DeclarationEntries)
                {
                    foreach (var usingNamespace in GetTreeUsings(entry.Tree))
                    {
                        yield return usingNamespace;
                    }
                }
                yield break;
            }
            if (_tree != null)
            {
                foreach (var usingNamespace in GetTreeUsings(_tree))
                {
                    yield return usingNamespace;
                }
            }
        }

        private static IEnumerable<string> GetTreeUsings(DSharpSyntaxTree tree)
        {
            if (tree.Root is not DSharpCompilationUnitNode unit)
            {
                yield break;
            }
            foreach (var usingDirective in unit.Usings.Nodes)
            {
                yield return GetQualifiedName(usingDirective.Name);
            }
            foreach (var member in unit.Members.Nodes)
            {
                if (member is DSharpNamespaceDeclarationNode ns)
                {
                    foreach (var usingDirective in ns.Usings.Nodes)
                    {
                        yield return GetQualifiedName(usingDirective.Name);
                    }
                }
            }
        }

        private ImmutableArray<DSharpTypeSymbol> BindArguments(DSharpTypeArgumentListNode? node, bool report)
            => node == null ? [] : [.. node.Arguments.Nodes.Select(a => Resolve(a, report))];

        private DSharpTypeSymbol? TryResolvePredefined(string name)
        {
            var metadataName = name switch
            {
                "object" => "System.Object",
                "string" => "System.String",
                "bool" => "System.Boolean",
                "char" => "System.Char",
                "int" => "System.Int32",
                "uint" => "System.UInt32",
                "long" => "System.Int64",
                "ulong" => "System.UInt64",
                "short" => "System.Int16",
                "ushort" => "System.UInt16",
                "byte" => "System.Byte",
                "sbyte" => "System.SByte",
                "float" => "System.Single",
                "double" => "System.Double",
                "decimal" => "System.Decimal",
                "nint" => "System.IntPtr",
                "nuint" => "System.UIntPtr",
                "void" => "System.Void",
                _ => null
            };
            return metadataName == null ? null : _compilation.GetTypeByMetadataName(metadataName);
        }

        private static string GetQualifiedName(DSharpTypeNode node) => node switch
        {
            DSharpNameTypeNode name => name.NameText,
            DSharpQualifiedTypeNode qualified => GetQualifiedName(qualified.Left) + "." + qualified.Right.NameText,
            _ => ""
        };
        #endregion
    }
}
