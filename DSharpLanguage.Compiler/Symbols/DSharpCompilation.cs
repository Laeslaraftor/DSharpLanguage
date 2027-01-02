using DSharpLanguage.Compiler.Binding;
using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Runtime;
using System.Collections.Immutable;
using System.Diagnostics;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Immutable snapshot: all syntax trees + referenced assemblies.
    /// Symbols live here and have guaranteed identity
    /// </summary>
    public sealed class DSharpCompilation
    {
        public string AssemblyName { get; }
        public ImmutableArray<DSharpSyntaxTree> SyntaxTrees { get; }
        public ImmutableArray<IDSharpAssembly> References { get; }

        public DSharpDeclarationTable Declarations
        {
            get
            {
                field ??= new(SyntaxTrees);
                return field;
            }
        }

        public DSharpAssemblySymbol Assembly
        {
            get
            {
                field ??= new(this);
                return field;
            }
        }

        public DSharpNamespaceSymbol GlobalNamespace => Assembly.GlobalNamespace;

        /// <summary>
        /// Synthetic type that contains global functions and variables of all scripts
        /// </summary>
        public DSharpNamedTypeSymbol? ScriptClass
        {
            get
            {
                if (!_scriptClassResolved)
                {
                    _scriptClassResolved = true;
                    var globals = Declarations.GlobalMembers;
                    _scriptClass = globals.Length == 0 ? null : new DSharpNamedTypeSymbol(this, "<Script>", globals);
                }
                return _scriptClass;
            }
        }

        private readonly Dictionary<DSharpDeclarationKey, DSharpNamedTypeSymbol> _typeCache = [];
        private readonly Dictionary<string, DSharpNamespaceSymbol> _namespaceCache = [];
        private readonly Dictionary<DSharpNamedTypeSymbol, List<DSharpNamedTypeSymbol>> _constructedCache = [];
        private readonly Dictionary<IDSharpType, DSharpMetadataTypeSymbol> _metadataCache = [];
        private readonly Dictionary<DSharpSyntaxTree, DSharpSemanticModel> _models = [];
        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];
        private readonly Dictionary<DSharpMethodSymbol, List<DSharpMethodSymbol>> _constructedMethodCache = [];
#if NET9_0_OR_GREATER
        private readonly Lock _lock = new();
#else
        private readonly object _lock = new();
