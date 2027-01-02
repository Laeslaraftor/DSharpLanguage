using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    public sealed class DSharpBoundErrorStatement(DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.ErrorStatement, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundBlockStatement(ImmutableArray<DSharpBoundStatement> statements, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.Block, syntax)
    {
        public ImmutableArray<DSharpBoundStatement> Statements { get; } = statements;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children(Statements);
    }

    public sealed class DSharpBoundLocalDeclarationStatement(DSharpLocalSymbol local, DSharpBoundExpression? initializer, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.LocalDeclaration, syntax)
    {
        public DSharpLocalSymbol Local { get; } = local;
        public DSharpBoundExpression? Initializer { get; } = initializer;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Initializer]);
    }

    public sealed class DSharpBoundExpressionStatement(DSharpBoundExpression expression, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.ExpressionStatement, syntax)
    {
        public DSharpBoundExpression Expression { get; } = expression;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression]);
    }

    public sealed class DSharpBoundIfStatement(DSharpBoundExpression condition, DSharpBoundStatement then, DSharpBoundStatement? otherwise, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.If, syntax)
    {
        public DSharpBoundExpression Condition { get; } = condition;
        public DSharpBoundStatement Then { get; } = then;
        public DSharpBoundStatement? Otherwise { get; } = otherwise;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Condition, Then, Otherwise]);
    }

    public sealed class DSharpBoundWhileStatement(DSharpBoundExpression condition, DSharpBoundStatement body, bool isDoWhile, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.While, syntax)
    {
        public DSharpBoundExpression Condition { get; } = condition;
        public DSharpBoundStatement Body { get; } = body;
        public bool IsDoWhile { get; } = isDoWhile;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Condition, Body]);
    }

    public sealed class DSharpBoundForStatement(ImmutableArray<DSharpBoundStatement> initializers,
        DSharpBoundExpression? condition,
        ImmutableArray<DSharpBoundExpression> incrementors,
        DSharpBoundStatement body,
        DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.For, syntax)
    {
        public ImmutableArray<DSharpBoundStatement> Initializers { get; } = initializers;
        public DSharpBoundExpression? Condition { get; } = condition;
        public ImmutableArray<DSharpBoundExpression> Incrementors { get; } = incrementors;
        public DSharpBoundStatement Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([.. Initializers, Condition, .. Incrementors, Body]);
    }

    public sealed class DSharpBoundForEachStatement(DSharpLocalSymbol local, DSharpBoundExpression collection, DSharpBoundStatement body, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.ForEach, syntax)
    {
        public DSharpLocalSymbol Local { get; } = local;
        public DSharpBoundExpression Collection { get; } = collection;
        public DSharpBoundStatement Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Collection, Body]);
    }

    public sealed class DSharpBoundCatchClause(DSharpTypeSymbol? exceptionType, DSharpLocalSymbol? local, DSharpBoundBlockStatement body, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.CatchClause, syntax)
    {
        public DSharpTypeSymbol? ExceptionType { get; } = exceptionType;
        public DSharpLocalSymbol? Local { get; } = local;
        public DSharpBoundBlockStatement Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Body]);
    }

    public sealed class DSharpBoundTryStatement(DSharpBoundBlockStatement body,
        ImmutableArray<DSharpBoundCatchClause> catches,
        DSharpBoundBlockStatement? finallyBody,
        DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.Try, syntax)
    {
        public DSharpBoundBlockStatement Body { get; } = body;
        public ImmutableArray<DSharpBoundCatchClause> Catches { get; } = catches;
        public DSharpBoundBlockStatement? FinallyBody { get; } = finallyBody;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Body, .. Catches, FinallyBody]);
    }

    public sealed class DSharpBoundLockStatement(DSharpBoundExpression expression, DSharpBoundStatement body, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.Lock, syntax)
    {
        public DSharpBoundExpression Expression { get; } = expression;
        public DSharpBoundStatement Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression, Body]);
    }

    public sealed class DSharpBoundUsingStatement(DSharpBoundStatement? resourceDeclaration,
        DSharpBoundExpression? resourceExpression,
        DSharpBoundStatement? body,
        DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.Using, syntax)
    {
        public DSharpBoundStatement? ResourceDeclaration { get; } = resourceDeclaration;
        public DSharpBoundExpression? ResourceExpression { get; } = resourceExpression;
        public DSharpBoundStatement? Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([ResourceDeclaration, ResourceExpression, Body]);
    }

    public sealed class DSharpBoundReturnStatement(DSharpBoundExpression? expression, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.Return, syntax)
    {
        public DSharpBoundExpression? Expression { get; } = expression;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression]);
    }

    public sealed class DSharpBoundYieldReturnStatement(DSharpBoundExpression expression, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.YieldReturn, syntax)
    {
        public DSharpBoundExpression Expression { get; } = expression;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression]);
    }

    public sealed class DSharpBoundYieldBreakStatement(DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.YieldBreak, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundBreakStatement(DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.Break, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundContinueStatement(DSharpSyntaxNode? syntax) : DSharpBoundStatement(DSharpBoundKind.Continue, syntax)
    {
        public override IEnumerable<DSharpBoundNode> ChildNodes => [];
    }

    public sealed class DSharpBoundThrowStatement(DSharpBoundExpression? expression, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.ThrowStatement, syntax)
    {
        public DSharpBoundExpression? Expression { get; } = expression;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression]);
    }

    public sealed class DSharpBoundSwitchSection(ImmutableArray<DSharpBoundExpression?> labels, DSharpBoundBlockStatement body, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.SwitchSection, syntax)
    {
        public ImmutableArray<DSharpBoundExpression?> Labels { get; } = labels;
        public DSharpBoundBlockStatement Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([.. Labels.Where(static l => l != null)!, Body]);
    }

    public sealed class DSharpBoundSwitchStatement(DSharpBoundExpression expression, ImmutableArray<DSharpBoundSwitchSection> sections, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.Switch, syntax)
    {
        public DSharpBoundExpression Expression { get; } = expression;
        public ImmutableArray<DSharpBoundSwitchSection> Sections { get; } = sections;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Expression, .. Sections]);
    }

    public sealed class DSharpBoundLocalFunctionStatement(DSharpMethodSymbol method, DSharpBoundMethodBody body, DSharpSyntaxNode? syntax)
        : DSharpBoundStatement(DSharpBoundKind.LocalFunction, syntax)
    {
        public DSharpMethodSymbol Method { get; } = method;
        public DSharpBoundMethodBody Body { get; } = body;
        public override IEnumerable<DSharpBoundNode> ChildNodes => Children([Body.Body]);
    }
}
