using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Merged declaration picture of ALL scripts. Built once before compilation
    /// </summary>
    public sealed class DSharpDeclarationTable
    {
        /// <summary>
        /// Type declarations grouped by key. Partial parts share one key
        /// </summary>
        public IReadOnlyDictionary<DSharpDeclarationKey, ImmutableArray<DSharpTypeDeclarationEntry>> Types => _types;

        /// <summary>
        /// Global functions and variables of all trees. They become members of script class
        /// </summary>
        public ImmutableArray<DSharpMemberDeclarationEntry> GlobalMembers { get; }

        public ImmutableArray<DSharpDiagnosticMessage> Diagnostics { get; }

        private readonly Dictionary<DSharpDeclarationKey, ImmutableArray<DSharpTypeDeclarationEntry>> _types;
        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];

        internal DSharpDeclarationTable(IEnumerable<DSharpSyntaxTree> trees)
        {
            Dictionary<DSharpDeclarationKey, List<DSharpTypeDeclarationEntry>> builder = [];
            List<DSharpMemberDeclarationEntry> globals = [];
            foreach (var tree in trees)
            {
                if (tree.Root is DSharpCompilationUnitNode unit)
                {
                    foreach (var member in unit.Members.Nodes)
                    {
                        Collect(tree, member, "", "", builder, globals);
                    }
                }
            }
            _types = [];
            foreach (var pair in builder)
            {
                var entries = pair.Value.ToImmutableArray();
                ValidateGroup(pair.Key, entries);
                _types.Add(pair.Key, entries);
            }
            GlobalMembers = [.. globals];
            Diagnostics = [.. _diagnostics];
        }

        #region Collecting
        private void Collect(DSharpSyntaxTree tree,
            DSharpMemberDeclarationNode member,
            string @namespace,
            string typePath,
            Dictionary<DSharpDeclarationKey, List<DSharpTypeDeclarationEntry>> builder,
            List<DSharpMemberDeclarationEntry> globals)
        {
            switch (member)
            {
                case DSharpNamespaceDeclarationNode ns:
                    {
                        var name = GetQualifiedName(ns.Name);
                        var full = @namespace.Length == 0 ? name : @namespace + "." + name;
                        foreach (var child in ns.Members.Nodes)
                        {
                            Collect(tree, child, full, "", builder, globals);
                        }
                        break;
                    }
                case DSharpTypeDeclarationNode type:
                    {
                        var key = new DSharpDeclarationKey(@namespace, typePath, type.NameText, type.Arity);
                        Add(builder, key, new(tree, type));
                        // nested path includes arity, otherwise Outer<T>.Inner and Outer.Inner collide
                        var nestedPath = (typePath.Length == 0 ? "" : typePath + ".") + key.Name + (type.Arity > 0 ? "`" + type.Arity : "");
                        foreach (var child in type.Members.Nodes)
                        {
                            if (child is DSharpTypeDeclarationNode)
                            {
                                Collect(tree, child, @namespace, nestedPath, builder, globals);
                            }
                        }
                        break;
                    }
                default:
                    if (typePath.Length == 0)
                    {
                        globals.Add(new(tree, member));
                    }
                    break;
            }
        }

        private static void Add(Dictionary<DSharpDeclarationKey, List<DSharpTypeDeclarationEntry>> builder,
            DSharpDeclarationKey key,
            DSharpTypeDeclarationEntry entry)
        {
            if (!builder.TryGetValue(key, out var list))
            {
                list = [];
                builder.Add(key, list);
            }
            list.Add(entry);
        }

        private static string GetQualifiedName(DSharpTypeNode node) => node switch
        {
            DSharpNameTypeNode name => name.NameText,
            DSharpQualifiedTypeNode qualified => GetQualifiedName(qualified.Left) + "." + qualified.Right.NameText,
            _ => ""
        };
        #endregion

        #region Validation
        private void ValidateGroup(DSharpDeclarationKey key, ImmutableArray<DSharpTypeDeclarationEntry> entries)
        {
            if (entries.Length == 1)
            {
                return;
            }
            var first = entries[0].Declaration;
            foreach (var entry in entries)
            {
                var declaration = entry.Declaration;
                if (!declaration.IsPartial)
                {
                    _diagnostics.Add(DSharpDiagnostics.Symbol.PartialModifierRequired(key.MetadataName, declaration.Name.Span));
                }
                if (declaration.Kind != first.Kind)
                {
                    _diagnostics.Add(DSharpDiagnostics.Symbol.PartialKindMismatch(key.MetadataName, declaration.Name.Span));
                }
                if (declaration.IsStatic != first.IsStatic || declaration.IsAbstract != first.IsAbstract || declaration.IsSealed != first.IsSealed)
                {
                    _diagnostics.Add(DSharpDiagnostics.Symbol.PartialModifiersMismatch(key.MetadataName, declaration.Name.Span));
                }
            }
        }
        #endregion
    }
}
