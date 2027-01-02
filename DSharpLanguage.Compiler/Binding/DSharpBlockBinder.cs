using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System.Collections.Immutable;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Block scope: locals, local functions, out variables and pattern designations
    /// </summary>
    internal sealed class DSharpBlockBinder(DSharpSymbol container, DSharpSyntaxTree tree, DSharpSyntaxNode block, DSharpBinder next)
        : DSharpBinder(container.Compilation, next)
    {
        public DSharpSyntaxNode Block { get; } = block;
        public override DSharpSymbol? ContainingSymbol => container;

        private ImmutableArray<DSharpSymbol> _locals;

        public override ImmutableArray<DSharpSymbol> LookupLocal(string name, int arity)
            => arity == 0 ? [.. Locals.Where(s => s.Name == name)] : [];

        /// <summary>
        /// Find local by its declaration node
        /// </summary>
        public DSharpSymbol? FindByDeclaration(DSharpSyntaxNode node)
        {
            foreach (var local in Locals)
            {
                foreach (var reference in local.DeclaringSyntaxReferences)
                {
                    if (reference.Node == node)
                    {
                        return local;
                    }
                }
            }
            return null;
        }
        /// <summary>
        /// Declare local in this block and register it in body state
        /// </summary>
        public DSharpLocalSymbol DeclareLocal(string name, DSharpTypeSymbol type, DSharpSyntaxNode declaration)
        {
            if (LookupLocal(name, 0).Length > 0)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Symbol.DuplicateMember(name, declaration.Span));
            }
            var local = new DSharpLocalSymbol(ContainingSymbol ?? Compilation.Assembly, tree, declaration, name, null, null)
            {
                ResolvedType = type
            };
            State.Locals.Add(local);
            _declaredLocals.Add(local);
            return local;
        }

        private readonly List<DSharpLocalSymbol> _declaredLocals = [];

        private ImmutableArray<DSharpSymbol> Locals
        {
            get
            {
                if (_locals.IsDefault)
                {
                    List<DSharpSymbol> locals = [];
                    Collect(Block, locals);
                    _locals = [.. locals];
                }
                return _locals;
            }
        }

        private void Collect(DSharpSyntaxNode node, List<DSharpSymbol> locals)
        {
            switch (node)
            {
                case DSharpLocalDeclarationStatementNode declaration:
                    foreach (var declarator in declaration.Declaration.Declarators.Nodes)
                    {
                        locals.Add(new DSharpLocalSymbol(container, tree, declarator, declarator.Name.ValueText,
                            declaration.Declaration.Type, declarator.Initializer));
                    }
                    break;
                case DSharpForEachStatementNode forEach:
                    locals.Add(new DSharpLocalSymbol(container, tree, forEach.Name, forEach.Name.ValueText, forEach.Type, null));
                    break;
                case DSharpLocalFunctionStatementNode localFunction:
                    locals.Add(new DSharpMethodSymbol(container, tree, localFunction));
                    return;
                case DSharpOutExpressionNode { Expression: DSharpDeclarationExpressionNode outDeclaration }:
                    locals.Add(new DSharpLocalSymbol(container, tree, outDeclaration, outDeclaration.Name.ValueText, outDeclaration.Type, null));
                    break;
                case DSharpTypePatternNode { Designation: { } designation }:
                    locals.Add(new DSharpLocalSymbol(container, tree, designation, designation.ValueText, node is DSharpTypePatternNode pattern ? pattern.Type : null, null));
                    break;
                case DSharpForStatementNode forNode when forNode.Initializer is DSharpVariableDeclarationNode varDecl:
                    foreach (var declarator in varDecl.Declarators.Nodes)
                    {
                        locals.Add(new DSharpLocalSymbol(container, tree, declarator,
                            declarator.Name.ValueText, varDecl.Type, declarator.Initializer));
                    }
                    break;
            }
            foreach (var child in node.ChildNodes)
            {
                // nested blocks and lambdas have their own scopes
                if (child is DSharpBlockNode or DSharpLambdaExpressionNode or DSharpAnonymousMethodExpressionNode or DSharpLocalFunctionStatementNode)
                {
                    continue;
                }
                Collect(child, locals);
            }
        }
    }
}
