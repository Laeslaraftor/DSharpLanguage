using DSharpLanguage.Compiler.Binding.Lowering;
using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Emitting
{
    /// <summary>
    /// Emits whole compilation into assembly builder. Two-phase: declarations first, then bodies
    /// </summary>
    public sealed class DSharpCompilationEmitter(DSharpCompilation compilation, DSharpAssemblyBuilder assembly)
    {
        private readonly DSharpSymbolMemberProvider _provider = new(assembly);

        #region Controls
        public void Emit()
        {
            DeclareAll();
            EmitBodies();
        }

        private void DeclareAll()
        {
            foreach (var key in compilation.Declarations.Types.Keys)
            {
                var typeSymbol = compilation.GetOrCreateTypeSymbol(key);
                _provider.GetType(typeSymbol);
                foreach (var member in typeSymbol.GetMembers())
                {
                    IDSharpMemberInfo? _ = member switch
                    {
                        DSharpMethodSymbol method => _provider.GetMethod(method),
                        DSharpFieldSymbol field => _provider.GetField(field),
                        DSharpPropertySymbol property => _provider.GetProperty(property),
                        DSharpEventSymbol @event => _provider.GetEvent(@event),
                        DSharpNamedTypeSymbol nested => _provider.GetType(nested),
                        _ => null
                    };
                }
            }
        }

        private void EmitBodies()
        {
            foreach (var key in compilation.Declarations.Types.Keys)
            {
                var typeSymbol = compilation.GetOrCreateTypeSymbol(key);
                foreach (var member in typeSymbol.GetMembers())
                {
                    if (member is not DSharpMethodSymbol method || method.IsAbstract || method.IsExtern)
                    {
                        continue;
                    }
                    if (method.Declaration?.Body == null && method.LocalDeclaration?.Body == null)
                    {
                        continue;
                    }
                    EmitMethod(method);
                }
            }
        }

        private void EmitMethod(DSharpMethodSymbol method)
        {
            var model = compilation.GetSemanticModel(method.Tree);
            var body = model.BindMethodBody(method);
            var lowerer = new DSharpBoundLowerer(compilation);
            var lowered = lowerer.Lower(body);
            var builderMethod = (DSharpMethodBuilder)_provider.GetMethod(method);
            foreach (var local in lowered.Locals)
            {
                _ = _provider.GetOrCreateLocal(local);
            }
            var emitter = new DSharpBoundEmitter(builderMethod, _provider);
            emitter.Emit(lowered);
        }
        #endregion
    }
}
