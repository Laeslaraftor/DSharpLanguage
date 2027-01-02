using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Binder chain: compilation → type → method → block.
    /// Lookup shadows outer scopes, type lookup also walks base types with cycle protection
    /// </summary>
    internal abstract partial class DSharpBinder(DSharpCompilation compilation, DSharpBinder? next)
    {
        public DSharpCompilation Compilation { get; } = compilation;
        public DSharpBinder? Next { get; } = next;
        public abstract DSharpSymbol? ContainingSymbol { get; }

        #region Lookup
        /// <summary>
        /// Lookup symbols in this scope only
        /// </summary>
        public virtual ImmutableArray<DSharpSymbol> LookupLocal(string name, int arity) => [];

        /// <summary>
        /// Lookup through the whole chain with shadowing
        /// </summary>
        public DSharpLookupResult Lookup(string name, int arity = 0)
        {
            var current = this;
            while (current != null)
            {
                var symbols = current.LookupLocal(name, arity);
                if (symbols.Length > 0)
                {
                    return new(symbols);
                }
                current = current.Next;
            }
            return DSharpLookupResult.Empty;
        }

        /// <summary>
        /// Bind type syntax in this scope
        /// </summary>
        public virtual DSharpTypeSymbol BindType(DSharpTypeNode node)
        {
            if (Next != null)
            {
                return Next.BindType(node);
            }
            return new DSharpErrorTypeSymbol(Compilation, node.ToString() ?? "?");
        }

        /// <summary>
        /// Get containing method of this scope
        /// </summary>
        public DSharpMethodSymbol? ContainingMethod
        {
            get
            {
                var current = this;
                while (current != null)
                {
                    if (current.ContainingSymbol is DSharpMethodSymbol method)
                    {
                        return method;
                    }
                    current = current.Next;
                }
                return null;
            }
        }
        #endregion
    }
}
