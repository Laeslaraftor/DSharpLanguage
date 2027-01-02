using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax.Nodes;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding.Lowering
{
    /// <summary>
    /// Lowers bound tree into explicit control flow.
    /// Transforms foreach/using/?./??/op=/++ into explicit forms with spilled temps.
    /// Lock is NOT transformed here — emitter handles it natively via Lock/Unlock bytecode instructions.
    /// </summary>
    public sealed class DSharpBoundLowerer : DSharpBoundRewriter
    {
        public DSharpBoundLowerer(DSharpCompilation compilation)
        {
            _compilation = compilation;
        }

        private readonly DSharpCompilation _compilation;
        private readonly List<DSharpBoundStatement> _pending = [];
        private readonly List<DSharpLocalSymbol> _createdTemps = [];
        private int _tempCounter;

        #region Entry
        /// <summary>
        /// Lower method body. All high-level constructs are transformed into explicit control flow.
        /// Synthesized temp locals are appended to body locals
        /// </summary>
        public DSharpBoundMethodBody Lower(DSharpBoundMethodBody body)
        {
            var lowered = VisitStatement(body.Body);
            if (_pending.Count > 0)
            {
                var builder = ImmutableArray.CreateBuilder<DSharpBoundStatement>(_pending.Count + 1);
                builder.AddRange(_pending);
                builder.Add(lowered);
                _pending.Clear();
                lowered = new DSharpBoundBlockStatement(builder.ToImmutable(), lowered.Syntax);
            }
            var loweredBlock = lowered is DSharpBoundBlockStatement block
                ? block
                : new DSharpBoundBlockStatement(ImmutableArray.Create(lowered), lowered.Syntax);
            var locals = new List<DSharpLocalSymbol>(body.Locals);
            locals.AddRange(_createdTemps);
            return new(body.Method, loweredBlock, locals) { IsIterator = body.IsIterator };
        }
        #endregion

        #region Statements
        protected override DSharpBoundStatement VisitBlockStatement(DSharpBoundBlockStatement s)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpBoundStatement>(s.Statements.Length);
            foreach (var statement in s.Statements)
            {
                FlushPending(builder);
                builder.Add(VisitStatement(statement));
            }
            FlushPending(builder);
            return new DSharpBoundBlockStatement(builder.ToImmutable(), s.Syntax);
        }

        protected override DSharpBoundStatement VisitForEachStatement(DSharpBoundForEachStatement s)
        {
            return LowerForEach(s);
        }

        protected override DSharpBoundStatement VisitUsingStatement(DSharpBoundUsingStatement s)
        {
            return LowerUsing(s);
        }

        protected override DSharpBoundStatement VisitLockStatement(DSharpBoundLockStatement s)
        {
            // Lock is emitted natively via Lock/Unlock bytecode instructions inside try/finally.
            // No transformation to Monitor.Enter/Exit calls.
            var expression = VisitExpression(s.Expression);
            var body = VisitStatement(s.Body);
            return new DSharpBoundLockStatement(expression, body, s.Syntax);
        }

        protected override DSharpBoundStatement VisitExpressionStatement(DSharpBoundExpressionStatement s)
        {
            var expression = VisitExpression(s.Expression);
            FlushPending(null);
            return new DSharpBoundExpressionStatement(expression, s.Syntax);
        }

        protected override DSharpBoundStatement VisitIfStatement(DSharpBoundIfStatement s)
        {
            var condition = VisitExpression(s.Condition);
            FlushPending(null);
            var then = VisitStatement(s.Then);
            var otherwise = s.Otherwise == null ? null : VisitStatement(s.Otherwise);
            return new DSharpBoundIfStatement(condition, then, otherwise, s.Syntax);
        }

        protected override DSharpBoundStatement VisitWhileStatement(DSharpBoundWhileStatement s)
        {
            var condition = VisitExpression(s.Condition);
            FlushPending(null);
            var body = VisitStatement(s.Body);
            return new DSharpBoundWhileStatement(condition, body, s.IsDoWhile, s.Syntax);
        }

        protected override DSharpBoundStatement VisitForStatement(DSharpBoundForStatement s)
        {
            var initializers = ImmutableArray.CreateBuilder<DSharpBoundStatement>(s.Initializers.Length);
            foreach (var initializer in s.Initializers)
            {
                initializers.Add(VisitStatement(initializer));
            }
            var condition = VisitOptionalExpression(s.Condition, out _);
            FlushPending(null);
            var incrementors = ImmutableArray.CreateBuilder<DSharpBoundExpression>(s.Incrementors.Length);
            foreach (var incrementor in s.Incrementors)
            {
                incrementors.Add(VisitExpression(incrementor));
            }
            var body = VisitStatement(s.Body);
            return new DSharpBoundForStatement(initializers.ToImmutable(), condition, incrementors.ToImmutable(), body, s.Syntax);
        }

        protected override DSharpBoundStatement VisitReturnStatement(DSharpBoundReturnStatement s)
        {
            var expression = VisitOptionalExpression(s.Expression, out _);
            FlushPending(null);
            return new DSharpBoundReturnStatement(expression, s.Syntax);
        }
        #endregion

        #region Expressions
        protected override DSharpBoundExpression VisitConditionalAccessExpression(DSharpBoundConditionalAccessExpression e)
        {
            return LowerConditionalAccess(e);
        }

        protected override DSharpBoundExpression VisitNullCoalescingExpression(DSharpBoundNullCoalescingExpression e)
        {
            return LowerNullCoalescing(e);
        }

        protected override DSharpBoundExpression VisitCompoundAssignmentExpression(DSharpBoundCompoundAssignmentExpression e)
        {
            return LowerCompoundAssignment(e);
        }

        protected override DSharpBoundExpression VisitIncrementExpression(DSharpBoundIncrementExpression e)
        {
            return LowerIncrement(e);
        }
        #endregion

        #region Foreach lowering
        /// <summary>
        /// foreach (var x in collection) body  ->
        /// var enumerator = collection.GetEnumerator();
        /// try {
        ///     enumerator.Reset();
        ///     while (enumerator.MoveNext()) {
        ///         var x = enumerator.Current;
        ///         body
        ///     }
        /// } finally {
        ///     var disposeTemp = enumerator as IDisposable;
        ///     if (disposeTemp != null) disposeTemp.Dispose();
        ///     enumerator = null;
        /// }
        /// Mirrors original CompileStatement for ForeachStatementNode:
        /// Reset is called first, then MoveNext loop, finally does (as IDisposable)?.Dispose() and nulls the variable
        /// </summary>
        private DSharpBoundStatement LowerForEach(DSharpBoundForEachStatement s)
        {
            var collection = VisitExpression(s.Collection);
            var body = VisitStatement(s.Body);

            var getEnumerator = FindMethod(collection.Type, "GetEnumerator");
            if (getEnumerator?.ReturnType is not DSharpNamedTypeSymbol enumeratorType)
            {
                return s;
            }
            var moveNext = FindMethod(enumeratorType, "MoveNext");
            var currentProperty = FindProperty(enumeratorType, "Current");
            var currentGetter = currentProperty?.GetMethod;
            if (moveNext == null || currentGetter == null)
            {
                return s;
            }

            var boolType = _compilation.GetTypeByMetadataName("System.Boolean")!;
            var voidType = _compilation.GetTypeByMetadataName("System.Void")!;

            // var enumerator = collection.GetEnumerator();
            var enumeratorLocal = CreateTemp(enumeratorType);
            var enumeratorExpression = new DSharpBoundLocalExpression(enumeratorLocal, s.Syntax);
            var getEnumeratorCall = new DSharpBoundCallExpression(getEnumerator, collection, [], enumeratorType, s.Syntax);
            var enumeratorDeclaration = new DSharpBoundLocalDeclarationStatement(enumeratorLocal, getEnumeratorCall, s.Syntax);

            // try body: enumerator.Reset(); while (enumerator.MoveNext()) { var x = enumerator.Current; body }
            var tryStatements = ImmutableArray.CreateBuilder<DSharpBoundStatement>();
            var resetMethod = FindMethod(enumeratorType, "Reset");
            if (resetMethod != null)
            {
                var resetCall = new DSharpBoundCallExpression(resetMethod, enumeratorExpression, [], voidType, s.Syntax);
                tryStatements.Add(new DSharpBoundExpressionStatement(resetCall, s.Syntax));
            }
            var moveNextCall = new DSharpBoundCallExpression(moveNext, enumeratorExpression, [], boolType, s.Syntax);
            var currentCall = new DSharpBoundCallExpression(currentGetter, enumeratorExpression, [], s.Local.Type, s.Syntax);
            var itemDeclaration = new DSharpBoundLocalDeclarationStatement(s.Local, currentCall, s.Syntax);
            var whileBody = new DSharpBoundBlockStatement(
                ImmutableArray.Create<DSharpBoundStatement>(itemDeclaration, body), s.Syntax);
            var whileStatement = new DSharpBoundWhileStatement(moveNextCall, whileBody, false, s.Syntax);
            tryStatements.Add(whileStatement);
            var tryBody = new DSharpBoundBlockStatement(tryStatements.ToImmutable(), s.Syntax);

            // finally: (enumerator as IDisposable)?.Dispose(); enumerator = null;
            var finallyStatements = ImmutableArray.CreateBuilder<DSharpBoundStatement>();
            var disposeStatement = CreateDisposeStatement(enumeratorExpression, s.Syntax);
            if (disposeStatement != null)
            {
                finallyStatements.Add(disposeStatement);
            }
            var nullLiteral = new DSharpBoundLiteralExpression(DSharpLiteralValue.Null, enumeratorType, s.Syntax);
            var assignNull = new DSharpBoundAssignmentExpression(enumeratorExpression, nullLiteral, s.Syntax);
            finallyStatements.Add(new DSharpBoundExpressionStatement(assignNull, s.Syntax));
            var finallyBody = new DSharpBoundBlockStatement(finallyStatements.ToImmutable(), s.Syntax);

            var tryStatement = new DSharpBoundTryStatement(tryBody, [], finallyBody, s.Syntax);
            return new DSharpBoundBlockStatement(
                ImmutableArray.Create<DSharpBoundStatement>(enumeratorDeclaration, tryStatement), s.Syntax);
        }
        #endregion

        #region Using lowering
        /// <summary>
        /// using (var x = e) body  ->  var x = e; try { body } finally { (x as IDisposable)?.Dispose(); }
        /// using (e) body          ->  var temp = e; try { body } finally { (temp as IDisposable)?.Dispose(); }
        /// Mirrors original CompileStatement for UsingVariableStatementNode
        /// </summary>
        private DSharpBoundStatement LowerUsing(DSharpBoundUsingStatement s)
        {
            var statements = ImmutableArray.CreateBuilder<DSharpBoundStatement>();
            DSharpBoundExpression? resourceExpression = null;

            if (s.ResourceDeclaration is DSharpBoundLocalDeclarationStatement localDeclaration)
            {
                statements.Add(VisitLocalDeclarationStatement(localDeclaration));
                resourceExpression = new DSharpBoundLocalExpression(localDeclaration.Local, s.Syntax);
            }
            else if (s.ResourceExpression != null)
            {
                var loweredExpression = VisitExpression(s.ResourceExpression);
                var resourceLocal = CreateTemp(loweredExpression.Type);
                statements.Add(new DSharpBoundLocalDeclarationStatement(resourceLocal, loweredExpression, s.Syntax));
                resourceExpression = new DSharpBoundLocalExpression(resourceLocal, s.Syntax);
            }

            var body = s.Body != null ? VisitStatement(s.Body) : new DSharpBoundBlockStatement([], s.Syntax);
            var tryBody = body is DSharpBoundBlockStatement block
                ? block
                : new DSharpBoundBlockStatement(ImmutableArray.Create(body), s.Syntax);

            var finallyStatements = ImmutableArray.CreateBuilder<DSharpBoundStatement>();
            if (resourceExpression != null)
            {
                var disposeStatement = CreateDisposeStatement(resourceExpression, s.Syntax);
                if (disposeStatement != null)
                {
                    finallyStatements.Add(disposeStatement);
                }
            }
            var finallyBody = new DSharpBoundBlockStatement(finallyStatements.ToImmutable(), s.Syntax);

            statements.Add(new DSharpBoundTryStatement(tryBody, [], finallyBody, s.Syntax));
            return new DSharpBoundBlockStatement(statements.ToImmutable(), s.Syntax);
        }
        #endregion

        #region Dispose
        /// <summary>
        /// Creates:
        ///     var disposeTemp = expression as IDisposable;
        ///     if (disposeTemp != null) disposeTemp.Dispose();
        /// Returns null when IDisposable.Dispose cannot be resolved
        /// </summary>
        private DSharpBoundStatement? CreateDisposeStatement(DSharpBoundExpression expression, DSharpSyntaxNode? syntax)
        {
            if (_compilation.GetTypeByMetadataName("System.IDisposable") is not DSharpNamedTypeSymbol disposableType)
            {
                return null;
            }
            var disposeMethod = disposableType.GetMethods("Dispose").FirstOrDefault();
            if (disposeMethod == null)
            {
                return null;
            }
            var voidType = _compilation.GetTypeByMetadataName("System.Void")!;
            var boolType = _compilation.GetTypeByMetadataName("System.Boolean")!;

            var disposeTemp = CreateTemp(disposableType);
            var disposeTempExpression = new DSharpBoundLocalExpression(disposeTemp, syntax);
            var asDisposable = new DSharpBoundAsExpression(expression, disposableType, syntax);
            var declaration = new DSharpBoundLocalDeclarationStatement(disposeTemp, asDisposable, syntax);

            var condition = new DSharpBoundBinaryExpression(
                DSharpBinaryOperator.LogicalNotEquals,
                disposeTempExpression,
                new DSharpBoundLiteralExpression(DSharpLiteralValue.Null, disposableType, syntax),
                boolType, syntax);
            var disposeCall = new DSharpBoundCallExpression(disposeMethod, disposeTempExpression, [], voidType, syntax);
            var disposeBody = new DSharpBoundExpressionStatement(disposeCall, syntax);
            var ifStatement = new DSharpBoundIfStatement(condition, disposeBody, null, syntax);

            return new DSharpBoundBlockStatement(
                ImmutableArray.Create<DSharpBoundStatement>(declaration, ifStatement), syntax);
        }
        #endregion

        #region Conditional access
        /// <summary>
        /// target?.member  ->  temp = target; temp != null ? temp.member : null
        /// </summary>
        private DSharpBoundExpression LowerConditionalAccess(DSharpBoundConditionalAccessExpression e)
        {
            var target = Spill(VisitExpression(e.Target));
            var whenNotNull = ReplaceExpression(VisitExpression(e.WhenNotNull), e.Target, target);
            var nullLiteral = new DSharpBoundLiteralExpression(DSharpLiteralValue.Null, e.Type, e.Syntax);
            var boolType = _compilation.GetTypeByMetadataName("System.Boolean")!;
            var condition = new DSharpBoundBinaryExpression(
                DSharpBinaryOperator.LogicalNotEquals,
                target,
                new DSharpBoundLiteralExpression(DSharpLiteralValue.Null, target.Type, e.Syntax),
                boolType, e.Syntax);
            return new DSharpBoundConditionalExpression(condition, whenNotNull, nullLiteral, e.Type, e.Syntax);
        }
        #endregion

        #region Null coalescing
        /// <summary>
        /// left ?? right  ->  temp = left; temp != null ? temp : right
        /// </summary>
        private DSharpBoundExpression LowerNullCoalescing(DSharpBoundNullCoalescingExpression e)
        {
            var left = Spill(VisitExpression(e.Left));
            var right = VisitExpression(e.Right);
            var boolType = _compilation.GetTypeByMetadataName("System.Boolean")!;
            var condition = new DSharpBoundBinaryExpression(
                DSharpBinaryOperator.LogicalNotEquals,
                left,
                new DSharpBoundLiteralExpression(DSharpLiteralValue.Null, left.Type, e.Syntax),
                boolType, e.Syntax);
            return new DSharpBoundConditionalExpression(condition, left, right, e.Type, e.Syntax);
        }
        #endregion

        #region Compound assignment
        /// <summary>
        /// target op= value  ->  target = target op value.
        /// Index targets are spilled to avoid double evaluation of instance and arguments
        /// </summary>
        private DSharpBoundExpression LowerCompoundAssignment(DSharpBoundCompoundAssignmentExpression e)
        {
            var value = VisitExpression(e.Value);
            DSharpBoundExpression readTarget;
            DSharpBoundExpression writeTarget;
            if (e.Target is DSharpBoundIndexExpression index)
            {
                var instance = Spill(VisitExpression(index.Instance));
                var arguments = ImmutableArray.CreateBuilder<DSharpBoundArgument>(index.Arguments.Length);
                foreach (var argument in index.Arguments)
                {
                    arguments.Add(new(Spill(VisitExpression(argument.Expression)), argument.RefKind, argument.OutLocal));
                }
                var spilledArguments = arguments.ToImmutable();
                readTarget = new DSharpBoundIndexExpression(instance, index.Indexer, spilledArguments, index.Syntax);
                writeTarget = new DSharpBoundIndexExpression(instance, index.Indexer, spilledArguments, index.Syntax);
            }
            else
            {
                readTarget = VisitExpression(e.Target);
                writeTarget = readTarget;
            }
            var binary = new DSharpBoundBinaryExpression(e.Operator, readTarget, value, e.Type, e.Syntax, e.UserDefinedMethod);
            return new DSharpBoundAssignmentExpression(writeTarget, binary, e.Syntax);
        }
        #endregion

        #region Increment
        /// <summary>
        /// target++ / ++target  ->  target = target + 1
        /// </summary>
        private DSharpBoundExpression LowerIncrement(DSharpBoundIncrementExpression e)
        {
            var target = VisitExpression(e.Target);
            var one = new DSharpBoundLiteralExpression(new DSharpLiteralValue(1), target.Type, e.Syntax);
            var @operator = e.IsIncrement ? DSharpBinaryOperator.Plus : DSharpBinaryOperator.Minus;
            var binary = new DSharpBoundBinaryExpression(@operator, target, one, target.Type, e.Syntax);
            return new DSharpBoundAssignmentExpression(target, binary, e.Syntax);
        }
        #endregion

        #region Member lookup
        /// <summary>
        /// Find method by name walking type, base types and all interfaces.
        /// Same traversal as original GetAllMembers for GetEnumerator/MoveNext/Reset/Dispose resolution
        /// </summary>
        private DSharpMethodSymbol? FindMethod(DSharpTypeSymbol type, string name)
        {
            HashSet<DSharpTypeSymbol> visited = [];
            var current = type;
            while (current != null && visited.Add(current))
            {
                if (current is DSharpNamedTypeSymbol named)
                {
                    var method = named.GetMethods(name).FirstOrDefault();
                    if (method != null)
                    {
                        return method;
                    }
                    foreach (var iface in named.AllInterfaces)
                    {
                        if (visited.Add(iface))
                        {
                            method = iface.GetMethods(name).FirstOrDefault();
                            if (method != null)
                            {
                                return method;
                            }
                        }
                    }
                    current = named.BaseType;
                }
                else
                {
                    break;
                }
            }
            return null;
        }

        /// <summary>
        /// Find property by name walking type, base types and all interfaces
        /// </summary>
        private DSharpPropertySymbol? FindProperty(DSharpTypeSymbol type, string name)
        {
            HashSet<DSharpTypeSymbol> visited = [];
            var current = type;
            while (current != null && visited.Add(current))
            {
                if (current is DSharpNamedTypeSymbol named)
                {
                    var property = named.GetProperty(name);
                    if (property != null)
                    {
                        return property;
                    }
                    foreach (var iface in named.AllInterfaces)
                    {
                        if (visited.Add(iface))
                        {
                            property = iface.GetProperty(name);
                            if (property != null)
                            {
                                return property;
                            }
                        }
                    }
                    current = named.BaseType;
                }
                else
                {
                    break;
                }
            }
            return null;
        }
        #endregion

        #region Spill and temps
        /// <summary>
        /// Spill expression into a synthesized temp local when it is not already trivial.
        /// Pending declaration is queued and flushed by VisitBlockStatement or FlushPending
        /// </summary>
        private DSharpBoundExpression Spill(DSharpBoundExpression expression)
        {
            if (expression is DSharpBoundLocalExpression or DSharpBoundParameterExpression or DSharpBoundLiteralExpression)
            {
                return expression;
            }
            var temp = CreateTemp(expression.Type);
            var tempExpression = new DSharpBoundLocalExpression(temp, expression.Syntax);
            _pending.Add(new DSharpBoundLocalDeclarationStatement(temp, expression, expression.Syntax));
            return tempExpression;
        }

        private DSharpLocalSymbol CreateTemp(DSharpTypeSymbol type)
        {
            var local = DSharpLocalSymbol.CreateSynthesized(_compilation.Assembly, $"<>__temp{_tempCounter++}", type);
            _createdTemps.Add(local);
            return local;
        }

        /// <summary>
        /// Flush pending spilled declarations.
        /// When builder is provided they are added to it, otherwise they stay pending for the enclosing block
        /// </summary>
        private void FlushPending(ImmutableArray<DSharpBoundStatement>.Builder? builder)
        {
            if (builder == null || _pending.Count == 0)
            {
                return;
            }
            builder.AddRange(_pending);
            _pending.Clear();
        }

        /// <summary>
        /// Replace all occurrences of source inside expression with replacement.
        /// Used by conditional access lowering to rewire WhenNotNull onto the spilled target
        /// </summary>
        private DSharpBoundExpression ReplaceExpression(DSharpBoundExpression expression,
            DSharpBoundExpression source,
            DSharpBoundExpression replacement)
        {
            var replacer = new ReplaceRewriter(source, replacement);
            return (DSharpBoundExpression)replacer.Visit(expression);
        }

        private sealed class ReplaceRewriter(DSharpBoundExpression source, DSharpBoundExpression replacement)
            : DSharpBoundRewriter
        {
            protected override DSharpBoundExpression VisitLocalExpression(DSharpBoundLocalExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitLocalExpression(e);
            protected override DSharpBoundExpression VisitFieldExpression(DSharpBoundFieldExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitFieldExpression(e);
            protected override DSharpBoundExpression VisitPropertyExpression(DSharpBoundPropertyExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitPropertyExpression(e);
            protected override DSharpBoundExpression VisitCallExpression(DSharpBoundCallExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitCallExpression(e);
            protected override DSharpBoundExpression VisitIndexExpression(DSharpBoundIndexExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitIndexExpression(e);
            protected override DSharpBoundExpression VisitDereferenceExpression(DSharpBoundDereferenceExpression e)
                => ReferenceEquals(e, source) ? replacement : base.VisitDereferenceExpression(e);
        }
        #endregion
    }
}
