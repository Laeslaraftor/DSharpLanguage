using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Local variable symbol
    /// </summary>
    public sealed class DSharpLocalSymbol(DSharpSymbol container, DSharpSyntaxTree? tree, DSharpSyntaxNode? declaration, string name, DSharpTypeNode? typeSyntax, DSharpExpressionNode? initializer)
        : DSharpSymbol(container.Compilation, name)
    {
        public override DSharpSymbolKind Kind => DSharpSymbolKind.Local;
        public DSharpSymbol Container { get; } = container;
        public override DSharpSymbol? ContainingSymbol => Container;
        public override ImmutableArray<DSharpSyntaxReference> DeclaringSyntaxReferences
        {
            get
            {
                if (tree == null || declaration == null)
                {
                    return default;
                }

                return [new(tree, declaration)];
            }
        }
        public DSharpTypeNode? TypeSyntax { get; } = typeSyntax;
        public DSharpExpressionNode? InitializerSyntax { get; } = initializer;
        public bool IsVar => TypeSyntax is DSharpNameTypeNode { IsVar: true };
        public DSharpTypeSymbol? ResolvedType { get; set; }

        public DSharpTypeSymbol Type
        {
            get
            {
                if (ResolvedType != null) return field ??= ResolvedType;
                if (field == null)
                {
                    if (_resolving)
                    {
                        Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.CyclicLocalType(Name, declaration?.Span ?? new(0, 0))  );
                        return new DSharpErrorTypeSymbol(Compilation, Name);
                    }
                    _resolving = true;
                    try
                    {
                        field = Compilation.GetTypeOfLocal(this);
                    }
                    finally
                    {
                        _resolving = false;
                    }
                }
                return field;
            }
        }

        private bool _resolving;

        public override string ToDisplayString() => Type.ToDisplayString() + " " + Name;

        internal static DSharpLocalSymbol CreateSynthesized(DSharpSymbol container, string name, DSharpTypeSymbol type)
        {
            var local = new DSharpLocalSymbol(container, null!, null!, name, null, null)
            {
                ResolvedType = type
            };
            return local;
        }
    }
}
