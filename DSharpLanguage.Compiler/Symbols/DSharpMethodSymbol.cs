using DSharpLanguage.Compiler;
using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;
using System.Xml.Linq;

/// <summary>
/// Method symbol. Signature is resolved lazily, body is never touched here.
/// Generic methods can be constructed with type arguments (identity guaranteed by compilation)
/// </summary>
public sealed class DSharpMethodSymbol : DSharpSymbol
{
    public override DSharpSymbolKind Kind => DSharpSymbolKind.Method;
    public DSharpMethodKind MethodKind { get; }
    public DSharpNamedTypeSymbol? ContainingTypeSymbol { get; }
    public DSharpSymbol Owner { get; }
    public DSharpBaseMethodDeclarationNode? Declaration { get; }
    public DSharpLocalFunctionStatementNode? LocalDeclaration { get; }
    public DSharpSyntaxTree Tree { get; }
    public int Arity => TypeParameters.Length;
    public override DSharpSymbol? ContainingSymbol => Owner;
    public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences { get; }
    public override DSharpAccessibility DeclaredAccessibility { get; }
    public override bool IsStatic { get; }
    public override bool IsVirtual { get; }
    public override bool IsOverride { get; }
    public override bool IsAbstract { get; }
    public override bool IsSealed { get; }
    public override bool IsExtern { get; }
    public override bool IsImplicitlyDeclared => Declaration == null && LocalDeclaration == null;

    public DSharpMethodSymbol OriginalDefinition { get; }
    public DSharpMethodSymbol ConstructedFrom { get; }
    public ImmutableArray<DSharpTypeSymbol> TypeArguments { get; }
    public bool IsConstructed => TypeArguments.Length > 0;

    public DSharpSymbol? AssociatedSymbol { get; internal set; }

    internal ImmutableArray<DSharpWhereClauseNode> ConstraintClauses { get; }
    internal DSharpTypeSubstitution Substitution { get; }
    internal DSharpTypeNode? ReturnTypeSyntax { get; }
    internal DSharpParameterListNode? ParametersSyntax { get; }

    private ImmutableArray<DSharpTypeParameterSymbol> _typeParameters;
    private ImmutableArray<DSharpParameterSymbol> _parameters;
    private DSharpTypeSymbol? _returnType;
    private bool _returnTypeResolved;

    internal DSharpMethodSymbol(DSharpNamedTypeSymbol containingType, DSharpSyntaxTree tree,
        DSharpBaseMethodDeclarationNode declaration, string name, DSharpMethodKind kind,
        DSharpTypeNode? returnType, ImmutableArray<DSharpWhereClauseNode> constraints) : base(containingType.Compilation, name)
    {
        ContainingTypeSymbol = containingType;
        Owner = containingType;
        Tree = tree;
        Declaration = declaration;
        MethodKind = kind;
        ReturnTypeSyntax = returnType;
        ParametersSyntax = declaration.Parameters;
        ConstraintClauses = constraints;
        OriginalDefinition = this;
        ConstructedFrom = this;
        TypeArguments = [];
        Substitution = containingType.Substitution;
        DeclaringSyntaxReferences = [new(tree, declaration)];
        DeclaredAccessibility = DSharpSymbolFactory.GetAccessibility(declaration.Modifiers, DSharpAccessibility.Private);
        IsStatic = declaration.IsStatic || kind == DSharpMethodKind.StaticConstructor;
        IsVirtual = declaration.HasModifier(DSharpTokenKind.Virtual);
        IsOverride = declaration.HasModifier(DSharpTokenKind.Override);
        IsAbstract = declaration.IsAbstract;
        IsSealed = declaration.IsSealed;
        IsExtern = declaration.HasModifier(DSharpTokenKind.Extern);
    }

    internal DSharpMethodSymbol(DSharpSymbol owner, DSharpSyntaxTree tree, DSharpLocalFunctionStatementNode declaration)
        : base(owner.Compilation, declaration.Name.ValueText)
    {
        Owner = owner;
        ContainingTypeSymbol = owner.ContainingType;
        Tree = tree;
        LocalDeclaration = declaration;
        MethodKind = DSharpMethodKind.LocalFunction;
        ReturnTypeSyntax = declaration.ReturnType;
        ParametersSyntax = declaration.Parameters;
        ConstraintClauses = [.. declaration.Constraints.Nodes];
        OriginalDefinition = this;
        ConstructedFrom = this;
        TypeArguments = [];
        Substitution = ContainingTypeSymbol?.Substitution ?? DSharpTypeSubstitution.Empty;
        DeclaringSyntaxReferences = [new(tree, declaration)];
        IsStatic = declaration.Modifiers.Nodes.Any(static m => m.TokenKind == DSharpTokenKind.Static);
        IsExtern = declaration.Modifiers.Nodes.Any(static m => m.TokenKind == DSharpTokenKind.Extern);
    }

