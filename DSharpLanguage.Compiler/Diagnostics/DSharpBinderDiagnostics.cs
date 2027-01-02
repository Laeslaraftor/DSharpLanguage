using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Diagnostics
{
    internal static partial class DSharpDiagnostics
    {
        public static class Binder
        {
            public const string UseOfUnassignedLocalId = "DS2101";
            public const string NotAllPathsReturnId = "DS2102";
            public const string UnreachableCodeId = "DS2103";
            public const string BreakOutsideLoopId = "DS2104";
            public const string ContinueOutsideLoopId = "DS2105";
            public const string ReturnInFinallyId = "DS2106";
            public const string YieldInFinallyId = "DS2107";
            public const string NotWritableId = "DS2108";
            public const string NotAddressableId = "DS2109";
            public const string UnsafeRequiredId = "DS2110";
            public const string NotAPointerId = "DS2111";
            public const string ThisUnavailableId = "DS2112";
            public const string BaseUnavailableId = "DS2113";
            public const string NotInvocableId = "DS2114";
            public const string NoIndexerId = "DS2115";
            public const string CanNotInstantiateId = "DS2116";
            public const string VarWithoutInitializerId = "DS2117";
            public const string ReturnValueRequiredId = "DS2118";
            public const string ReturnValueNotAllowedId = "DS2119";
            public const string UnsupportedExpressionId = "DS2120";
            public const string UnsupportedStatementId = "DS2121";
            public const string UnsupportedPatternId = "DS2122";
            public const string NoDisposeMethodId = "DS2123";
            public const string LockValueTypeId = "DS2124";
            public const string DuplicateLocalId = "DS2125";
            public const string NodeWithoutTreeId = "DS2126";

            public static DSharpDiagnosticMessage NodeWithoutTree(DSharpTextSpan span)
                => Warning(NodeWithoutTreeId, span, "Binding was required for node that not contains at tree. Current binder was returned.");
            public static DSharpDiagnosticMessage UseOfUnassignedLocal(string name, DSharpTextSpan span)
                => Warning(UseOfUnassignedLocalId, span, $"Use of possibly unassigned local variable '{name}'");
            public static DSharpDiagnosticMessage NotAllPathsReturn(string method, DSharpTextSpan span)
                => Error(NotAllPathsReturnId, span, $"Not all code paths of '{method}' return a value");
            public static DSharpDiagnosticMessage UnreachableCode(DSharpTextSpan span)
                => Warning(UnreachableCodeId, span, "Unreachable code detected");
            public static DSharpDiagnosticMessage BreakOutsideLoop(DSharpTextSpan span)
                => Error(BreakOutsideLoopId, span, "'break' is not valid outside of loop or switch");
            public static DSharpDiagnosticMessage ContinueOutsideLoop(DSharpTextSpan span)
                => Error(ContinueOutsideLoopId, span, "'continue' is not valid outside of loop");
            public static DSharpDiagnosticMessage ReturnInFinally(DSharpTextSpan span)
                => Error(ReturnInFinallyId, span, "Control cannot leave the body of a finally clause");
            public static DSharpDiagnosticMessage YieldInFinally(DSharpTextSpan span)
                => Error(YieldInFinallyId, span, "'yield' is not valid inside a finally clause");
            public static DSharpDiagnosticMessage NotWritable(DSharpTextSpan span)
                => Error(NotWritableId, span, "Left side of assignment must be a variable, field, property or indexer");
            public static DSharpDiagnosticMessage NotAddressable(DSharpTextSpan span)
                => Error(NotAddressableId, span, "Cannot take address of this expression");
            public static DSharpDiagnosticMessage UnsafeRequired(DSharpTextSpan span)
                => Error(UnsafeRequiredId, span, "Pointer operations require unsafe context");
            public static DSharpDiagnosticMessage NotAPointer(string type, DSharpTextSpan span)
                => Error(NotAPointerId, span, $"Type '{type}' is not a pointer");
            public static DSharpDiagnosticMessage ThisUnavailable(DSharpTextSpan span)
                => Error(ThisUnavailableId, span, "'this' is not available in the current context");
            public static DSharpDiagnosticMessage BaseUnavailable(DSharpTextSpan span)
                => Error(BaseUnavailableId, span, "'base' is not available in the current context");
            public static DSharpDiagnosticMessage NotInvocable(DSharpTextSpan span)
                => Error(NotInvocableId, span, "Expression is not invocable");
            public static DSharpDiagnosticMessage NoIndexer(string type, DSharpTextSpan span)
                => Error(NoIndexerId, span, $"Type '{type}' does not have an applicable indexer");
            public static DSharpDiagnosticMessage CanNotInstantiate(string type, DSharpTextSpan span)
                => Error(CanNotInstantiateId, span, $"Cannot create an instance of '{type}'");
            public static DSharpDiagnosticMessage VarWithoutInitializer(DSharpTextSpan span)
                => Error(VarWithoutInitializerId, span, "Implicitly typed variable must have an initializer");
            public static DSharpDiagnosticMessage ReturnValueRequired(DSharpTextSpan span)
                => Error(ReturnValueRequiredId, span, "Return statement must return a value");
            public static DSharpDiagnosticMessage ReturnValueNotAllowed(DSharpTextSpan span)
                => Error(ReturnValueNotAllowedId, span, "Return statement cannot return a value from void method");
            public static DSharpDiagnosticMessage UnsupportedExpression(DSharpSyntaxKind kind, DSharpTextSpan span)
                => Error(UnsupportedExpressionId, span, $"Expression '{kind}' is not supported by binder");
            public static DSharpDiagnosticMessage UnsupportedStatement(DSharpSyntaxKind kind, DSharpTextSpan span)
                => Error(UnsupportedStatementId, span, $"Statement '{kind}' is not supported by binder");
            public static DSharpDiagnosticMessage UnsupportedPattern(DSharpSyntaxKind kind, DSharpTextSpan span)
                => Error(UnsupportedPatternId, span, $"Pattern '{kind}' is not supported by binder");
            public static DSharpDiagnosticMessage NoDisposeMethod(string type, DSharpTextSpan span)
                => Error(NoDisposeMethodId, span, $"Type '{type}' does not implement IDisposable");
            public static DSharpDiagnosticMessage LockValueType(DSharpTextSpan span)
                => Error(LockValueTypeId, span, "Only reference types can be locked");
            public static DSharpDiagnosticMessage DuplicateLocal(string name, DSharpTextSpan span)
                => Error(DuplicateLocalId, span, $"A local variable named '{name}' is already defined in this scope");

        }
    }
}
