using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    public sealed class DSharpBoundErrorExpression(DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.ErrorExpression, type, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundLiteralExpression(DSharpLiteralValue value, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Literal, type, syntax)
    {
        public DSharpLiteralValue Value { get; } = value;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundLocalExpression(DSharpLocalSymbol local, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Local, local.Type, syntax)
    {
        public DSharpLocalSymbol Local { get; } = local;
        public override bool IsWritable => true;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundParameterExpression(DSharpParameterSymbol parameter, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Parameter, parameter.Type, syntax)
    {
        public DSharpParameterSymbol Parameter { get; } = parameter;
        public override bool IsWritable => Parameter.RefKind != DSharpRefKind.Params;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundFieldExpression(DSharpBoundExpression? instance, DSharpFieldSymbol field, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Field, field.Type, syntax)
    {
        public DSharpBoundExpression? Instance { get; } = instance;
        public DSharpFieldSymbol Field { get; } = field;
        public override bool IsWritable => !Field.IsReadOnly;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance]);
    }

    public sealed class DSharpBoundPropertyExpression(DSharpBoundExpression? instance, DSharpPropertySymbol property, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Property, property.Type, syntax)
    {
        public DSharpBoundExpression? Instance { get; } = instance;
        public DSharpPropertySymbol Property { get; } = property;
        public override bool IsWritable => Property.SetMethod != null;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance]);
    }

    public sealed class DSharpBoundEventExpression(DSharpBoundExpression? instance, DSharpEventSymbol @event, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Event, @event.Type, syntax)
    {
        public DSharpBoundExpression? Instance { get; } = instance;
        public DSharpEventSymbol Event { get; } = @event;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance]);
    }

    public sealed class DSharpBoundThisExpression(DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.This, type, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundBaseExpression(DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Base, type, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundMethodGroupExpression(DSharpBoundExpression? instance, ImmutableArray<DSharpMethodSymbol> methods, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.MethodGroup, type, syntax)
    {
        public DSharpBoundExpression? Instance { get; } = instance;
        public ImmutableArray<DSharpMethodSymbol> Methods { get; } = methods;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance]);
    }

    public sealed class DSharpBoundDelegateCreationExpression(DSharpMethodSymbol method, DSharpBoundExpression? instance, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.DelegateCreation, type, syntax)
    {
        public DSharpMethodSymbol Method { get; } = method;
        public DSharpBoundExpression? Instance { get; } = instance;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance]);
    }

    public sealed class DSharpBoundCallExpression(DSharpMethodSymbol method,
        DSharpBoundExpression? instance,
        ImmutableArray<DSharpBoundArgument> arguments,
        DSharpTypeSymbol type,
        DSharpSyntaxNode? syntax) : DSharpBoundExpression(DSharpBoundKind.Call, type, syntax)
    {
        public DSharpMethodSymbol Method { get; } = method;
        public DSharpBoundExpression? Instance { get; } = instance;
        public ImmutableArray<DSharpBoundArgument> Arguments { get; } = arguments;
        public bool IsVirtual => !Method.IsStatic && !Method.IsSealed && (Method.IsVirtual || Method.IsAbstract);
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance, .. Arguments.Select(static a => a.Expression)]);
    }

    public sealed class DSharpBoundIndexExpression(DSharpBoundExpression instance,
        DSharpPropertySymbol indexer,
        ImmutableArray<DSharpBoundArgument> arguments,
        DSharpSyntaxNode? syntax) : DSharpBoundExpression(DSharpBoundKind.Index, indexer.Type, syntax)
    {
        public DSharpBoundExpression Instance { get; } = instance;
        public DSharpPropertySymbol Indexer { get; } = indexer;
        public ImmutableArray<DSharpBoundArgument> Arguments { get; } = arguments;
        public override bool IsWritable => Indexer.SetMethod != null;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Instance, .. Arguments.Select(static a => a.Expression)]);
    }

    public sealed class DSharpBoundUnaryExpression(DSharpUnaryOperator @operator, DSharpBoundExpression operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax, DSharpMethodSymbol? method = null)
        : DSharpBoundExpression(DSharpBoundKind.Unary, type, syntax)
    {
        public DSharpUnaryOperator Operator { get; } = @operator;
        public DSharpBoundExpression Operand { get; } = operand;
        public DSharpMethodSymbol? UserDefinedMethod { get; } = method;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundBinaryExpression(DSharpBinaryOperator @operator, DSharpBoundExpression left, DSharpBoundExpression right, DSharpTypeSymbol type, DSharpSyntaxNode? syntax, DSharpMethodSymbol? method = null)
        : DSharpBoundExpression(DSharpBoundKind.Binary, type, syntax)
    {
        public DSharpBinaryOperator Operator { get; } = @operator;
        public DSharpBoundExpression Left { get; } = left;
        public DSharpBoundExpression Right { get; } = right;
        public DSharpMethodSymbol? UserDefinedMethod { get; } = method;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Left, Right]);
    }

    public sealed class DSharpBoundLogicalExpression(DSharpBinaryOperator @operator, DSharpBoundExpression left, DSharpBoundExpression right, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Logical, type, syntax)
    {
        public DSharpBinaryOperator Operator { get; } = @operator;
        public DSharpBoundExpression Left { get; } = left;
        public DSharpBoundExpression Right { get; } = right;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Left, Right]);
    }

    public sealed class DSharpBoundAssignmentExpression(DSharpBoundExpression target, DSharpBoundExpression value, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Assignment, target.Type, syntax)
    {
        public DSharpBoundExpression Target { get; } = target;
        public DSharpBoundExpression Value { get; } = value;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Target, Value]);
    }

    public sealed class DSharpBoundCompoundAssignmentExpression(DSharpBoundExpression target, DSharpBinaryOperator @operator, DSharpBoundExpression value, DSharpSyntaxNode? syntax, DSharpMethodSymbol? method = null)
        : DSharpBoundExpression(DSharpBoundKind.CompoundAssignment, target.Type, syntax)
    {
        public DSharpBoundExpression Target { get; } = target;
        public DSharpBinaryOperator Operator { get; } = @operator;
        public DSharpBoundExpression Value { get; } = value;
        public DSharpMethodSymbol? UserDefinedMethod { get; } = method;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Target, Value]);
    }

    public sealed class DSharpBoundIncrementExpression(DSharpBoundExpression target, bool isIncrement, bool isPostfix, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Increment, target.Type, syntax)
    {
        public DSharpBoundExpression Target { get; } = target;
        public bool IsIncrement { get; } = isIncrement;
        public bool IsPostfix { get; } = isPostfix;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Target]);
    }

    public sealed class DSharpBoundConversionExpression(DSharpBoundExpression operand, DSharpTypeSymbol type, DSharpConversion conversion, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Conversion, type, syntax)
    {
        public DSharpBoundExpression Operand { get; } = operand;
        public DSharpConversion Conversion { get; } = conversion;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundAsExpression(DSharpBoundExpression operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.As, type, syntax)
    {
        public DSharpBoundExpression Operand { get; } = operand;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundTypeCheckExpression(DSharpBoundExpression operand, DSharpTypeSymbol checkedType, bool isNegative, DSharpTypeSymbol type, DSharpSyntaxNode? syntax, DSharpLocalSymbol? local = null)
        : DSharpBoundExpression(DSharpBoundKind.TypeCheck, type, syntax)
    {
        public DSharpBoundExpression Operand { get; } = operand;
        public DSharpTypeSymbol CheckedType { get; } = checkedType;
        public bool IsNegative { get; } = isNegative;
        public DSharpLocalSymbol? Local { get; } = local;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundConditionalExpression(DSharpBoundExpression condition, DSharpBoundExpression whenTrue, DSharpBoundExpression whenFalse, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Conditional, type, syntax)
    {
        public DSharpBoundExpression Condition { get; } = condition;
        public DSharpBoundExpression WhenTrue { get; } = whenTrue;
        public DSharpBoundExpression WhenFalse { get; } = whenFalse;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Condition, WhenTrue, WhenFalse]);
    }

    public sealed class DSharpBoundNullCoalescingExpression(DSharpBoundExpression left, DSharpBoundExpression right, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.NullCoalescing, type, syntax)
    {
        public DSharpBoundExpression Left { get; } = left;
        public DSharpBoundExpression Right { get; } = right;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Left, Right]);
    }

    public sealed class DSharpBoundConditionalAccessExpression(DSharpBoundExpression target, DSharpBoundExpression whenNotNull, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.ConditionalAccess, type, syntax)
    {
        public DSharpBoundExpression Target { get; } = target;
        public DSharpBoundExpression WhenNotNull { get; } = whenNotNull;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Target, WhenNotNull]);
    }

    public sealed class DSharpBoundObjectCreationExpression(DSharpMethodSymbol? constructor,
        DSharpTypeSymbol type,
        ImmutableArray<DSharpBoundArgument> arguments,
        ImmutableArray<DSharpBoundAssignmentExpression> initializers,
        DSharpSyntaxNode? syntax) : DSharpBoundExpression(DSharpBoundKind.ObjectCreation, type, syntax)
    {
        public DSharpMethodSymbol? Constructor { get; } = constructor;
        public ImmutableArray<DSharpBoundArgument> Arguments { get; } = arguments;
        public ImmutableArray<DSharpBoundAssignmentExpression> Initializers { get; } = initializers;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([.. Arguments.Select(static a => a.Expression), .. Initializers]);
    }

    public sealed class DSharpBoundArrayCreationExpression(DSharpTypeSymbol type,
        DSharpTypeSymbol elementType,
        ImmutableArray<DSharpBoundExpression> sizes,
        ImmutableArray<DSharpBoundExpression> elements,
        bool isStackAlloc,
        DSharpSyntaxNode? syntax) : DSharpBoundExpression(DSharpBoundKind.ArrayCreation, type, syntax)
    {
        public DSharpTypeSymbol ElementType { get; } = elementType;
        public ImmutableArray<DSharpBoundExpression> Sizes { get; } = sizes;
        public ImmutableArray<DSharpBoundExpression> Elements { get; } = elements;
        public bool IsStackAlloc { get; } = isStackAlloc;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([.. Sizes, .. Elements]);
    }

    public sealed class DSharpBoundTypeOfExpression(DSharpTypeSymbol operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.TypeOf, type, syntax)
    {
        public DSharpTypeSymbol Operand { get; } = operand;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundSizeOfExpression(DSharpTypeSymbol operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.SizeOf, type, syntax)
    {
        public DSharpTypeSymbol Operand { get; } = operand;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundNameOfExpression(string name, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.NameOf, type, syntax)
    {
        public string Name { get; } = name;
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundThrowExpression(DSharpBoundExpression? operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Throw, type, syntax)
    {
        public DSharpBoundExpression? Operand { get; } = operand;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundAddressOfExpression(DSharpBoundExpression operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.AddressOf, type, syntax)
    {
        public DSharpBoundExpression Operand { get; } = operand;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }

    public sealed class DSharpBoundDereferenceExpression(DSharpBoundExpression operand, DSharpTypeSymbol type, DSharpSyntaxNode? syntax)
        : DSharpBoundExpression(DSharpBoundKind.Dereference, type, syntax)
    {
        public DSharpBoundExpression Operand { get; } = operand;
        public override bool IsWritable => true;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Operand]);
    }
}
