using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Base of all symbols (ISymbol analogue). Symbols are immutable and owned by compilation
    /// </summary>
    public abstract class DSharpSymbol(DSharpCompilation compilation, string name) : IDSharpDefaultableSymbol
    {
        /// <summary>
        /// Compilation that owns this symbol
        /// </summary>
        public DSharpCompilation Compilation { get; } = compilation;

        public abstract DSharpSymbolKind Kind { get; }
        public virtual string Name { get; } = name;
        public virtual string MetadataName => Name;
        public abstract DSharpSymbol? ContainingSymbol { get; }
        public abstract ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        /// <summary>
        /// True when symbol represents an error (unresolved type, cycle, duplicate).
        /// Equivalent to checking Kind == DSharpSymbolKind.ErrorType
        /// </summary>
        public bool IsDefault => Kind == DSharpSymbolKind.Error;

        public virtual DSharpAccessibility DeclaredAccessibility => DSharpAccessibility.NotApplicable;
        public virtual bool IsStatic => false;
        public virtual bool IsVirtual => false;
        public virtual bool IsOverride => false;
        public virtual bool IsAbstract => false;
        public virtual bool IsSealed => false;
        public virtual bool IsExtern => false;

        /// <summary>
        /// Is symbol created by compiler and has no source declaration
        /// </summary>
        public virtual bool IsImplicitlyDeclared => false;

        /// <summary>
        /// Nearest containing type
        /// </summary>
        public DSharpNamedTypeSymbol? ContainingType
        {
            get
            {
                var current = ContainingSymbol;
                while (current != null)
                {
                    if (current is DSharpNamedTypeSymbol type)
                    {
                        return type;
                    }
                    current = current.ContainingSymbol;
                }
                return null;
            }
        }

        /// <summary>
        /// Nearest containing namespace
        /// </summary>
        public DSharpNamespaceSymbol? ContainingNamespace
        {
            get
            {
                var current = ContainingSymbol;
                while (current != null)
                {
                    if (current is DSharpNamespaceSymbol ns)
                    {
                        return ns;
                    }
                    current = current.ContainingSymbol;
                }
                return null;
            }
        }

        public DSharpAssemblySymbol ContainingAssembly => Compilation.Assembly;

        /// <summary>
        /// All source locations of this symbol
        /// </summary>
        public ImmutableArray<DSharpLocation> Locations
        {
            get
            {
                if (field.IsDefault)
                {
                    field = [.. DeclaringSyntaxReferences.Select(static r => new DSharpLocation(r.Tree, r.Span))];
                }
                return field;
            }
        }

        #region Controls
        /// <summary>
        /// Get attributes attached to symbol
        /// </summary>
        public virtual ImmutableArray<DSharpAttributeData> GetAttributes() => [];

        /// <summary>
        /// Get readable representation of symbol
        /// </summary>
        public virtual string ToDisplayString() => MetadataName;

        public override string ToString() => ToDisplayString();
        #endregion
    }
}