#endif
        private DSharpNamedTypeSymbol? _scriptClass;
        private bool _scriptClassResolved;

        public DSharpTypeSymbol GetNullable(DSharpTypeSymbol type)
    => type.IsValueType && GetTypeByMetadataName("System.Nullable`1") is DSharpNamedTypeSymbol nullableType
        ? nullableType.Construct(type) : type;

        public DSharpTypeSymbol UnwrapNullable(DSharpTypeSymbol type)
            => type is DSharpNamedTypeSymbol { SpecialType: DSharpSpecialType.System_Nullable_T, IsConstructed: true } nullable
                ? nullable.TypeArguments[0] : type;

        public DSharpTypeSymbol GetSpan(DSharpTypeSymbol elementType)
            => GetTypeByMetadataName("System.Span`1") is DSharpNamedTypeSymbol span ? span.Construct(elementType) : GetArrayType(elementType);

        /// <summary>
        /// Element type of array, span or IEnumerable&lt;T&gt;
        /// </summary>
        public DSharpTypeSymbol? GetElementType(DSharpTypeSymbol type) => type switch
        {
            DSharpArrayTypeSymbol array => array.ElementType,
            DSharpNamedTypeSymbol { IsConstructed: true } named when named.SpecialType is DSharpSpecialType.System_Array or DSharpSpecialType.None
                => named.TypeArguments.Length == 1 ? named.TypeArguments[0] : null,
            _ => null
        };

        public DSharpPropertySymbol? GetArrayIndexer(DSharpArrayTypeSymbol array)
            => GetTypeByMetadataName("System.Array`1") is DSharpNamedTypeSymbol definition
                ? definition.Construct(array.ElementType).GetProperty("Item") : null;


        private DSharpCompilation(string assemblyName, ImmutableArray<DSharpSyntaxTree> trees, ImmutableArray<IDSharpAssembly> references)
        {
            AssemblyName = assemblyName;
            SyntaxTrees = trees;
            References = references;
        }

        #region Creating
        public static DSharpCompilation Create(string assemblyName, IEnumerable<DSharpSyntaxTree> trees, IEnumerable<IDSharpAssembly>? references = null)
            => new(assemblyName, [.. trees], references == null ? [] : [.. references]);

        public DSharpCompilation AddSyntaxTrees(params DSharpSyntaxTree[] trees) => new(AssemblyName, [.. SyntaxTrees, .. trees], References);
        public DSharpCompilation WithReferences(params IDSharpAssembly[] references) => new(AssemblyName, SyntaxTrees, [.. references]);
        #endregion

        #region Symbols
        /// <summary>
        /// Get or create source type symbol. Identity is guaranteed
        /// </summary>
        public DSharpNamedTypeSymbol GetOrCreateTypeSymbol(DSharpDeclarationKey key)
        {
            lock (_lock)
            {
                if (_typeCache.TryGetValue(key, out var symbol))
                {
                    return symbol;
                }
                symbol = new(this, key, Declarations.Types[key]);
                _typeCache.Add(key, symbol);
                return symbol;
            }
        }

        /// <summary>
        /// Get or create constructed generic type. Identity is guaranteed for same arguments
        /// </summary>
        public DSharpNamedTypeSymbol GetOrCreateConstructedType(DSharpNamedTypeSymbol definition, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            lock (_lock)
            {
                if (!_constructedCache.TryGetValue(definition, out var constructions))
                {
                    constructions = [];
                    _constructedCache.Add(definition, constructions);
                }
                foreach (var construction in constructions)
                {
                    if (construction.TypeArguments.SequenceEqual(arguments))
                    {
                        return construction;
                    }
                }
                var created = definition.CreateConstructed(arguments);
                constructions.Add(created);
                return created;
            }
        }
        /// <summary>
        /// Get or create constructed generic method. Identity is guaranteed for same arguments
        /// </summary>
        public DSharpMethodSymbol GetOrCreateConstructedMethod(DSharpMethodSymbol definition, ImmutableArray<DSharpTypeSymbol> arguments)
        {
            lock (_lock)
            {
                if (!_constructedMethodCache.TryGetValue(definition, out var constructions))
                {
                    constructions = [];
                    _constructedMethodCache.Add(definition, constructions);
                }
                foreach (var construction in constructions)
                {
                    if (construction.TypeArguments.SequenceEqual(arguments))
                    {
                        return construction;
                    }
                }
                var created = definition.CreateConstructed(arguments);
                constructions.Add(created);
                return created;
            }
        }

        public DSharpArrayTypeSymbol GetArrayType(DSharpTypeSymbol elementType, int rank = 1)
        {
            lock (_lock)
            {
                _arrayCache ??= [];
                foreach (var array in _arrayCache)
                {
                    if (array.ElementType == elementType && array.Rank == rank)
                    {
                        return array;
                    }
                }
                var created = new DSharpArrayTypeSymbol(this, elementType, rank);
                _arrayCache.Add(created);
                return created;
            }
        }

        public DSharpPointerTypeSymbol GetPointerType(DSharpTypeSymbol pointee)
        {
            lock (_lock)
            {
                _pointerCache ??= [];
                foreach (var pointer in _pointerCache)
                {
                    if (pointer.PointeeType == pointee)
                    {
                        return pointer;
                    }
                }
                var created = new DSharpPointerTypeSymbol(this, pointee);
                _pointerCache.Add(created);
                return created;
            }
        }

        public DSharpNamespaceSymbol GetOrCreateNamespace(string fullName)
        {
            lock (_lock)
            {
                if (_namespaceCache.TryGetValue(fullName, out var ns))
                {
                    return ns;
                }
                ns = new(this, fullName);
                _namespaceCache.Add(fullName, ns);
                return ns;
            }
        }

        /// <summary>
        /// Wrap referenced (metadata) type as symbol. Identity is guaranteed
        /// </summary>
        public DSharpMetadataTypeSymbol GetOrCreateMetadataType(IDSharpType type)
        {
            lock (_lock)
            {
                if (_metadataCache.TryGetValue(type, out var symbol))
                {
                    return symbol;
                }
                symbol = DSharpMetadataTypeSymbol.Create(this, type);
                _metadataCache.Add(type, symbol);
                return symbol;
            }
        }

        /// <summary>
        /// Lookup type by metadata name (Namespace.Outer.Inner.Name`arity)
        /// </summary>
        public DSharpTypeSymbol? GetTypeByMetadataName(string metadataName)
        {
            foreach (var key in Declarations.Types.Keys)
            {
                if (key.MetadataName == metadataName)
                {
                    return GetOrCreateTypeSymbol(key);
                }
            }
            foreach (var reference in References)
            {
                if (reference.TryGetType(metadataName, out var type))
                {
                    return GetOrCreateMetadataType(type);
                }
            }
            return null;
        }

        /// <summary>
        /// Get type of local variable, inferring var from initializer
        /// </summary>
        internal DSharpTypeSymbol GetTypeOfLocal(DSharpLocalSymbol local)
        {
            var model = GetSemanticModel(local.DeclaringSyntaxReferences[0].Tree);
            if (local.IsVar)
            {
                if (local.InitializerSyntax == null)
                {
                    AddSymbolDiagnostic(DSharpDiagnostics.Symbol.CyclicLocalType(local.Name, local.DeclaringSyntaxReferences[0].Span));
                    return new DSharpErrorTypeSymbol(this, local.Name);
                }
                return model.GetTypeInfo(local.InitializerSyntax).Type ?? new DSharpErrorTypeSymbol(this, local.Name);
            }
            var binder = model.GetBinder(local.DeclaringSyntaxReferences[0].Node);
            return local.TypeSyntax == null ? new DSharpErrorTypeSymbol(this, local.Name) : binder.BindType(local.TypeSyntax);
        }

        private List<DSharpArrayTypeSymbol>? _arrayCache;
        private List<DSharpPointerTypeSymbol>? _pointerCache;
        #endregion

        #region Semantic models
        /// <summary>
        /// Get semantic model for tree. Model is cached per compilation
        /// </summary>
        public DSharpSemanticModel GetSemanticModel(DSharpSyntaxTree tree)
        {
            lock (_lock)
            {
                if (_models.TryGetValue(tree, out var model))
                {
                    return model;
                }
                model = new(this, tree);
                _models.Add(tree, model);
                return model;
            }
        }
        #endregion

        #region Diagnostics
        public void AddSymbolDiagnostic(DSharpDiagnosticMessage diagnostic)
        {
            lock (_lock)
            {
                _diagnostics.Add(diagnostic);
            }
        }

        /// <summary>
        /// All diagnostics: syntax + declaration merge + symbols + binding
        /// </summary>
        public ImmutableArray<DSharpDiagnosticMessage> GetDiagnostics()
        {
            var builder = ImmutableArray.CreateBuilder<DSharpDiagnosticMessage>();
            foreach (var tree in SyntaxTrees)
            {
                builder.AddRange(tree.Diagnostics);
                builder.AddRange(GetSemanticModel(tree).GetDiagnostics());
            }
            builder.AddRange(Declarations.Diagnostics);
            foreach (var key in Declarations.Types.Keys)
            {
                Debug.WriteLine(key);
                builder.AddRange(GetDeclarationDiagnostics(GetOrCreateTypeSymbol(key)));
            }
            lock (_lock)
            {
                builder.AddRange(_diagnostics);
            }
            return builder.ToImmutable();
        }

        /// <summary>
        /// Check members of type for duplicates. Forces signature resolution
        /// </summary>
        public ImmutableArray<DSharpDiagnosticMessage> GetDeclarationDiagnostics(DSharpNamedTypeSymbol type)
        {
            List<DSharpDiagnosticMessage> diagnostics = [];
            var members = type.GetMembers();
            for (int i = 0; i < members.Length; i++)
            {
                for (int j = i + 1; j < members.Length; j++)
                {
                    var left = members[i];
                    var right = members[j];
                    if (left.Name != right.Name || left.Kind != right.Kind)
                    {
                        continue;
                    }
                    
                    bool duplicate = left is DSharpMethodSymbol leftMethod && right is DSharpMethodSymbol rightMethod
                        ? leftMethod.HasSameSignature(rightMethod)
                        : left is not DSharpMethodSymbol;
                    if (duplicate && right.DeclaringSyntaxReferences.Length > 0)
                    {
                        diagnostics.Add(DSharpDiagnostics.Symbol.DuplicateMember(left.Name, right.DeclaringSyntaxReferences[0].Span));
                    }
                }
            }
            return [.. diagnostics];
        }
        #endregion
    }
}
