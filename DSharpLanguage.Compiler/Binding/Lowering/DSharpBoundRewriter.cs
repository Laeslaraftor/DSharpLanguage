using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding.Lowering
{
    /// <summary>
    /// Immutable rewriter over bound tree. Returns same instance when nothing changed
    /// </summary>
    public class DSharpBoundRewriter
    {
        #region Entry
        public DSharpBoundNode Visit(DSharpBoundNode? node)
        {
            if (node == null)
            {
                return null!;
            }
            return node switch
            {
                DSharpBoundExpression expression => VisitExpression(expression),
                DSharpBoundStatement statement => VisitStatement(statement),
                _ => node
            };
        }

        public DSharpBoundExpression VisitExpression(DSharpBoundExpression expression) => expression switch
        {
            DSharpBoundErrorExpression e => VisitErrorExpression(e),
            DSharpBoundLiteralExpression e => VisitLiteralExpression(e),
            DSharpBoundLocalExpression e => VisitLocalExpression(e),
            DSharpBoundParameterExpression e => VisitParameterExpression(e),
            DSharpBoundFieldExpression e => VisitFieldExpression(e),
            DSharpBoundPropertyExpression e => VisitPropertyExpression(e),
            DSharpBoundEventExpression e => VisitEventExpression(e),
            DSharpBoundThisExpression e => VisitThisExpression(e),
            DSharpBoundBaseExpression e => VisitBaseExpression(e),
            DSharpBoundMethodGroupExpression e => VisitMethodGroupExpression(e),
            DSharpBoundDelegateCreationExpression e => VisitDelegateCreationExpression(e),
            DSharpBoundCallExpression e => VisitCallExpression(e),
            DSharpBoundIndexExpression e => VisitIndexExpression(e),
            DSharpBoundUnaryExpression e => VisitUnaryExpression(e),
            DSharpBoundBinaryExpression e => VisitBinaryExpression(e),
            DSharpBoundLogicalExpression e => VisitLogicalExpression(e),
            DSharpBoundAssignmentExpression e => VisitAssignmentExpression(e),
            DSharpBoundCompoundAssignmentExpression e => VisitCompoundAssignmentExpression(e),
            DSharpBoundIncrementExpression e => VisitIncrementExpression(e),
            DSharpBoundConversionExpression e => VisitConversionExpression(e),
            DSharpBoundAsExpression e => VisitAsExpression(e),
            DSharpBoundTypeCheckExpression e => VisitTypeCheckExpression(e),
            DSharpBoundConditionalExpression e => VisitConditionalExpression(e),
            DSharpBoundNullCoalescingExpression e => VisitNullCoalescingExpression(e),
            DSharpBoundConditionalAccessExpression e => VisitConditionalAccessExpression(e),
            DSharpBoundObjectCreationExpression e => VisitObjectCreationExpression(e),
            DSharpBoundArrayCreationExpression e => VisitArrayCreationExpression(e),
            DSharpBoundTypeOfExpression e => VisitTypeOfExpression(e),
            DSharpBoundSizeOfExpression e => VisitSizeOfExpression(e),
            DSharpBoundNameOfExpression e => VisitNameOfExpression(e),
            DSharpBoundThrowExpression e => VisitThrowExpression(e),
            DSharpBoundAddressOfExpression e => VisitAddressOfExpression(e),
            DSharpBoundDereferenceExpression e => VisitDereferenceExpression(e),
            _ => expression
        };

        public DSharpBoundStatement VisitStatement(DSharpBoundStatement statement) => statement switch
        {
            DSharpBoundErrorStatement s => VisitErrorStatement(s),
            DSharpBoundBlockStatement s => VisitBlockStatement(s),
            DSharpBoundLocalDeclarationStatement s => VisitLocalDeclarationStatement(s),
            DSharpBoundExpressionStatement s => VisitExpressionStatement(s),
            DSharpBoundIfStatement s => VisitIfStatement(s),
            DSharpBoundWhileStatement s => VisitWhileStatement(s),
            DSharpBoundForStatement s => VisitForStatement(s),
            DSharpBoundForEachStatement s => VisitForEachStatement(s),
            DSharpBoundTryStatement s => VisitTryStatement(s),
            DSharpBoundLockStatement s => VisitLockStatement(s),
            DSharpBoundUsingStatement s => VisitUsingStatement(s),
            DSharpBoundReturnStatement s => VisitReturnStatement(s),
            DSharpBoundYieldReturnStatement s => VisitYieldReturnStatement(s),
            DSharpBoundYieldBreakStatement s => VisitYieldBreakStatement(s),
            DSharpBoundBreakStatement s => VisitBreakStatement(s),
            DSharpBoundContinueStatement s => VisitContinueStatement(s),
            DSharpBoundThrowStatement s => VisitThrowStatement(s),
            DSharpBoundSwitchStatement s => VisitSwitchStatement(s),
            DSharpBoundLocalFunctionStatement s => VisitLocalFunctionStatement(s),
            _ => statement
        };
        #endregion

        #region Helpers
        protected ImmutableArray<DSharpBoundStatement> VisitStatements(ImmutableArray<DSharpBoundStatement> statements, out bool changed)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpBoundStatement>(statements.Length);
            changed = false;
            foreach (var statement in statements)
            {
                var visited = (DSharpBoundStatement)VisitStatement(statement);
                builder.Add(visited);
                changed |= !ReferenceEquals(visited, statement);
            }
            return builder.ToImmutable();
        }

        protected ImmutableArray<DSharpBoundArgument> VisitArguments(ImmutableArray<DSharpBoundArgument> arguments, out bool changed)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpBoundArgument>(arguments.Length);
            changed = false;
            foreach (var argument in arguments)
            {
                var visited = (DSharpBoundExpression)VisitExpression(argument.Expression);
                builder.Add(argument with { Expression = visited });
                changed |= !ReferenceEquals(visited, argument.Expression);
            }
            return builder.ToImmutable();
        }

        protected DSharpBoundExpression? VisitOptionalExpression(DSharpBoundExpression? expression, out bool changed)
        {
            changed = false;
            if (expression == null)
            {
                return null;
            }
            var visited = (DSharpBoundExpression)VisitExpression(expression);
            changed = !ReferenceEquals(visited, expression);
            return visited;
        }
        #endregion

        #region Expressions
        protected virtual DSharpBoundExpression VisitErrorExpression(DSharpBoundErrorExpression e) => e;
        protected virtual DSharpBoundExpression VisitLiteralExpression(DSharpBoundLiteralExpression e) => e;
        protected virtual DSharpBoundExpression VisitLocalExpression(DSharpBoundLocalExpression e) => e;
        protected virtual DSharpBoundExpression VisitParameterExpression(DSharpBoundParameterExpression e) => e;
        protected virtual DSharpBoundExpression VisitThisExpression(DSharpBoundThisExpression e) => e;
        protected virtual DSharpBoundExpression VisitBaseExpression(DSharpBoundBaseExpression e) => e;
        protected virtual DSharpBoundExpression VisitTypeOfExpression(DSharpBoundTypeOfExpression e) => e;
        protected virtual DSharpBoundExpression VisitSizeOfExpression(DSharpBoundSizeOfExpression e) => e;
        protected virtual DSharpBoundExpression VisitNameOfExpression(DSharpBoundNameOfExpression e) => e;
        protected virtual DSharpBoundExpression VisitMethodGroupExpression(DSharpBoundMethodGroupExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var changed);
            return changed ? new(instance, e.Methods, e.Type, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitDelegateCreationExpression(DSharpBoundDelegateCreationExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var changed);
            return changed ? new(e.Method, instance, e.Type, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitFieldExpression(DSharpBoundFieldExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var changed);
            return changed ? new(instance, e.Field, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitPropertyExpression(DSharpBoundPropertyExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var changed);
            return changed ? new(instance, e.Property, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitEventExpression(DSharpBoundEventExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var changed);
            return changed ? new(instance, e.Event, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitCallExpression(DSharpBoundCallExpression e)
        {
            var instance = VisitOptionalExpression(e.Instance, out var instanceChanged);
            var arguments = VisitArguments(e.Arguments, out var argsChanged);
            return instanceChanged || argsChanged ? new(e.Method, instance, arguments, e.Type, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitIndexExpression(DSharpBoundIndexExpression e)
        {
            var instance = (DSharpBoundExpression)VisitExpression(e.Instance);
            var arguments = VisitArguments(e.Arguments, out var argsChanged);
            var changed = !ReferenceEquals(instance, e.Instance) || argsChanged;
            return changed ? new(instance, e.Indexer, arguments, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitUnaryExpression(DSharpBoundUnaryExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(e.Operator, operand, e.Type, e.Syntax, e.UserDefinedMethod);
        }
        protected virtual DSharpBoundExpression VisitBinaryExpression(DSharpBoundBinaryExpression e)
        {
            var left = (DSharpBoundExpression)VisitExpression(e.Left);
            var right = (DSharpBoundExpression)VisitExpression(e.Right);
            return ReferenceEquals(left, e.Left) && ReferenceEquals(right, e.Right)
                ? e : new(e.Operator, left, right, e.Type, e.Syntax, e.UserDefinedMethod);
        }
        protected virtual DSharpBoundExpression VisitLogicalExpression(DSharpBoundLogicalExpression e)
        {
            var left = (DSharpBoundExpression)VisitExpression(e.Left);
            var right = (DSharpBoundExpression)VisitExpression(e.Right);
            return ReferenceEquals(left, e.Left) && ReferenceEquals(right, e.Right)
                ? e : new(e.Operator, left, right, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitAssignmentExpression(DSharpBoundAssignmentExpression e)
        {
            var target = (DSharpBoundExpression)VisitExpression(e.Target);
            var value = (DSharpBoundExpression)VisitExpression(e.Value);
            return ReferenceEquals(target, e.Target) && ReferenceEquals(value, e.Value)
                ? e : new(target, value, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitCompoundAssignmentExpression(DSharpBoundCompoundAssignmentExpression e)
        {
            var target = (DSharpBoundExpression)VisitExpression(e.Target);
            var value = (DSharpBoundExpression)VisitExpression(e.Value);
            return ReferenceEquals(target, e.Target) && ReferenceEquals(value, e.Value)
                ? e : new(target, e.Operator, value, e.Syntax, e.UserDefinedMethod);
        }
        protected virtual DSharpBoundExpression VisitIncrementExpression(DSharpBoundIncrementExpression e)
        {
            var target = (DSharpBoundExpression)VisitExpression(e.Target);
            return ReferenceEquals(target, e.Target) ? e : new(target, e.IsIncrement, e.IsPostfix, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitConversionExpression(DSharpBoundConversionExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(operand, e.Type, e.Conversion, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitAsExpression(DSharpBoundAsExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(operand, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitTypeCheckExpression(DSharpBoundTypeCheckExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(operand, e.CheckedType, e.IsNegative, e.Type, e.Syntax, e.Local);
        }
        protected virtual DSharpBoundExpression VisitConditionalExpression(DSharpBoundConditionalExpression e)
        {
            var condition = (DSharpBoundExpression)VisitExpression(e.Condition);
            var whenTrue = (DSharpBoundExpression)VisitExpression(e.WhenTrue);
            var whenFalse = (DSharpBoundExpression)VisitExpression(e.WhenFalse);
            return ReferenceEquals(condition, e.Condition) && ReferenceEquals(whenTrue, e.WhenTrue) && ReferenceEquals(whenFalse, e.WhenFalse)
                ? e : new(condition, whenTrue, whenFalse, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitNullCoalescingExpression(DSharpBoundNullCoalescingExpression e)
        {
            var left = (DSharpBoundExpression)VisitExpression(e.Left);
            var right = (DSharpBoundExpression)VisitExpression(e.Right);
            return ReferenceEquals(left, e.Left) && ReferenceEquals(right, e.Right)
                ? e : new(left, right, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitConditionalAccessExpression(DSharpBoundConditionalAccessExpression e)
        {
            var target = (DSharpBoundExpression)VisitExpression(e.Target);
            var whenNotNull = (DSharpBoundExpression)VisitExpression(e.WhenNotNull);
            return ReferenceEquals(target, e.Target) && ReferenceEquals(whenNotNull, e.WhenNotNull)
                ? e : new(target, whenNotNull, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitObjectCreationExpression(DSharpBoundObjectCreationExpression e)
        {
            var arguments = VisitArguments(e.Arguments, out var argsChanged);
            var initializers = ImmutableArray.CreateBuilder<DSharpBoundAssignmentExpression>(e.Initializers.Length);
            var initChanged = false;
            foreach (var initializer in e.Initializers)
            {
                var visited = (DSharpBoundAssignmentExpression)VisitAssignmentExpression(initializer);
                initializers.Add(visited);
                initChanged |= !ReferenceEquals(visited, initializer);
            }
            return argsChanged || initChanged
                ? new(e.Constructor, e.Type, arguments, initializers.ToImmutable(), e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitArrayCreationExpression(DSharpBoundArrayCreationExpression e)
        {
            var sizes = ImmutableArray.CreateBuilder<DSharpBoundExpression>(e.Sizes.Length);
            var sizesChanged = false;
            foreach (var size in e.Sizes)
            {
                var visited = (DSharpBoundExpression)VisitExpression(size);
                sizes.Add(visited);
                sizesChanged |= !ReferenceEquals(visited, size);
            }
            var elements = ImmutableArray.CreateBuilder<DSharpBoundExpression>(e.Elements.Length);
            var elementsChanged = false;
            foreach (var element in e.Elements)
            {
                var visited = (DSharpBoundExpression)VisitExpression(element);
                elements.Add(visited);
                elementsChanged |= !ReferenceEquals(visited, element);
            }
            return sizesChanged || elementsChanged
                ? new(e.Type, e.ElementType, sizes.ToImmutable(), elements.ToImmutable(), e.IsStackAlloc, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitThrowExpression(DSharpBoundThrowExpression e)
        {
            var operand = VisitOptionalExpression(e.Operand, out var changed);
            return changed ? new(operand, e.Type, e.Syntax) : e;
        }
        protected virtual DSharpBoundExpression VisitAddressOfExpression(DSharpBoundAddressOfExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(operand, e.Type, e.Syntax);
        }
        protected virtual DSharpBoundExpression VisitDereferenceExpression(DSharpBoundDereferenceExpression e)
        {
            var operand = (DSharpBoundExpression)VisitExpression(e.Operand);
            return ReferenceEquals(operand, e.Operand) ? e : new(operand, e.Type, e.Syntax);
        }
        #endregion

        #region Statements
        protected virtual DSharpBoundStatement VisitErrorStatement(DSharpBoundErrorStatement s) => s;
        protected virtual DSharpBoundStatement VisitYieldBreakStatement(DSharpBoundYieldBreakStatement s) => s;
        protected virtual DSharpBoundStatement VisitBreakStatement(DSharpBoundBreakStatement s) => s;
        protected virtual DSharpBoundStatement VisitContinueStatement(DSharpBoundContinueStatement s) => s;

        protected virtual DSharpBoundStatement VisitBlockStatement(DSharpBoundBlockStatement s)
        {
            var statements = VisitStatements(s.Statements, out var changed);
            return changed ? new(statements, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitLocalDeclarationStatement(DSharpBoundLocalDeclarationStatement s)
        {
            var initializer = VisitOptionalExpression(s.Initializer, out var changed);
            return changed ? new(s.Local, initializer, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitExpressionStatement(DSharpBoundExpressionStatement s)
        {
            var expression = (DSharpBoundExpression)VisitExpression(s.Expression);
            return ReferenceEquals(expression, s.Expression) ? s : new(expression, s.Syntax);
        }
        protected virtual DSharpBoundStatement VisitIfStatement(DSharpBoundIfStatement s)
        {
            var condition = (DSharpBoundExpression)VisitExpression(s.Condition);
            var then = (DSharpBoundStatement)VisitStatement(s.Then);
            var otherwise = s.Otherwise == null ? null : (DSharpBoundStatement)VisitStatement(s.Otherwise);
            var changed = !ReferenceEquals(condition, s.Condition) ||
                          !ReferenceEquals(then, s.Then) ||
                          !ReferenceEquals(otherwise, s.Otherwise);
            return changed ? new(condition, then, otherwise, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitWhileStatement(DSharpBoundWhileStatement s)
        {
            var condition = (DSharpBoundExpression)VisitExpression(s.Condition);
            var body = (DSharpBoundStatement)VisitStatement(s.Body);
            return ReferenceEquals(condition, s.Condition) && ReferenceEquals(body, s.Body)
                ? s : new(condition, body, s.IsDoWhile, s.Syntax);
        }
        protected virtual DSharpBoundStatement VisitForStatement(DSharpBoundForStatement s)
        {
            var initializers = VisitStatements(s.Initializers, out var initChanged);
            var condition = VisitOptionalExpression(s.Condition, out var condChanged);
            var incrementors = ImmutableArray.CreateBuilder<DSharpBoundExpression>(s.Incrementors.Length);
            var incChanged = false;
            foreach (var incrementor in s.Incrementors)
            {
                var visited = (DSharpBoundExpression)VisitExpression(incrementor);
                incrementors.Add(visited);
                incChanged |= !ReferenceEquals(visited, incrementor);
            }
            var body = (DSharpBoundStatement)VisitStatement(s.Body);
            var changed = initChanged || condChanged || incChanged || !ReferenceEquals(body, s.Body);
            return changed ? new(initializers, condition, incrementors.ToImmutable(), body, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitForEachStatement(DSharpBoundForEachStatement s)
        {
            var collection = (DSharpBoundExpression)VisitExpression(s.Collection);
            var body = (DSharpBoundStatement)VisitStatement(s.Body);
            return ReferenceEquals(collection, s.Collection) && ReferenceEquals(body, s.Body)
                ? s : new(s.Local, collection, body, s.Syntax);
        }
        protected virtual DSharpBoundStatement VisitTryStatement(DSharpBoundTryStatement s)
        {
            var body = (DSharpBoundBlockStatement)VisitBlockStatement(s.Body);
            var catches = ImmutableArray.CreateBuilder<DSharpBoundCatchClause>(s.Catches.Length);
            var catchesChanged = false;
            foreach (var catchClause in s.Catches)
            {
                var catchBody = (DSharpBoundBlockStatement)VisitBlockStatement(catchClause.Body);
                var visited = ReferenceEquals(catchBody, catchClause.Body)
                    ? catchClause : new(catchClause.ExceptionType, catchClause.Local, catchBody, catchClause.Syntax);
                catches.Add(visited);
                catchesChanged |= !ReferenceEquals(visited, catchClause);
            }
            var finallyBody = s.FinallyBody == null ? null : (DSharpBoundBlockStatement)VisitBlockStatement(s.FinallyBody);
            var changed = !ReferenceEquals(body, s.Body) || catchesChanged || !ReferenceEquals(finallyBody, s.FinallyBody);
            return changed ? new(body, catches.ToImmutable(), finallyBody, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitLockStatement(DSharpBoundLockStatement s)
        {
            var expression = (DSharpBoundExpression)VisitExpression(s.Expression);
            var body = (DSharpBoundStatement)VisitStatement(s.Body);
            return ReferenceEquals(expression, s.Expression) && ReferenceEquals(body, s.Body)
                ? s : new(expression, body, s.Syntax);
        }
        protected virtual DSharpBoundStatement VisitUsingStatement(DSharpBoundUsingStatement s)
        {
            var declaration = s.ResourceDeclaration == null ? null : (DSharpBoundStatement)VisitStatement(s.ResourceDeclaration);
            var expression = VisitOptionalExpression(s.ResourceExpression, out var exprChanged);
            var body = s.Body == null ? null : (DSharpBoundStatement)VisitStatement(s.Body);
            var changed = !ReferenceEquals(declaration, s.ResourceDeclaration) || exprChanged || !ReferenceEquals(body, s.Body);
            return changed ? new(declaration, expression, body, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitReturnStatement(DSharpBoundReturnStatement s)
        {
            var expression = VisitOptionalExpression(s.Expression, out var changed);
            return changed ? new(expression, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitYieldReturnStatement(DSharpBoundYieldReturnStatement s)
        {
            var expression = (DSharpBoundExpression)VisitExpression(s.Expression);
            return ReferenceEquals(expression, s.Expression) ? s : new(expression, s.Syntax);
        }
        protected virtual DSharpBoundStatement VisitThrowStatement(DSharpBoundThrowStatement s)
        {
            var expression = VisitOptionalExpression(s.Expression, out var changed);
            return changed ? new(expression, s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitSwitchStatement(DSharpBoundSwitchStatement s)
        {
            var expression = (DSharpBoundExpression)VisitExpression(s.Expression);
            var sections = ImmutableArray.CreateBuilder<DSharpBoundSwitchSection>(s.Sections.Length);
            var sectionsChanged = false;
            foreach (var section in s.Sections)
            {
                var labels = ImmutableArray.CreateBuilder<DSharpBoundExpression?>(section.Labels.Length);
                var labelsChanged = false;
                foreach (var label in section.Labels)
                {
                    var visited = label == null ? null : (DSharpBoundExpression)VisitExpression(label);
                    labels.Add(visited);
                    labelsChanged |= !ReferenceEquals(visited, label);
                }
                var body = (DSharpBoundBlockStatement)VisitBlockStatement(section.Body);
                var visitedSection = labelsChanged || !ReferenceEquals(body, section.Body)
                    ? new(labels.ToImmutable(), body, section.Syntax) : section;
                sections.Add(visitedSection);
                sectionsChanged |= !ReferenceEquals(visitedSection, section);
            }
            return !ReferenceEquals(expression, s.Expression) || sectionsChanged
                ? new(expression, sections.ToImmutable(), s.Syntax) : s;
        }
        protected virtual DSharpBoundStatement VisitLocalFunctionStatement(DSharpBoundLocalFunctionStatement s) => s;
        #endregion
    }
}
