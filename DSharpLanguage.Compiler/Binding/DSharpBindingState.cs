using DSharpLanguage.Compiler.Symbols;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Explicit state of method body binding
    /// </summary>
    public sealed class DSharpBindingState
    {
        public List<DSharpLocalSymbol> Locals { get; } = [];
        public int LoopDepth { get; set; }
        public int SwitchDepth { get; set; }
        public bool InCatch { get; set; }
        public bool InFinally { get; set; }
        public bool HasYield { get; set; }
        public bool IsUnsafe { get; set; }
        public bool InTryWithFinally { get; set; }
        public bool InLoop => LoopDepth > 0;
    }
}
