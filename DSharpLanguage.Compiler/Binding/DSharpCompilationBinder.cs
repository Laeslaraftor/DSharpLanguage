using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Root binder: namespaces, usings and references
    /// </summary>
    internal sealed class DSharpCompilationBinder(DSharpCompilation compilation, DSharpSyntaxTree tree) : DSharpBinder(compilation, null)
    {
        public override DSharpSymbol? ContainingSymbol => Compilation.Assembly;
        public DSharpSyntaxTree Tree { get; } = tree;

        public override ImmutableArray<DSharpSymbol> LookupLocal(string name, int arity)
        {
            List<DSharpSymbol> result = [];
            var ns = Compilation.GlobalNamespace;
            AddTypes(ns, name, arity, result);
            if (Compilation.ScriptClass is { } script && arity == 0)
            {
                result.AddRange(script.GetMembers(name));
            }
            foreach (var usingNamespace in GetUsings())
            {
                AddTypes(Compilation.GetOrCreateNamespace(usingNamespace), name, arity, result);
                foreach (var reference in Compilation.References)
                {
                    var fullName = usingNamespace + "." + name + (arity > 0 ? "`" + arity : "");
                    if (reference.TryGetType(fullName, out var type))
                    {
                        result.Add(Compilation.GetOrCreateMetadataType(type));
                    }
                }
            }
            return [.. result];
        }

        public override DSharpTypeSymbol BindType(DSharpTypeNode node) => new DSharpTypeResolver(Compilation, Tree).Resolve(node);

        private IEnumerable<string> GetUsings()
        {
            if (Tree.Root is DSharpCompilationUnitNode unit)
            {
                foreach (var usingDirective in unit.Usings.Nodes)
                {
                    yield return GetQualifiedName(usingDirective.Name);
                }
            }
        }

        private static void AddTypes(DSharpNamespaceSymbol ns, string name, int arity, List<DSharpSymbol> result)
        {
            var type = ns.GetType(name, arity);
            if (type != null)
            {
                result.Add(type);
            }
        }

        private static string GetQualifiedName(DSharpTypeNode node) => node switch
        {
            DSharpNameTypeNode name => name.NameText,
            DSharpQualifiedTypeNode qualified => GetQualifiedName(qualified.Left) + "." + qualified.Right.NameText,
            _ => ""
        };
    }

}
