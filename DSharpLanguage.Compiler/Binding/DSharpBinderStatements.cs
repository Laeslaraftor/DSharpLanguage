using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Compiler.Syntax;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace DSharpLanguage.Compiler.Binding
{
    internal abstract partial class DSharpBinder
    {
        #region Statements
        public DSharpBoundStatement BindStatement(DSharpStatementNode node)
        {
            switch (node)
            {
                case DSharpBlockNode block: return BindBlock(block);
                case DSharpEmptyStatementNode empty: return new DSharpBoundBlockStatement([], empty);
                case DSharpLocalDeclarationStatementNode decl: return BindLocalDeclaration(decl);
                case DSharpExpressionStatementNode expr: return new DSharpBoundExpressionStatement(Bind(expr.Expression), expr);
                case DSharpIfStatementNode ifNode: return BindIf(ifNode);
                case DSharpWhileStatementNode whileNode: return BindWhile(whileNode);
                case DSharpDoWhileStatementNode doNode: return BindDoWhile(doNode);
                case DSharpForStatementNode forNode: return BindFor(forNode);
                case DSharpForEachStatementNode forEach: return BindForEach(forEach);
                case DSharpTryStatementNode tryNode: return BindTry(tryNode);
                case DSharpLockStatementNode lockNode: return BindLock(lockNode);
                case DSharpUsingStatementNode usingNode: return BindUsing(usingNode);
                case DSharpReturnStatementNode ret: return BindReturn(ret);
                case DSharpYieldReturnStatementNode yieldRet: return BindYieldReturn(yieldRet);
                case DSharpYieldBreakStatementNode yieldBreak: return BindYieldBreak(yieldBreak);
                case DSharpBreakStatementNode breakNode: return BindBreak(breakNode);
                case DSharpContinueStatementNode contNode: return BindContinue(contNode);
                case DSharpThrowStatementNode throwNode: return BindThrow(throwNode);
                case DSharpSwitchStatementNode switchNode: return BindSwitch(switchNode);
                case DSharpUnsafeStatementNode unsafeNode: return BindUnsafe(unsafeNode);
                case DSharpLocalFunctionStatementNode localFunc: return BindLocalFunction(localFunc);
                default:
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.UnsupportedStatement(node.Kind, node.Span));
                    return new DSharpBoundErrorStatement(node);
            }
        }

        public DSharpBoundBlockStatement BindBlock(DSharpBlockNode node)
        {
            var builder = ImmutableArray.CreateBuilder<DSharpBoundStatement>(node.Statements.Count);
            foreach (var statement in node.Statements.Nodes)
            {
                builder.Add(BindStatement(statement));
            }
            return new(builder.ToImmutable(), node);
        }

        private DSharpBoundStatement BindLocalDeclaration(DSharpLocalDeclarationStatementNode node)
        {
            if (GetBinder(node) is not DSharpBlockBinder block)
            {
                return new DSharpBoundErrorStatement(node);
            }
            var declaration = node.Declaration;
            bool isVar = declaration.Type is DSharpNameTypeNode { IsVar: true };
            var declaredType = isVar ? null : BindType(declaration.Type);
            var statements = ImmutableArray.CreateBuilder<DSharpBoundStatement>(declaration.Declarators.Count);
            foreach (var declarator in declaration.Declarators.Nodes)
            {
                var initializer = declarator.Initializer == null ? null : Bind(declarator.Initializer);
                var type = declaredType ?? initializer?.Type ?? ErrorType;
                if (isVar && initializer == null)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.VarWithoutInitializer(declarator.Span));
                }
                if (initializer != null && !isVar && declaredType != null)
                {
                    initializer = Convert(initializer, declaredType);
                }
                var local = block.DeclareLocal(declarator.Name.ValueText, type, declarator);
                statements.Add(new DSharpBoundLocalDeclarationStatement(local, initializer, declarator));
            }
            return statements.Count == 1 ? statements[0] : new DSharpBoundBlockStatement(statements.ToImmutable(), node);
        }

        private DSharpBoundStatement BindIf(DSharpIfStatementNode node)
        {
            var condition = Convert(Bind(node.Condition), BooleanType);
            var then = BindStatement(node.Then);
            var otherwise = node.Otherwise == null ? null : BindStatement(node.Otherwise);
            return new DSharpBoundIfStatement(condition, then, otherwise, node);
        }

        private DSharpBoundStatement BindWhile(DSharpWhileStatementNode node)
        {
            State.LoopDepth++;
            var condition = Convert(Bind(node.Condition), BooleanType);
            var body = BindStatement(node.Body);
            State.LoopDepth--;
            return new DSharpBoundWhileStatement(condition, body, false, node);
        }

        private DSharpBoundStatement BindDoWhile(DSharpDoWhileStatementNode node)
        {
            State.LoopDepth++;
            var body = BindStatement(node.Body);
            var condition = Convert(Bind(node.Condition), BooleanType);
            State.LoopDepth--;
            return new DSharpBoundWhileStatement(condition, body, true, node);
        }

        private DSharpBoundStatement BindFor(DSharpForStatementNode node)
        {
            State.LoopDepth++;
            var initializers = ImmutableArray.CreateBuilder<DSharpBoundStatement>();
            if (node.Initializer is DSharpVariableDeclarationNode varDecl)
            {
                bool isVar = varDecl.Type is DSharpNameTypeNode { IsVar: true };
                foreach (var declarator in varDecl.Declarators.Nodes)
                {
                    var init = declarator.Initializer == null ? null : Bind(declarator.Initializer);
                    var type = isVar ? init?.Type ?? ErrorType : BindType(varDecl.Type);
                    if (GetBinder(node) is DSharpBlockBinder forBlock)
                    {
                        var local = forBlock.DeclareLocal(declarator.Name.ValueText, type, declarator);
                        initializers.Add(new DSharpBoundLocalDeclarationStatement(local, init, declarator));
                    }
                }
            }
            else if (node.Initializer is DSharpSeparatedListNode<DSharpExpressionNode> exprList)
            {
                foreach (var expr in exprList.Nodes)
                {
                    initializers.Add(new DSharpBoundExpressionStatement(Bind(expr), expr));
                }
            }
            var condition = node.Condition == null ? null : Convert(Bind(node.Condition), BooleanType);
            var incrementors = ImmutableArray.CreateBuilder<DSharpBoundExpression>();
            if (node.Incrementors != null)
            {
                foreach (var inc in node.Incrementors.Nodes)
                {
                    incrementors.Add(Bind(inc));
                }
            }
            var body = BindStatement(node.Body);
            State.LoopDepth--;
            return new DSharpBoundForStatement(initializers.ToImmutable(), condition, incrementors.ToImmutable(), body, node);
        }

        private DSharpBoundStatement BindForEach(DSharpForEachStatementNode node)
        {
            State.LoopDepth++;
            var collection = Bind(node.Expression);
            var elementType = Compilation.GetElementType(collection.Type) ?? ErrorType;
            var localType = node.Type is DSharpNameTypeNode { IsVar: true } or null ? elementType : BindType(node.Type);
            var local = (GetBinder(node) as DSharpBlockBinder)?.DeclareLocal(node.Name.ValueText, localType, node.Name);
            if (local == null)
            {
                State.LoopDepth--;
                return new DSharpBoundErrorStatement(node);
            }
            var body = BindStatement(node.Body);
            State.LoopDepth--;
            return new DSharpBoundForEachStatement(local, collection, body, node);
        }

        private DSharpBoundStatement BindTry(DSharpTryStatementNode node)
        {
            var body = BindBlock(node.Body);
            var catches = ImmutableArray.CreateBuilder<DSharpBoundCatchClause>(node.Catches.Count);
            var savedInCatch = State.InCatch;
            foreach (var catchNode in node.Catches.Nodes)
            {
                State.InCatch = true;
                var exceptionType = catchNode.Type == null ? null : BindType(catchNode.Type);
                DSharpLocalSymbol? local = null;
                if (catchNode.Name != null && exceptionType != null && GetBinder(catchNode) is DSharpBlockBinder catchBlock)
                {
                    local = catchBlock.DeclareLocal(catchNode.Name.ValueText, exceptionType, catchNode.Name);
                }
                catches.Add(new(exceptionType, local, BindBlock(catchNode.Body), catchNode));
            }
            State.InCatch = savedInCatch;
            DSharpBoundBlockStatement? finallyBody = null;
            if (node.Finally != null)
            {
                var savedInFinally = State.InFinally;
                State.InFinally = true;
                State.InTryWithFinally = true;
                finallyBody = BindBlock(node.Finally.Body);
                State.InFinally = savedInFinally;
            }
            if (node.Catches.Count == 0 && node.Finally == null)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Parser.MissingCatchOrFinally(node.Span));
            }
            return new DSharpBoundTryStatement(body, catches.ToImmutable(), finallyBody, node);
        }

        private DSharpBoundStatement BindLock(DSharpLockStatementNode node)
        {
            var expression = Bind(node.Expression);
            if (expression.Type.IsValueType)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.LockValueType(node.Span));
            }
            State.LoopDepth++;
            var body = BindStatement(node.Body);
            State.LoopDepth--;
            return new DSharpBoundLockStatement(expression, body, node);
        }

        private DSharpBoundStatement BindUsing(DSharpUsingStatementNode node)
        {
            DSharpBoundStatement? declaration = null;
            DSharpBoundExpression? expression = null;
            if (node.Resource is DSharpVariableDeclarationNode varDecl)
            {
                var declarator = varDecl.Declarators.Nodes[0];
                var initializer = declarator.Initializer == null ? null : Bind(declarator.Initializer);
                bool isVar = varDecl.Type is DSharpNameTypeNode { IsVar: true };
                var type = isVar ? initializer?.Type ?? ErrorType : BindType(varDecl.Type);
                if (!type.IsErrorType && !ImplementsDisposable(type))
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.NoDisposeMethod(type.ToDisplayString(), node.Span));
                }
                if (GetBinder(node) is DSharpBlockBinder usingBlock)
                {
                    var local = usingBlock.DeclareLocal(declarator.Name.ValueText, type, declarator);
                    declaration = new DSharpBoundLocalDeclarationStatement(local, initializer, declarator);
                }
            }
            else if (node.Resource is DSharpExpressionNode resourceExpr)
            {
                expression = Bind(resourceExpr);
            }
            var body = node.Body == null ? null : BindStatement(node.Body);
            return new DSharpBoundUsingStatement(declaration, expression, body, node);
        }

        private DSharpBoundStatement BindReturn(DSharpReturnStatementNode node)
        {
            if (State.InFinally)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ReturnInFinally(node.Span));
            }
            var returnType = ContainingMethod?.ReturnType;
            if (node.Expression == null)
            {
                if (returnType != null && returnType.SpecialType != DSharpSpecialType.System_Void)
                {
                    Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ReturnValueRequired(node.Span));
                }
                return new DSharpBoundReturnStatement(null, node);
            }
            var expression = Bind(node.Expression);
            if (returnType == null || returnType.SpecialType == DSharpSpecialType.System_Void)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ReturnValueNotAllowed(node.Span));
                return new DSharpBoundReturnStatement(expression, node);
            }
            return new DSharpBoundReturnStatement(Convert(expression, returnType), node);
        }

        private DSharpBoundStatement BindYieldReturn(DSharpYieldReturnStatementNode node)
        {
            State.HasYield = true;
            if (State.InFinally)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.YieldInFinally(node.Span));
            }
            return new DSharpBoundYieldReturnStatement(Bind(node.Expression), node);
        }

        private DSharpBoundStatement BindYieldBreak(DSharpYieldBreakStatementNode node)
        {
            State.HasYield = true;
            if (State.InFinally)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.YieldInFinally(node.Span));
            }
            return new DSharpBoundYieldBreakStatement(node);
        }

        private DSharpBoundStatement BindBreak(DSharpBreakStatementNode node)
        {
            if (!State.InLoop && State.SwitchDepth == 0)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.BreakOutsideLoop(node.Span));
            }
            return new DSharpBoundBreakStatement(node);
        }

        private DSharpBoundStatement BindContinue(DSharpContinueStatementNode node)
        {
            if (!State.InLoop)
            {
                Compilation.AddSymbolDiagnostic(DSharpDiagnostics.Binder.ContinueOutsideLoop(node.Span));
            }
            return new DSharpBoundContinueStatement(node);
        }

        private DSharpBoundStatement BindThrow(DSharpThrowStatementNode node)
        {
            var expression = node.Expression == null ? null : Bind(node.Expression);
            return new DSharpBoundThrowStatement(expression, node);
        }

        private DSharpBoundStatement BindSwitch(DSharpSwitchStatementNode node)
        {
            State.SwitchDepth++;
            var expression = Bind(node.Expression);
            var sections = ImmutableArray.CreateBuilder<DSharpBoundSwitchSection>(node.Sections.Count);
            foreach (var section in node.Sections.Nodes)
            {
                var labels = ImmutableArray.CreateBuilder<DSharpBoundExpression?>();
                foreach (var label in section.Labels.Nodes)
                {
                    if (label is DSharpSwitchArmNode arm && arm.Pattern is DSharpLiteralPatternNode literal)
                    {
                        labels.Add(Convert(Bind(literal.Literal), expression.Type));
                    }
                    else
                    {
                        labels.Add(null);
                    }
                }
                var statements = ImmutableArray.CreateBuilder<DSharpBoundStatement>(section.Statements.Count);
                foreach (var statement in section.Statements.Nodes)
                {
                    statements.Add(BindStatement(statement));
                }
                sections.Add(new(labels.ToImmutable(), new(statements.ToImmutable(), section), section));
            }
            State.SwitchDepth--;
            return new DSharpBoundSwitchStatement(expression, sections.ToImmutable(), node);
        }

        private DSharpBoundStatement BindUnsafe(DSharpUnsafeStatementNode node)
        {
            var saved = State.IsUnsafe;
            State.IsUnsafe = true;
            var body = BindBlock(node.Body);
            State.IsUnsafe = saved;
            return body;
        }

        private DSharpBoundStatement BindLocalFunction(DSharpLocalFunctionStatementNode node)
        {
            var symbol = (GetBinder(node.Parent ?? node) as DSharpBlockBinder)?.FindByDeclaration(node) as DSharpMethodSymbol;
            if (symbol == null)
            {
                return new DSharpBoundErrorStatement(node);
            }
            var body = Compilation.GetSemanticModel(symbol.Tree).BindMethodBody(symbol);
            return new DSharpBoundLocalFunctionStatement(symbol, body, node);
        }

        private bool ImplementsDisposable(DSharpTypeSymbol type)
        {
            if (type is not DSharpNamedTypeSymbol named)
            {
                return false;
            }
            foreach (var iface in named.AllInterfaces)
            {
                if (iface.SpecialType == DSharpSpecialType.System_IDisposable)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