    private DSharpMethodSymbol(DSharpMethodSymbol definition, ImmutableArray<DSharpTypeSymbol> arguments)
        : base(definition.Compilation, definition.Name)
    {
        ContainingTypeSymbol = definition.ContainingTypeSymbol;
        Owner = definition.Owner;
        Tree = definition.Tree;
        Declaration = definition.Declaration;
        LocalDeclaration = definition.LocalDeclaration;
        MethodKind = definition.MethodKind;
        ReturnTypeSyntax = definition.ReturnTypeSyntax;
        ParametersSyntax = definition.ParametersSyntax;
        ConstraintClauses = definition.ConstraintClauses;
        OriginalDefinition = definition.OriginalDefinition;
        ConstructedFrom = definition;
        TypeArguments = arguments;
        Substitution = definition.Substitution.With(DSharpTypeSubstitution.Create(definition.TypeParameters, arguments));
        AssociatedSymbol = definition.AssociatedSymbol;
        DeclaringSyntaxReferences = definition.DeclaringSyntaxReferences;
        DeclaredAccessibility = definition.DeclaredAccessibility;
        IsStatic = definition.IsStatic;
        IsVirtual = definition.IsVirtual;
        IsOverride = definition.IsOverride;
        IsAbstract = definition.IsAbstract;
        IsSealed = definition.IsSealed;
        IsExtern = definition.IsExtern;
        _typeParameters = definition.TypeParameters;
    }

    #region Signature
    public ImmutableArray<DSharpTypeParameterSymbol> TypeParameters
    {
        get
        {
            if (_typeParameters.IsDefault)
            {
                if (Declaration is DSharpMethodDeclarationNode methodDeclaration)
                {
                    var typeParametes = methodDeclaration.TypeParameters;

                    if (typeParametes != null && typeParametes.Count > 0)
                    {
                        _typeParameters = [.. typeParametes.Parameters.Nodes.Select((p, i) => new DSharpTypeParameterSymbol(this, p, i, Tree))];
                    }
                    else
                    {
                        _typeParameters = [];
                    }
                }
                else
                {
                    var localTypeParameters = LocalDeclaration?.TypeParameters;

                    if (localTypeParameters != null && localTypeParameters.Arguments.Count > 0)
                    {
                        _typeParameters = [.. localTypeParameters.Arguments.Nodes.Select((p, i) => new DSharpTypeParameterSymbol(this, new(new([]), null, p.GetLastToken() ?? new(new(DSharpTokenKind.Identifier, p.Span, [], []))), i, Tree))];
                    }
                    else
                    {
                        _typeParameters = [];
                    }
                }
            }

            return _typeParameters;
        }
    }

    public DSharpTypeSymbol? ReturnType
    {
        get
        {
            if (!_returnTypeResolved)
            {
                _returnTypeResolved = true;
                if (ReturnTypeSyntax != null)
                {
                    _returnType = Substitution.Substitute(CreateResolver().Resolve(ReturnTypeSyntax));
                }
            }
            return _returnType;
        }
    }

    public ImmutableArray<DSharpParameterSymbol> Parameters
    {
        get
        {
            if (_parameters.IsDefault)
            {
                var nodes = ParametersSyntax?.Parameters.Nodes;
                _parameters = nodes == null ? [] : [.. nodes.Select((p, i) => new DSharpParameterSymbol(this, p, i))];
            }
            return _parameters;
        }
    }

    public bool IsParamsMethod => Parameters.Length > 0 && Parameters[^1].RefKind == DSharpRefKind.Params;
    public bool IsExtensionMethod => Parameters.Length > 0 && Parameters[0].RefKind == DSharpRefKind.This;

    /// <summary>
    /// Construct generic method definition with type arguments
    /// </summary>
    public DSharpMethodSymbol Construct(params ImmutableArray<DSharpTypeSymbol> arguments)
    {
        if (arguments.Length != Arity)
        {
            Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.WrongTypeArgumentsCount(Name, Arity, arguments.Length,
                DeclaringSyntaxReferences.Length > 0 ? DeclaringSyntaxReferences[0].Span : default));
            return this;
        }
        return Compilation.GetOrCreateConstructedMethod(OriginalDefinition, arguments);
    }

    internal DSharpMethodSymbol CreateConstructed(ImmutableArray<DSharpTypeSymbol> arguments) => new(this, arguments);

    internal DSharpTypeResolver CreateResolver()
        => ContainingTypeSymbol != null ? new(ContainingTypeSymbol, this) : new(Compilation, Tree, this);

    private ImmutableArray<DSharpAttributeData> _attributes;

    public override ImmutableArray<DSharpAttributeData> GetAttributes()
    {
        if (_attributes.IsDefault)
        {
            _attributes = Declaration == null ? [] : DSharpSymbolFactory.CreateAttributes(Compilation, Tree, Declaration.AttributeLists, CreateResolver());
        }
        return _attributes;
    }

    public bool HasSameSignature(DSharpMethodSymbol other)
    {
        if (Name != other.Name || Arity != other.Arity)
        {
            return false;
        }
        var left = Parameters;
        var right = other.Parameters;
        if (left.Length != right.Length)
        {
            return false;
        }
        for (int i = 0; i < left.Length; i++)
        {
            if (left[i].RefKind != right[i].RefKind || !Equals(left[i].Type, right[i].Type))
            {
                return false;
            }
        }
        return true;
    }

    public override string ToDisplayString()
    {
        var result = ContainingSymbol?.ToDisplayString() + "." + Name;
        if (Arity > 0)
        {
            result += "<" + string.Join(", ", TypeArguments.Length > 0
                ? TypeArguments.Select(static t => t.ToDisplayString())
                : TypeParameters.Select(static p => p.Name)) + ">";
        }
        return result + "(" + string.Join(", ", Parameters.Select(static p => p.ToDisplayString())) + ")";
    }
    #endregion
}