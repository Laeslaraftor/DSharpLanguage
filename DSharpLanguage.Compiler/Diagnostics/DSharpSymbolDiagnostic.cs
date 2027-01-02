using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        public static class Symbol
        {
            public const string PartialModifierRequiredId = "DS2001";
            public const string PartialKindMismatchId = "DS2002";
            public const string PartialModifiersMismatchId = "DS2003";
            public const string DuplicateMemberId = "DS2004";
            public const string CyclicBaseTypeId = "DS2005";
            public const string TypeNotFoundId = "DS2006";
            public const string WrongTypeArgumentsCountId = "DS2007";
            public const string SymbolNotFoundId = "DS2008";
            public const string AmbiguousSymbolId = "DS2009";
            public const string NoOverloadId = "DS2010";
            public const string AmbiguousOverloadId = "DS2011";
            public const string NotAssignableId = "DS2012";
            public const string CyclicLocalTypeId = "DS2013";
            public const string OperatorNotFoundId = "DS2014";

            public static DSharpDiagnosticMessage PartialModifierRequired(string name, DSharpTextSpan span)
                => Error(PartialModifierRequiredId, span, $"Missing 'partial' modifier on declaration of '{name}'");
            public static DSharpDiagnosticMessage PartialKindMismatch(string name, DSharpTextSpan span)
                => Error(PartialKindMismatchId, span, $"Partial declarations of '{name}' have different kind");

            public static DSharpDiagnosticMessage PartialModifiersMismatch(string name, DSharpTextSpan span)
                => Error(PartialModifiersMismatchId, span, $"Partial declarations of '{name}' have conflicting modifiers");

            public static DSharpDiagnosticMessage DuplicateMember(string name, DSharpTextSpan span)
                => Error(DuplicateMemberId, span, $"Type already defines a member called '{name}' with the same signature");

            public static DSharpDiagnosticMessage CyclicBaseType(string name, DSharpTextSpan span)
                => Error(CyclicBaseTypeId, span, $"Cyclic base type dependency detected on '{name}'");

            public static DSharpDiagnosticMessage TypeNotFound(string name, DSharpTextSpan span)
                => Error(TypeNotFoundId, span, $"Type or namespace '{name}' not found");

            public static DSharpDiagnosticMessage WrongTypeArgumentsCount(string name, int expected, int actual, DSharpTextSpan span)
                => Error(WrongTypeArgumentsCountId, span, $"Type '{name}' requires {expected} type arguments, got {actual}");

            public static DSharpDiagnosticMessage SymbolNotFound(string name, DSharpTextSpan span)
                => Error(SymbolNotFoundId, span, $"Name '{name}' does not exist in the current context");

            public static DSharpDiagnosticMessage AmbiguousSymbol(string name, DSharpTextSpan span)
                => Error(AmbiguousSymbolId, span, $"Name '{name}' is ambiguous between several declarations");

            public static DSharpDiagnosticMessage NoOverload(string name, int arguments, DSharpTextSpan span)
                => Error(NoOverloadId, span, $"No overload for '{name}' takes {arguments} arguments");

            public static DSharpDiagnosticMessage AmbiguousOverload(string name, DSharpTextSpan span)
                => Error(AmbiguousOverloadId, span, $"Call to '{name}' is ambiguous between several overloads");

            public static DSharpDiagnosticMessage NotAssignable(string from, string to, DSharpTextSpan span)
                => Error(NotAssignableId, span, $"Cannot convert '{from}' to '{to}'");

            public static DSharpDiagnosticMessage CyclicLocalType(string name, DSharpTextSpan span)
                => Error(CyclicLocalTypeId, span, $"Cannot infer type of '{name}': initializer references itself");

            public static DSharpDiagnosticMessage OperatorNotFound(string @operator, string type, DSharpTextSpan span)
                => Error(OperatorNotFoundId, span, $"Operator '{@operator}' cannot be applied to operand of type '{type}'");
        }
    }
}