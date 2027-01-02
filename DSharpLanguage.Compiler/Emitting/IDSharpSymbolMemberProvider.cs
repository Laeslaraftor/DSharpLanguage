using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Emitting
{
    /// <summary>
    /// Bridge between symbols and builders. Implemented by symbol-to-builder creation phase
    /// </summary>
    public interface IDSharpSymbolMemberProvider
    {
        IDSharpType GetType(DSharpTypeSymbol type);
        IDSharpMemberInfo GetMember(DSharpSymbol symbol);
        IDSharpMethodInfo GetMethod(DSharpMethodSymbol method);
        IDSharpFieldInfo GetField(DSharpFieldSymbol field);
        IDSharpPropertyInfo GetProperty(DSharpPropertySymbol property);
        IDSharpEventInfo GetEvent(DSharpEventSymbol @event);
        IDSharpParameterInfo GetParameter(DSharpParameterSymbol parameter);
        IDSharpParameterInfo GetOrCreateLocal(DSharpLocalSymbol local);
    }
}
