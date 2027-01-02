using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    /// <summary>
    /// Kind of bound node
    /// </summary>
    public enum DSharpBoundKind : byte
    {
        #region Expressions
        ErrorExpression, Literal, Local, Parameter, Field, Property, Event, This, Base,
        MethodGroup, DelegateCreation, Call, Index, Unary, Binary, Logical,
        Assignment, CompoundAssignment, Increment, Conversion, As, TypeCheck,
        Conditional, NullCoalescing, ConditionalAccess, ObjectCreation, ArrayCreation,
        TypeOf, SizeOf, NameOf, Throw, AddressOf, Dereference,
        #endregion

        #region Statements
        ErrorStatement, Block, LocalDeclaration, ExpressionStatement, If, While, For, ForEach,
        Try, CatchClause, Lock, Using, Return, YieldReturn, YieldBreak, Break, Continue,
        ThrowStatement, Switch, SwitchSection, LocalFunction,
        #endregion
    }

    /// <summary>
    /// Base of bound nodes. Bound tree is immutable and contains no syntax lookups
    /// </summary>
    public abstract class DSharpBoundNode(DSharpBoundKind kind, DSharpSyntaxNode? syntax)
    {
        public DSharpBoundKind Kind { get; } = kind;

        /// <summary>
        /// Syntax node this bound node was produced from. Null for compiler generated nodes
        /// </summary>
        public DSharpSyntaxNode? Syntax { get; } = syntax;

        public DSharpTextSpan Span => Syntax?.Span ?? default;

        public abstract IEnumerable<DSharpBoundNode> ChildNodes { get; }

        protected static IEnumerable<DSharpBoundNode> Children(params DSharpBoundNode?[] nodes)
        {
            foreach (var node in nodes)
            {
                if (node != null)
                {
                    yield return node;
                }
            }
        }

        protected static IEnumerable<DSharpBoundNode> Children<T>(IEnumerable<T> nodes) where T : DSharpBoundNode => nodes;

        public override string ToString() => $"{Kind} {Span}";
    }

    /// <summary>
    /// Base of bound expressions. Type is always known, void calls use System.Void symbol
    /// </summary>
    public abstract class DSharpBoundExpression(DSharpBoundKind kind, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundNode(kind, syntax)
    {
        public DSharpTypeSymbol Type { get; } = type;
        public bool IsError => Type.IsErrorType;

        /// <summary>
        /// Can this expression be assigned to
        /// </summary>
        public virtual bool IsWritable => false;
    }

    /// <summary>
    /// Base of bound statements
    /// </summary>
    public abstract class DSharpBoundStatement(DSharpBoundKind kind, DSharpSyntaxNode? syntax)
        : DSharpBoundNode(kind, syntax);

    /// <summary>
    /// Calling argument with ref kind and out designation
    /// </summary>
    public readonly record struct DSharpBoundArgument(DSharpBoundExpression Expression,
        DSharpRefKind RefKind = DSharpRefKind.None,
        DSharpLocalSymbol? OutLocal = null);

    /// <summary>
    /// Bound body of method with all hoisted locals
    /// </summary>
    public sealed class DSharpBoundMethodBody(DSharpMethodSymbol method, DSharpBoundBlockStatement body, IEnumerable<DSharpLocalSymbol> locals)
    {
        public DSharpMethodSymbol Method { get; } = method;
        public DSharpBoundBlockStatement Body { get; } = body;
        public IReadOnlyList<DSharpLocalSymbol> Locals { get; } = [.. locals];
        public bool IsIterator { get; internal set; }
    }
}
