using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    public static class DSharpFlowAnalysis
    {
        public static ImmutableArray<DSharpDiagnosticMessage> Analyze(DSharpBoundMethodBody body)
        {
            var analyzer = new Analyzer(body.Method);
            var assigned = new HashSet<DSharpLocalSymbol>();
            foreach (var param in body.Method.Parameters)
            {
                // parameters are always assigned
            }
            VisitStatement(body.Body, assigned, analyzer);
            var returnType = body.Method.ReturnType;
            if (!body.IsIterator && returnType != null && returnType.SpecialType != DSharpSpecialType.System_Void &&
                !AlwaysTerminates(body.Body))
            {
                analyzer.Add(DSharpDiagnostics.Binder.NotAllPathsReturn(body.Method.Name, body.Body.Span));
            }
            return [.. analyzer.Diagnostics];
        }

        public static bool AlwaysTerminates(DSharpBoundStatement statement) => statement switch
        {
            DSharpBoundReturnStatement or DSharpBoundThrowStatement => true,
            DSharpBoundBlockStatement block => block.Statements.Any(AlwaysTerminates),
            DSharpBoundIfStatement ifNode => ifNode.Otherwise != null && AlwaysTerminates(ifNode.Then) && AlwaysTerminates(ifNode.Otherwise),
            DSharpBoundTryStatement tryNode => AlwaysTerminates(tryNode.Body) ||
                tryNode.FinallyBody != null && AlwaysTerminates(tryNode.FinallyBody),
            DSharpBoundSwitchStatement switchNode => switchNode.Sections.Any(static s => s.Labels.Contains(null)) &&
                switchNode.Sections.All(static s => AlwaysTerminates(s.Body)),
            DSharpBoundUsingStatement usingNode => usingNode.Body != null && AlwaysTerminates(usingNode.Body),
            DSharpBoundLockStatement lockNode => AlwaysTerminates(lockNode.Body),
            DSharpBoundWhileStatement whileNode => IsTrueConstant(whileNode.Condition) && AlwaysTerminates(whileNode.Body),
            _ => false
        };

        private static bool IsTrueConstant(DSharpBoundExpression expression) =>
            expression is DSharpBoundLiteralExpression { Value: { Type: DSharpLiteralType.Bool } } literal && literal.Value.AsBool();

        private static void VisitStatement(DSharpBoundStatement statement, HashSet<DSharpLocalSymbol> assigned, Analyzer analyzer)
        {
            switch (statement)
            {
                case DSharpBoundBlockStatement block:
                    {
                        bool terminated = false;
                        bool unreachableReported = false;
                        foreach (var child in block.Statements)
                        {
                            if (terminated && !unreachableReported)
                            {
                                analyzer.Add(DSharpDiagnostics.Binder.UnreachableCode(child.Span));
                                unreachableReported = true;
                            }
                            VisitStatement(child, assigned, analyzer);
                            if (AlwaysTerminates(child))
                            {
                                terminated = true;
                                unreachableReported = false;
                            }
                        }
                        break;
                    }
                case DSharpBoundLocalDeclarationStatement declaration:
                    if (declaration.Initializer != null)
                    {
                        VisitExpression(declaration.Initializer, assigned, analyzer);
                    }
                    assigned.Add(declaration.Local);
                    break;
                case DSharpBoundExpressionStatement exprStmt:
                    VisitExpression(exprStmt.Expression, assigned, analyzer);
                    break;
                case DSharpBoundIfStatement ifNode:
                    {
                        VisitExpression(ifNode.Condition, assigned, analyzer);
                        var thenAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                        VisitStatement(ifNode.Then, thenAssigned, analyzer);
                        if (ifNode.Otherwise == null) break;
                        var elseAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                        VisitStatement(ifNode.Otherwise, elseAssigned, analyzer);
                        assigned.IntersectWith(thenAssigned);
                        assigned.IntersectWith(elseAssigned);
                        break;
                    }
                case DSharpBoundWhileStatement whileNode:
                    VisitExpression(whileNode.Condition, assigned, analyzer);
                    VisitStatement(whileNode.Body, new HashSet<DSharpLocalSymbol>(assigned), analyzer);
                    break;
                case DSharpBoundForStatement forNode:
                    {
                        foreach (var init in forNode.Initializers)
                        {
                            VisitStatement(init, assigned, analyzer);
                        }
                        if (forNode.Condition != null) VisitExpression(forNode.Condition, assigned, analyzer);
                        VisitStatement(forNode.Body, new HashSet<DSharpLocalSymbol>(assigned), analyzer);
                        foreach (var inc in forNode.Incrementors) VisitExpression(inc, assigned, analyzer);
                        break;
                    }
                case DSharpBoundForEachStatement forEach:
                    VisitExpression(forEach.Collection, assigned, analyzer);
                    assigned.Add(forEach.Local);
                    VisitStatement(forEach.Body, new HashSet<DSharpLocalSymbol>(assigned), analyzer);
                    break;
                case DSharpBoundTryStatement tryNode:
                    {
                        var tryAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                        VisitStatement(tryNode.Body, tryAssigned, analyzer);
                        var result = new HashSet<DSharpLocalSymbol>(tryAssigned);
                        foreach (var catchClause in tryNode.Catches)
                        {
                            var catchAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                            if (catchClause.Local != null) catchAssigned.Add(catchClause.Local);
                            VisitStatement(catchClause.Body, catchAssigned, analyzer);
                            result.IntersectWith(catchAssigned);
                        }
                        assigned.IntersectWith(result);
                        if (tryNode.FinallyBody != null) VisitStatement(tryNode.FinallyBody, assigned, analyzer);
                        break;
                    }
                case DSharpBoundUsingStatement usingNode:
                    if (usingNode.ResourceDeclaration != null) VisitStatement(usingNode.ResourceDeclaration, assigned, analyzer);
                    if (usingNode.ResourceExpression != null) VisitExpression(usingNode.ResourceExpression, assigned, analyzer);
                    if (usingNode.Body != null) VisitStatement(usingNode.Body, assigned, analyzer);
                    break;
                case DSharpBoundLockStatement lockNode:
                    VisitExpression(lockNode.Expression, assigned, analyzer);
                    VisitStatement(lockNode.Body, assigned, analyzer);
                    break;
                case DSharpBoundReturnStatement ret:
                    if (ret.Expression != null) VisitExpression(ret.Expression, assigned, analyzer);
                    break;
                case DSharpBoundThrowStatement throwStmt:
                    if (throwStmt.Expression != null) VisitExpression(throwStmt.Expression, assigned, analyzer);
                    break;
                case DSharpBoundYieldReturnStatement yieldRet:
                    VisitExpression(yieldRet.Expression, assigned, analyzer);
                    break;
                case DSharpBoundSwitchStatement switchNode:
                    {
                        VisitExpression(switchNode.Expression, assigned, analyzer);
                        HashSet<DSharpLocalSymbol>? merged = null;
                        foreach (var section in switchNode.Sections)
                        {
                            var sectionAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                            VisitStatement(section.Body, sectionAssigned, analyzer);
                            if (merged == null) merged = sectionAssigned;
                            else merged.IntersectWith(sectionAssigned);
                        }
                        if (merged != null) assigned.IntersectWith(merged);
                        break;
                    }
            }
        }

        private static void VisitExpression(DSharpBoundExpression expression, HashSet<DSharpLocalSymbol> assigned, Analyzer analyzer)
        {
            switch (expression)
            {
                case DSharpBoundLocalExpression local when !assigned.Contains(local.Local):
                    analyzer.Add(DSharpDiagnostics.Binder.UseOfUnassignedLocal(local.Local.Name, local.Span));
                    assigned.Add(local.Local);
                    break;
                case DSharpBoundAssignmentExpression assignment:
                    VisitExpression(assignment.Value, assigned, analyzer);
                    MarkAssigned(assignment.Target, assigned);
                    break;
                case DSharpBoundCompoundAssignmentExpression compound:
                    VisitExpression(compound.Target, assigned, analyzer);
                    VisitExpression(compound.Value, assigned, analyzer);
                    MarkAssigned(compound.Target, assigned);
                    break;
                case DSharpBoundIncrementExpression increment:
                    VisitExpression(increment.Target, assigned, analyzer);
                    MarkAssigned(increment.Target, assigned);
                    break;
                case DSharpBoundCallExpression call:
                    if (call.Instance != null) VisitExpression(call.Instance, assigned, analyzer);
                    foreach (var argument in call.Arguments)
                    {
                        VisitExpression(argument.Expression, assigned, analyzer);
                        if (argument.RefKind == DSharpRefKind.Out) MarkAssigned(argument.Expression, assigned);
                    }
                    break;
                case DSharpBoundLogicalExpression logical:
                    VisitExpression(logical.Left, assigned, analyzer);
                    VisitExpression(logical.Right, new HashSet<DSharpLocalSymbol>(assigned), analyzer);
                    break;
                case DSharpBoundConditionalExpression conditional:
                    {
                        VisitExpression(conditional.Condition, assigned, analyzer);
                        var trueAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                        var falseAssigned = new HashSet<DSharpLocalSymbol>(assigned);
                        VisitExpression(conditional.WhenTrue, trueAssigned, analyzer);
                        VisitExpression(conditional.WhenFalse, falseAssigned, analyzer);
                        assigned.IntersectWith(trueAssigned);
                        assigned.IntersectWith(falseAssigned);
                        break;
                    }
                case DSharpBoundTypeCheckExpression typeCheck when typeCheck.Local != null:
                    VisitExpression(typeCheck.Operand, assigned, analyzer);
                    assigned.Add(typeCheck.Local);
                    break;
                default:
                    foreach (var child in expression.ChildNodes.OfType<DSharpBoundExpression>())
                    {
                        VisitExpression(child, assigned, analyzer);
                    }
                    break;
            }
        }

        private static void MarkAssigned(DSharpBoundExpression target, HashSet<DSharpLocalSymbol> assigned)
        {
            if (target is DSharpBoundLocalExpression local)
            {
                assigned.Add(local.Local);
            }
        }

        private sealed class Analyzer(DSharpMethodSymbol method)
        {
            public List<DSharpDiagnosticMessage> Diagnostics { get; } = [];
            public void Add(DSharpDiagnosticMessage diagnostic) => Diagnostics.Add(diagnostic);
        }
    }
}
