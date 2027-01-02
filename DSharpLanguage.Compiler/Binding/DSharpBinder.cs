using DSharpLanguage.Compiler.Diagnostics;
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
        /// <summary>
        /// Body binding state. Resolved through the chain, method binder owns it
        /// </summary>
        public DSharpBindingState? OwnState { get; set; }

        public DSharpBindingState State => OwnState ?? Next?.State ?? _fallbackState;

        private readonly DSharpBindingState _fallbackState = new();

        /// <summary>
        /// System.Void symbol used as type of void calls
        /// </summary>
        protected DSharpTypeSymbol VoidType => field ??= Compilation.GetTypeByMetadataName("System.Void")
            ?? new DSharpErrorTypeSymbol(Compilation, "void");

        protected DSharpTypeSymbol BooleanType => field ??= Compilation.GetTypeByMetadataName("System.Boolean")
            ?? new DSharpErrorTypeSymbol(Compilation, "bool");

        protected DSharpTypeSymbol StringType => field ??= Compilation.GetTypeByMetadataName("System.String")
            ?? new DSharpErrorTypeSymbol(Compilation, "string");

        protected DSharpTypeSymbol Int32Type => field ??= Compilation.GetTypeByMetadataName("System.Int32")
            ?? new DSharpErrorTypeSymbol(Compilation, "int");

        protected DSharpTypeSymbol ErrorType => field ??= new DSharpErrorTypeSymbol(Compilation, "<error>");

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

        private DSharpBinder GetBinder(DSharpSyntaxNode node)
        {
            if (node.Tree == null)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NodeWithoutTree(node.FullSpan));
                return this;
            }

            return Compilation.GetSemanticModel(node.Tree).GetBinder(node);
        }

        #endregion
    }
}
