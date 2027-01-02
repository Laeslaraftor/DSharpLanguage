using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Named type symbol. Merges partial declarations, lazily creates members (including nested types),
    /// resolves base types with cycle detection and can be constructed with type arguments
    /// </summary>
    public sealed class DSharpNamedTypeSymbol : DSharpTypeSymbol
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.NamedType;
        public DSharpTypeKind TypeKind { get; }
        public DSharpDeclarationKey Key { get; }
        public int Arity => TypeParameters.Length;
        public override string Name { get; }
        public override string MetadataName => Arity > 0 ? Name + "`" + Arity : Name;
        public override DSharpSymbol? ContainingSymbol { get; }
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
        public override DSharpAccessibility DeclaredAccessibility { get; }
        public override bool IsValueType => TypeKind is DSharpTypeKind.Struct or DSharpTypeKind.Enum;
        public override bool IsStatic { get; }
        public override bool IsAbstract { get; }
        public override bool IsSealed { get; }
        public override DSharpSpecialType SpecialType { get; }

        public ImmutableArray<DSharpTypeDeclarationEntry> DeclarationEntries { get; }
        public bool IsPartial => DeclarationEntries.Length > 1;
        public bool IsScriptClass { get; }

        public DSharpNamedTypeSymbol OriginalDefinition { get; }
        public DSharpNamedTypeSymbol ConstructedFrom { get; }
        public ImmutableArray<DSharpTypeSymbol> TypeArguments { get; }
        public bool IsConstructed => TypeArguments.Length > 0;
        public bool IsGenericType => Arity > 0;

        internal DSharpTypeSubstitution Substitution { get; }
        internal ImmutableArray<DSharpMemberDeclarationEntry> MemberEntries { get; }

        private ImmutableArray<DSharpTypeParameterSymbol> _typeParameters;
        private ImmutableArray<DSharpSymbol> _members;
        private ImmutableArray<DSharpNamedTypeSymbol> _interfaces;
        private DSharpTypeSymbol? _baseType;
        private DSharpResolutionState _baseState;
        private readonly object _lock = new();

        internal DSharpNamedTypeSymbol(DSharpCompilation compilation, DSharpDeclarationKey key,
            ImmutableArray<DSharpTypeDeclarationEntry> entries) : base(compilation, key.Name)
        {
            Key = key;
            Name = key.Name;
            DeclarationEntries = entries;
            OriginalDefinition = this;
            ConstructedFrom = this;
            TypeArguments = [];
            Substitution = DSharpTypeSubstitution.Empty;
            var primary = entries[0].Declaration;
            TypeKind = GetTypeKind(primary.Kind);
            IsStatic = primary.IsStatic;
            IsAbstract = primary.IsAbstract;
            IsSealed = primary.IsSealed;
            DeclaredAccessibility = DSharpSymbolFactory.GetAccessibility(primary.Modifiers, DSharpAccessibility.Internal);
            ContainingSymbol = key.ContainingTypePath.Length > 0
                ? compilation.GetOrCreateTypeSymbol(GetParentKey(key))
                : compilation.GetOrCreateNamespace(key.Namespace);
            DeclaringSyntaxReferences = [.. entries.Select(static e => new DSharpSyntaxReference(e.Tree, e.Declaration))];
            MemberEntries = [.. entries.SelectMany(static e => e.Declaration.Members.Nodes.Select(m => new DSharpMemberDeclarationEntry(e.Tree, m)))];
            SpecialType = key.ContainingTypePath.Length == 0 ? GetSpecialType(key.MetadataName) : DSharpSpecialType.None;
        }

        private DSharpNamedTypeSymbol(DSharpCompilation compilation, DSharpNamedTypeSymbol definition,
            ImmutableArray<DSharpTypeSymbol> arguments, DSharpTypeSubstitution substitution) : base(compilation, definition.Name)
        {
            Key = definition.Key;
            Name = definition.Name;
            DeclarationEntries = definition.DeclarationEntries;
            OriginalDefinition = definition.OriginalDefinition;
            ConstructedFrom = definition;
            TypeArguments = arguments;
            Substitution = substitution;
            TypeKind = definition.TypeKind;
            IsStatic = definition.IsStatic;
            IsAbstract = definition.IsAbstract;
            IsSealed = definition.IsSealed;
            DeclaredAccessibility = definition.DeclaredAccessibility;
            ContainingSymbol = definition.ContainingSymbol;
            DeclaringSyntaxReferences = definition.DeclaringSyntaxReferences;
            MemberEntries = definition.MemberEntries;
            SpecialType = definition.SpecialType;
            IsScriptClass = definition.IsScriptClass;
            _typeParameters = definition.TypeParameters;
        }

        internal DSharpNamedTypeSymbol(DSharpCompilation compilation, string name, ImmutableArray<DSharpMemberDeclarationEntry> members)
            : base(compilation, name)
        {
            Name = name;
            DeclarationEntries = [];
            OriginalDefinition = this;
            ConstructedFrom = this;
            TypeArguments = [];
            Substitution = DSharpTypeSubstitution.Empty;
            TypeKind = DSharpTypeKind.Class;
            IsStatic = true;
            IsScriptClass = true;
            DeclaredAccessibility = DSharpAccessibility.Internal;
            ContainingSymbol = compilation.GlobalNamespace;
            DeclaringSyntaxReferences = [.. members.Select(static e => new DSharpSyntaxReference(e.Tree, e.Declaration))];
            MemberEntries = members;
            _typeParameters = [];
        }

        #region Type parameters
        public ImmutableArray<DSharpTypeParameterSymbol> TypeParameters
        {
            get
            {
                if (_typeParameters.IsDefault)
                {
                    lock (_lock)
                    {
                        if (_typeParameters.IsDefault)
                        {
                            var list = DeclarationEntries.Length > 0 ? DeclarationEntries[0].Declaration.TypeParameters : null;
                            _typeParameters = list == null ? [] : [.. list.Parameters.Nodes.Select((p, i) => new DSharpTypeParameterSymbol(this, p, i))];
                        }
                    }
                }
                return _typeParameters;
            }
        }

        public DSharpNamedTypeSymbol Construct(params ImmutableArray<DSharpTypeSymbol> arguments)
        {
            if (arguments.Length != Arity)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.WrongTypeArgumentsCount(MetadataName, Arity, arguments.Length, PrimarySpan));
                return this;
            }
            return Compilation.GetOrCreateConstructedType(OriginalDefinition, arguments);
        }

        internal DSharpNamedTypeSymbol CreateConstructed(ImmutableArray<DSharpTypeSymbol> arguments)
        {
            var substitution = DSharpTypeSubstitution.Create(TypeParameters, arguments);
            if (ContainingSymbol is DSharpNamedTypeSymbol { IsConstructed: true } outer)
            {
                substitution = outer.Substitution.With(substitution);
            }
            return new(Compilation, this, arguments, substitution);
        }
        #endregion

        #region Members
        public ImmutableArray<DSharpSymbol> GetMembers()
        {
            if (_members.IsDefault)
            {
                lock (_lock)
                {
                    if (_members.IsDefault)
                    {
                        _members = DSharpSymbolFactory.CreateMembers(this);
                    }
                }
            }
            return _members;
        }

        public ImmutableArray<DSharpSymbol> GetMembers(string name) => [.. GetMembers().Where(m => m.Name == name)];
        public ImmutableArray<DSharpMethodSymbol> GetMethods(string name) => [.. GetMembers(name).OfType<DSharpMethodSymbol>()];
        public ImmutableArray<DSharpMethodSymbol> GetConstructors() => [.. GetMembers().OfType<DSharpMethodSymbol>().Where(static m => m.MethodKind is DSharpMethodKind.Constructor or DSharpMethodKind.StaticConstructor)];
        public DSharpFieldSymbol? GetField(string name) => GetMembers(name).OfType<DSharpFieldSymbol>().FirstOrDefault();
        public DSharpPropertySymbol? GetProperty(string name) => GetMembers(name).OfType<DSharpPropertySymbol>().FirstOrDefault();
        public DSharpEventSymbol? GetEvent(string name) => GetMembers(name).OfType<DSharpEventSymbol>().FirstOrDefault();

        /// <summary>
        /// Nested types declared in this type (all partial parts merged)
        /// </summary>
        public ImmutableArray<DSharpNamedTypeSymbol> GetTypeMembers() => [.. GetMembers().OfType<DSharpNamedTypeSymbol>()];
        public ImmutableArray<DSharpNamedTypeSymbol> GetTypeMembers(string name) => [.. GetTypeMembers().Where(t => t.Name == name)];
        public ImmutableArray<DSharpNamedTypeSymbol> GetTypeMembers(string name, int arity) => [.. GetTypeMembers(name).Where(t => t.Arity == arity)];

        public DSharpSymbol? GetMemberBySyntax(DSharpSyntaxNode node)
        {
            foreach (var member in GetMembers())
            {
                foreach (var reference in member.DeclaringSyntaxReferences)
                {
                    if (reference.Node == node)
                    {
                        return member;
                    }
                }
            }
            return null;
        }

        private ImmutableArray<DSharpAttributeData> _attributes;

        public override ImmutableArray<DSharpAttributeData> GetAttributes()
        {
            if (_attributes.IsDefault)
            {
                var resolver = new DSharpTypeResolver(this);
                var builder = ImmutableArray.CreateBuilder<DSharpAttributeData>();
                foreach (var entry in DeclarationEntries)
                {
                    builder.AddRange(DSharpSymbolFactory.CreateAttributes(Compilation, entry.Tree, entry.Declaration.AttributeLists, resolver));
                }
                _attributes = builder.ToImmutable();
            }
            return _attributes;
        }
        #endregion

        #region Base types
        public DSharpTypeSymbol? BaseType
        {
            get
            {
                ResolveBaseTypes();
                return _baseType;
            }
        }

        public ImmutableArray<DSharpNamedTypeSymbol> Interfaces
        {
            get
            {
                ResolveBaseTypes();
                return _interfaces;
            }
        }

        public ImmutableArray<DSharpNamedTypeSymbol> AllInterfaces
        {
            get
            {
                if (field.IsDefault)
                {
                    HashSet<DSharpNamedTypeSymbol> result = [];
                    CollectInterfaces(this, result);
                    field = [.. result];
                }
                return field;
            }
        }

        private void ResolveBaseTypes()
        {
            if (_baseState == DSharpResolutionState.Done)
            {
                return;
            }
            lock (_lock)
            {
                if (_baseState == DSharpResolutionState.Done)
                {
                    return;
                }
                if (_baseState == DSharpResolutionState.InProgress)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.CyclicBaseType(MetadataName, PrimarySpan));
                    _baseType = null;
                    _interfaces = [];
                    _baseState = DSharpResolutionState.Done;
                    return;
                }
                _baseState = DSharpResolutionState.InProgress;
                var resolver = new DSharpTypeResolver(this);
                DSharpTypeSymbol? baseClass = null;
                var interfaces = ImmutableArray.CreateBuilder<DSharpNamedTypeSymbol>();
                foreach (var entry in DeclarationEntries)
                {
                    if (entry.Declaration.BaseList == null)
                    {
                        continue;
                    }
                    foreach (var typeNode in entry.Declaration.BaseList.Types.Nodes)
                    {
                        if (resolver.Resolve(typeNode) is not DSharpNamedTypeSymbol named || named.IsErrorType)
                        {
                            continue;
                        }
                        if (named.TypeKind == DSharpTypeKind.Interface)
                        {
                            interfaces.Add(named);
                        }
                        else if (baseClass == null && TypeKind == DSharpTypeKind.Class)
                        {
                            baseClass = named;
                        }
                    }
                }
                if (TypeKind == DSharpTypeKind.Class && baseClass == null && SpecialType != DSharpSpecialType.System_Object)
                {
                    baseClass = Compilation.GetTypeByMetadataName("System.Object");
                }
                _baseType = baseClass;
                _interfaces = interfaces.ToImmutable();
                _baseState = DSharpResolutionState.Done;
            }
        }

        private static void CollectInterfaces(DSharpNamedTypeSymbol type, HashSet<DSharpNamedTypeSymbol> result)
        {
            foreach (var @interface in type.Interfaces)
            {
                if (result.Add(@interface))
                {
                    CollectInterfaces(@interface, result);
                }
            }
            if (type.BaseType is DSharpNamedTypeSymbol baseType)
            {
                CollectInterfaces(baseType, result);
            }
        }
        #endregion

        #region Extra
        private DSharpTextSpan PrimarySpan => DeclaringSyntaxReferences.Length > 0 ? DeclaringSyntaxReferences[0].Span : default;

        private static DSharpDeclarationKey GetParentKey(DSharpDeclarationKey key)
        {
            var path = key.ContainingTypePath;
            int lastDot = path.LastIndexOf('.');
            var parentPath = lastDot < 0 ? "" : path[..lastDot];
            var parentName = lastDot < 0 ? path : path[(lastDot + 1)..];
            int arity = 0;
            int arityIndex = parentName.LastIndexOf('`');
            if (arityIndex != -1 && int.TryParse(parentName[(arityIndex + 1)..], out var parsed))
            {
                arity = parsed;
                parentName = parentName[..arityIndex];
            }
            return new(key.Namespace, parentPath, parentName, arity);
        }

        private static DSharpTypeKind GetTypeKind(DSharpSyntaxKind kind) => kind switch
        {
            DSharpSyntaxKind.StructDeclaration => DSharpTypeKind.Struct,
            DSharpSyntaxKind.InterfaceDeclaration => DSharpTypeKind.Interface,
            DSharpSyntaxKind.EnumDeclaration => DSharpTypeKind.Enum,
            DSharpSyntaxKind.DelegateDeclaration => DSharpTypeKind.Delegate,
            _ => DSharpTypeKind.Class
        };

        public override string ToDisplayString()
        {
            var result = Name;
            if (TypeArguments.Length > 0)
            {
                result += "<" + string.Join(", ", TypeArguments.Select(static t => t.ToDisplayString())) + ">";
            }
            return ContainingSymbol switch
            {
                DSharpNamedTypeSymbol type => type.ToDisplayString() + "." + result,
                DSharpNamespaceSymbol { IsGlobalNamespace: false } ns => ns.FullName + "." + result,
                _ => result
            };
        }
        #endregion
    }
}
