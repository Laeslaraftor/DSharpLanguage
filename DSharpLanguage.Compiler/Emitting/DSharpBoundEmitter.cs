using DSharpLanguage.Compiler.Binding;
using DSharpLanguage.Compiler.Builders;
using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Symbols;
using DSharpLanguage.Runtime;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace DSharpLanguage.Compiler.Emitting
{
    /// <summary>
    /// Emits lowered bound tree into bytecode. No lookup, no overload resolution, no inference
    /// </summary>
    public class DSharpBoundEmitter(DSharpMethodBuilder method, IDSharpSymbolMemberProvider members)
    {
        public ReadOnlyCollection<DSharpDiagnosticMessage> Diagnostics => field ??= new(_diagnostics);

        private readonly DSharpBytecodeBuilder _code = method.GetBytecodeBuilder();
        private readonly Stack<(DSharpBytecodeBuilder.Instruction Start, DSharpBytecodeBuilder.Instruction End)> _loops = new();
        private readonly Stack<DSharpBytecodeBuilder.Instruction> _switchEnds = new();
        private readonly List<DSharpDiagnosticMessage> _diagnostics = [];

        #region Entry
        public void Emit(DSharpBoundMethodBody body)
        {
            foreach (var local in body.Locals)
            {
                _code.LocalVariables.Add((DSharpMethodBuilderParameter)members.GetOrCreateLocal(local));
            }
            EmitStatement(body.Body);
            bool isVoid = method.ReturnType == null;
            if (!body.IsIterator && isVoid)
            {
                _code.Return();
            }
        }
        #endregion

        #region Statements
        private void EmitStatement(DSharpBoundStatement statement)
        {
            switch (statement)
            {
                case DSharpBoundBlockStatement block:
                    _code.StartScope();
                    foreach (var child in block.Statements)
                    {
                        EmitStatement(child);
                    }
                    _code.EndScope();
                    break;
                case DSharpBoundLocalDeclarationStatement declaration:
                    if (declaration.Initializer != null)
                    {
                        EmitExpression(declaration.Initializer);
                        _code.StoreLocal(members.GetOrCreateLocal(declaration.Local));
                        _code.Pop();
                    }
                    break;
                case DSharpBoundExpressionStatement expressionStatement:
                    EmitExpression(expressionStatement.Expression);
                    if (expressionStatement.Expression.Type.SpecialType != DSharpSpecialType.System_Void)
                    {
                        _code.Pop();
                    }
                    break;
                case DSharpBoundReturnStatement returnStatement:
                    if (returnStatement.Expression != null)
                    {
                        EmitExpression(returnStatement.Expression);
                    }
                    _code.Return();
                    break;
                case DSharpBoundIfStatement ifStatement:
                    EmitIf(ifStatement);
                    break;
                case DSharpBoundWhileStatement whileStatement:
                    EmitWhile(whileStatement);
                    break;
                case DSharpBoundForStatement forStatement:
                    EmitFor(forStatement);
                    break;
                case DSharpBoundBreakStatement:
                    if (_loops.Count > 0)
                    {
                        _code.Jump(_loops.Peek().End);
                    }
                    else if (_switchEnds.Count > 0)
                    {
                        _code.Jump(_switchEnds.Peek());
                    }
                    break;
                case DSharpBoundContinueStatement:
                    _code.Jump(_loops.Peek().Start);
                    break;
                case DSharpBoundThrowStatement throwStatement:
                    if (throwStatement.Expression != null)
                    {
                        EmitExpression(throwStatement.Expression);
                    }
                    _code.Throw();
                    break;
                case DSharpBoundTryStatement tryStatement:
                    EmitTry(tryStatement);
                    break;
                case DSharpBoundYieldReturnStatement yieldReturn:
                    EmitYieldReturn(yieldReturn);
                    break;
                case DSharpBoundYieldBreakStatement yieldBreakStatement:
                    EmitYieldBreak(yieldBreakStatement);
                    break;
                case DSharpBoundSwitchStatement switchStatement:
                    EmitSwitch(switchStatement);
                    break;
                case DSharpBoundLockStatement lockStatement:
                    EmitLock(lockStatement);
                    break;
                case DSharpBoundLocalFunctionStatement:
                    break; // hoisted to closure type by a separate pass
                case DSharpBoundErrorStatement:
                    break;
            }
        }

        private void EmitLock(DSharpBoundLockStatement node)
        {
            // var lockValue = expression;
            EmitExpression(node.Expression);
            var lockLocal = new DSharpMethodBuilderParameter(method.Assembly)
            {
                Name = $"<>_lockValue_{node.Span.Start}_{node.Span.End}",
                TypeGetter = () => method.Assembly.GetTypeToken(members.GetType(node.Expression.Type))
            };
            _code.LocalVariables.Add(lockLocal);
            _code.StoreLocal(lockLocal);
            _code.Pop();

            // try { Lock(); body } finally { Unlock(); }
            _code.StartTrying();
            var endInstruction = _code.StopTrying();
            _code.Instructions.Remove(endInstruction);
            var catchRegistration = _code.RegisterCatch();
            var finallyRegistration = _code.RegisterFinally();
            var skipBlocks = _code.Jump();

            // catch: Finally(); Throw();
            catchRegistration.ReferencedInstruction = _code.Empty();
            _code.Finally();
            _code.Throw();

            // finally: load lockValue; Unlock(); Pop(); Return();
            finallyRegistration.ReferencedInstruction = _code.Empty();
            _code.LoadLocal(lockLocal);
            _code.Unlock();
            _code.Pop();
            _code.Return();

            // try body: load lockValue; Lock(); Pop(); body
            skipBlocks.ReferencedInstruction = _code.Empty();
            _code.LoadLocal(lockLocal);
            _code.Lock();
            _code.Pop();
            EmitStatement(node.Body);
            _code.Finally();
            _code.Instructions.Add(endInstruction);
        }
        private void EmitIf(DSharpBoundIfStatement statement)
        {
            EmitExpression(statement.Condition);
            var skipThen = _code.JumpIfFalse();
            _code.Pop();
            EmitStatement(statement.Then);
            if (statement.Otherwise == null)
            {
                skipThen.ReferencedInstruction = _code.Empty();
                return;
            }
            var skipElse = _code.Jump();
            skipThen.ReferencedInstruction = _code.Pop();
            EmitStatement(statement.Otherwise);
            skipElse.ReferencedInstruction = _code.Empty();
        }

        private void EmitWhile(DSharpBoundWhileStatement statement)
        {
            var start = _code.Empty(true);
            var end = _code.Empty(true);
            _loops.Push((start, end));
            if (statement.IsDoWhile)
            {
                var skipCondition = _code.Jump();
                EmitStatement(statement.Body);
                skipCondition.ReferencedInstruction = _code.Empty();
                EmitExpression(statement.Condition);
                var jumpBack = _code.JumpIfTrue();
                _code.Pop();
                jumpBack.ReferencedInstruction = start;
            }
            else
            {
                EmitExpression(statement.Condition);
                var skip = _code.JumpIfFalse();
                _code.Pop();
                EmitStatement(statement.Body);
                _code.Jump(start);
                skip.ReferencedInstruction = _code.Pop();
            }
            _loops.Pop();
        }

        private void EmitFor(DSharpBoundForStatement statement)
        {
            _code.StartScope();
            foreach (var initializer in statement.Initializers)
            {
                EmitStatement(initializer);
            }
            var start = _code.Empty(true);
            var end = _code.Empty(true);
            _loops.Push((start, end));
            DSharpBytecodeBuilder.ReferenceInstruction? skip = null;
            if (statement.Condition != null)
            {
                EmitExpression(statement.Condition);
                skip = _code.JumpIfFalse();
                _code.Pop();
            }
            EmitStatement(statement.Body);
            foreach (var incrementor in statement.Incrementors)
            {
                EmitExpression(incrementor);
                if (incrementor.Type.SpecialType != DSharpSpecialType.System_Void)
                {
                    _code.Pop();
                }
            }
            _code.Jump(start);
            if (skip != null)
            {
                skip.ReferencedInstruction = _code.Pop();
            }
            _loops.Pop();
            _code.EndScope();
        }

        private void EmitTry(DSharpBoundTryStatement statement)
        {
            _code.StartTrying();
            var endInstruction = _code.StopTrying();
            _code.Instructions.Remove(endInstruction);
            var skipBlocks = _code.Jump();
            foreach (var catchClause in statement.Catches)
            {
                DSharpBytecodeBuilder.ReferenceInstruction registration = catchClause.ExceptionType != null
                    ? _code.RegisterTypedCatch(members.GetType(catchClause.ExceptionType))
                    : _code.RegisterCatch();
                registration.ReferencedInstruction = _code.Empty();
                if (catchClause.Local != null)
                {
                    _code.StoreLocal(members.GetOrCreateLocal(catchClause.Local));
                    _code.Pop();
                }
                else
                {
                    _code.Pop();
                }
                EmitStatement(catchClause.Body);
                if (statement.FinallyBody != null)
                {
                    _code.Finally();
                }
                _code.Jump(endInstruction);
            }
            if (statement.FinallyBody != null)
            {
                var finallyRegistration = _code.RegisterFinally();
                finallyRegistration.ReferencedInstruction = _code.Empty();
                EmitStatement(statement.FinallyBody);
                _code.Return();
            }
            skipBlocks.ReferencedInstruction = _code.Empty();
            EmitStatement(statement.Body);
            if (statement.FinallyBody != null)
            {
                _code.Finally();
            }
            _code.Instructions.Add(endInstruction);
        }

        private void EmitSwitch(DSharpBoundSwitchStatement statement)
        {
            EmitExpression(statement.Expression);
            var endInstruction = _code.Empty(true);
            _code.Instructions.Remove(endInstruction);
            _switchEnds.Push(endInstruction);
            bool hasDefault = false;
            foreach (var section in statement.Sections)
            {
                var skips = new List<DSharpBytecodeBuilder.ReferenceInstruction>();
                foreach (var label in section.Labels)
                {
                    if (label == null)
                    {
                        hasDefault = true;
                        continue;
                    }
                    _code.StackMove(0, 1);
                    EmitExpression(label);
                    _code.Equals();
                    var skip = _code.JumpIfFalse();
                    _code.PopRepeat(3);
                    skips.Add(skip);
                }
                foreach (var skip in skips)
                {
                    skip.ReferencedInstruction = _code.Empty();
                }
                EmitStatement(section.Body);
                _code.Jump(endInstruction);
            }
            _switchEnds.Pop();
            _code.Pop();
            _code.Instructions.Add(endInstruction);
        }

        private void EmitYieldReturn(DSharpBoundYieldReturnStatement statement)
        {
            var declaringType = method.DeclaringType;
            EmitExpression(statement.Expression);
            _code.LoadInstance();
            _code.StackMove(0, 1);
            var valueField = declaringType?.GetFieldOrDefault("<>_currentValue");
            if (valueField == null)
            {
                _diagnostics.Add(DSharpDiagnostics.Emitting.MemberNotFound("<>_currentValue", declaringType, statement.Span));
                return;
            }
            _code.StoreInstanceField(valueField);
            _code.Pop();
            _code.LoadCurrentInstructionIndex();
            _code.Push(7);
            _code.Add();
            _code.PopPreviousTwo();
            var instructionField = declaringType?.GetFieldOrDefault("<>_instruction");
            if (instructionField == null)
            {
                _diagnostics.Add(DSharpDiagnostics.Emitting.MemberNotFound("<>_instruction", declaringType, statement.Span));
                return;
            }
            _code.StoreInstanceField(instructionField);
            _code.Pop();
            _code.Push(true);
            _code.Return();
        }

        private void EmitYieldBreak(DSharpBoundYieldBreakStatement statement)
        {
            var declaringType = method.DeclaringType;
            _code.LoadInstance();
            _code.Push(-1);
            var instructionField = declaringType?.GetFieldOrDefault("<>_instruction");
            if (instructionField == null)
            {
                _diagnostics.Add(DSharpDiagnostics.Emitting.MemberNotFound("<>_instruction", declaringType, statement.Span));
                return;
            }
            _code.StoreInstanceField(instructionField);
            _code.Pop();
            _code.Push(DSharpLiteralValue.Null);
            var valueField = declaringType?.GetFieldOrDefault("<>_currentValue");
            if (valueField == null)
            {
                _diagnostics.Add(DSharpDiagnostics.Emitting.MemberNotFound("<>_currentValue", declaringType, statement.Span));
                return;
            }
            _code.StoreInstanceField(valueField);
            _code.Pop();
            _code.Push(false);
            _code.Return();
        }
        #endregion

        #region Expressions
        private void EmitExpression(DSharpBoundExpression expression)
        {
            switch (expression)
            {
                case DSharpBoundLiteralExpression literal:
                    _code.Push(literal.Value);
                    break;
                case DSharpBoundLocalExpression local:
                    _code.LoadLocal(members.GetOrCreateLocal(local.Local));
                    break;
                case DSharpBoundParameterExpression parameter:
                    _code.LoadLocal(members.GetParameter(parameter.Parameter));
                    break;
                case DSharpBoundThisExpression:
                case DSharpBoundBaseExpression:
                    _code.LoadInstance();
                    break;
                case DSharpBoundFieldExpression field:
                    EmitFieldLoad(field);
                    break;
                case DSharpBoundPropertyExpression property:
                    EmitInstance(property.Instance);
                    _code.LoadPropertyOrField(members.GetProperty(property.Property));
                    RemoveInstance(property.Instance);
                    break;
                case DSharpBoundEventExpression @event:
                    EmitInstance(@event.Instance);
                    _code.LoadPropertyOrField(members.GetEvent(@event.Event));
                    RemoveInstance(@event.Instance);
                    break;
                case DSharpBoundCallExpression call:
                    EmitCall(call);
                    break;
                case DSharpBoundIndexExpression index:
                    EmitIndexLoad(index);
                    break;
                case DSharpBoundUnaryExpression unary:
                    EmitExpression(unary.Operand);
                    _code.UnaryOperation(unary.Operator);
                    break;
                case DSharpBoundBinaryExpression binary:
                    EmitExpression(binary.Left);
                    EmitExpression(binary.Right);
                    _code.BinaryOperation(binary.Operator);
                    _code.PopPreviousTwo();
                    break;
                case DSharpBoundLogicalExpression logical:
                    EmitLogical(logical);
                    break;
                case DSharpBoundAssignmentExpression assignment:
                    EmitAssignment(assignment);
                    break;
                case DSharpBoundConversionExpression conversion:
                    EmitConversion(conversion);
                    break;
                case DSharpBoundAsExpression asExpression:
                    EmitExpression(asExpression.Operand);
                    _code.As(members.GetType(asExpression.Type));
                    break;
                case DSharpBoundTypeCheckExpression typeCheck:
                    EmitTypeCheck(typeCheck);
                    break;
                case DSharpBoundConditionalExpression conditional:
                    EmitConditional(conditional);
                    break;
                case DSharpBoundObjectCreationExpression creation:
                    EmitObjectCreation(creation);
                    break;
                case DSharpBoundArrayCreationExpression arrayCreation:
                    EmitArrayCreation(arrayCreation);
                    break;
                case DSharpBoundTypeOfExpression typeOf:
                    _code.LoadTypeInformation(members.GetType(typeOf.Operand));
                    break;
                case DSharpBoundSizeOfExpression sizeOf:
                    _code.PushSize(members.GetType(sizeOf.Operand));
                    break;
                case DSharpBoundNameOfExpression nameOf:
                    _code.Push(nameOf.Name);
                    break;
                case DSharpBoundThrowExpression throwExpression:
                    if (throwExpression.Operand != null)
                    {
                        EmitExpression(throwExpression.Operand);
                    }
                    _code.Throw();
                    break;
                case DSharpBoundAddressOfExpression addressOf:
                    EmitAddressOf(addressOf);
                    break;
                case DSharpBoundDereferenceExpression dereference:
                    EmitDereference(dereference);
                    break;
                case DSharpBoundDelegateCreationExpression delegateCreation:
                    EmitDelegateCreation(delegateCreation);
                    break;
                case DSharpBoundErrorExpression:
                case DSharpBoundMethodGroupExpression:
                    break;
            }
        }

        private void EmitFieldLoad(DSharpBoundFieldExpression field)
        {
            if (field.Instance == null)
            {
                _code.LoadField(members.GetField(field.Field));
            }
            else
            {
                EmitExpression(field.Instance);
                _code.LoadInstanceField(members.GetField(field.Field));
                _code.PopOffset(1);
            }
        }

        private void EmitCall(DSharpBoundCallExpression call)
        {
            EmitInstance(call.Instance);
            foreach (var argument in call.Arguments)
            {
                EmitExpression(argument.Expression);
            }
            _code.Call(members.GetMethod(call.Method),
                call.IsVirtual ? DSharpMethodCallingType.Virtual : DSharpMethodCallingType.Default);
            RemoveInstance(call.Instance);
        }

        private void EmitIndexLoad(DSharpBoundIndexExpression index)
        {
            EmitExpression(index.Instance);
            foreach (var argument in index.Arguments)
            {
                EmitExpression(argument.Expression);
            }
            _code.LoadIndexer((IDSharpIndexerInfo)members.GetProperty(index.Indexer));
            _code.PopOffsetRepeat(1, index.Arguments.Length + 1);
        }

        private void EmitLogical(DSharpBoundLogicalExpression logical)
        {
            EmitExpression(logical.Left);
            var skip = logical.Operator == DSharpBinaryOperator.LogicalAnd ? _code.JumpIfFalse() : _code.JumpIfTrue();
            _code.Pop();
            EmitExpression(logical.Right);
            _code.BinaryOperation(logical.Operator);
            _code.PopPreviousTwo();
            skip.ReferencedInstruction = _code.Empty();
        }

        private void EmitAssignment(DSharpBoundAssignmentExpression assignment)
        {
            EmitExpression(assignment.Value);
            switch (assignment.Target)
            {
                case DSharpBoundLocalExpression local:
                    _code.StoreLocal(members.GetOrCreateLocal(local.Local));
                    _code.Pop();
                    break;
                case DSharpBoundParameterExpression parameter:
                    _code.StoreLocal(members.GetParameter(parameter.Parameter));
                    _code.Pop();
                    break;
                case DSharpBoundFieldExpression field:
                    if (field.Instance == null)
                    {
                        _code.StoreField(members.GetField(field.Field));
                        _code.Pop();
                    }
                    else
                    {
                        EmitExpression(field.Instance);
                        _code.StackMove(0, 1);
                        _code.StoreInstanceField(members.GetField(field.Field));
                        _code.PopRepeat(2);
                    }
                    break;
                case DSharpBoundPropertyExpression property:
                    EmitInstance(property.Instance);
                    _code.StackMove(0, 1);
                    _code.StorePropertyOrField(members.GetProperty(property.Property));
                    _code.PopRepeat(property.Instance != null ? 2 : 1);
                    break;
                case DSharpBoundIndexExpression index:
                    EmitExpression(index.Instance);
                    foreach (var argument in index.Arguments)
                    {
                        EmitExpression(argument.Expression);
                    }
                    _code.StackMove(0, index.Arguments.Length + 1);
                    _code.StoreIndexer((IDSharpIndexerInfo)members.GetProperty(index.Indexer));
                    _code.PopRepeat(index.Arguments.Length + 2);
                    break;
                case DSharpBoundDereferenceExpression dereference:
                    EmitExpression(dereference.Operand);
                    _code.StackMove(0, 1);
                    _code.StoreOnAddress(members.GetType(dereference.Type));
                    _code.PopRepeat(2);
                    break;
            }
        }

        private void EmitConversion(DSharpBoundConversionExpression conversion)
        {
            EmitExpression(conversion.Operand);
            switch (conversion.Conversion.Kind)
            {
                case DSharpConversionKind.Identity:
                case DSharpConversionKind.ImplicitReference:
                    break;
                case DSharpConversionKind.Boxing:
                    _code.Box();
                    break;
                case DSharpConversionKind.UserDefinedImplicit:
                case DSharpConversionKind.UserDefinedExplicit:
                    if (conversion.Conversion.UserDefinedOperator != null)
                    {
                        _code.Call(members.GetMethod(conversion.Conversion.UserDefinedOperator));
                        _code.PopOffset(1);
                    }
                    break;
                default:
                    _code.Cast(members.GetType(conversion.Type));
                    break;
            }
        }

        private void EmitTypeCheck(DSharpBoundTypeCheckExpression typeCheck)
        {
            EmitExpression(typeCheck.Operand);
            _code.As(members.GetType(typeCheck.CheckedType));
            _code.Push(DSharpLiteralValue.Null);
            if (typeCheck.IsNegative)
            {
                _code.Equals();
            }
            else
            {
                _code.NotEquals();
            }
            _code.PopPreviousTwo();
            if (typeCheck.Local != null)
            {
                EmitExpression(typeCheck.Operand);
                _code.StoreLocal(members.GetOrCreateLocal(typeCheck.Local));
                _code.Pop();
            }
        }

        private void EmitConditional(DSharpBoundConditionalExpression conditional)
        {
            EmitExpression(conditional.Condition);
            var jumpToFalse = _code.JumpIfFalse();
            _code.Pop();
            EmitExpression(conditional.WhenTrue);
            var skipFalse = _code.Jump();
            jumpToFalse.ReferencedInstruction = _code.Pop();
            EmitExpression(conditional.WhenFalse);
            skipFalse.ReferencedInstruction = _code.Empty();
        }

        private void EmitObjectCreation(DSharpBoundObjectCreationExpression creation)
        {
            foreach (var argument in creation.Arguments)
            {
                EmitExpression(argument.Expression);
            }
            if (creation.Constructor != null)
            {
                _code.New(members.GetMethod(creation.Constructor));
            }
            else
            {
                _code.New(members.GetType(creation.Type));
            }
            foreach (var initializer in creation.Initializers)
            {
                _code.StackMove(0, 1);
                EmitExpression(initializer.Value);
                EmitAssignmentTarget(initializer.Target);
                _code.Pop();
            }
        }

        private void EmitArrayCreation(DSharpBoundArrayCreationExpression arrayCreation)
        {
            if (arrayCreation.Sizes.Length > 0)
            {
                EmitExpression(arrayCreation.Sizes[0]);
            }
            else
            {
                _code.Push(arrayCreation.Elements.Length);
            }
            if (arrayCreation.IsStackAlloc)
            {
                _code.NewStackArray(members.GetType(arrayCreation.Type));
            }
            else
            {
                _code.NewArray(members.GetType(arrayCreation.Type));
            }
            _code.PopOffset(1);
            for (int i = 0; i < arrayCreation.Elements.Length; i++)
            {
                _code.StackMove(0, 1);
                EmitExpression(arrayCreation.Elements[i]);
                _code.Push(i);
                _code.StorePropertyOrField(members.GetProperty(arrayCreation.Type switch
                {
                    DSharpNamedTypeSymbol named => named.GetProperty("Item")!,
                    _ => throw new InvalidOperationException("Array type expected")
                }));
                _code.PopRepeat(2);
            }
        }

        private void EmitAddressOf(DSharpBoundAddressOfExpression addressOf)
        {
            switch (addressOf.Operand)
            {
                case DSharpBoundLocalExpression local:
                    _code.GetAddress(members.GetOrCreateLocal(local.Local));
                    break;
                case DSharpBoundParameterExpression parameter:
                    _code.GetAddress(members.GetParameter(parameter.Parameter));
                    break;
                case DSharpBoundFieldExpression field:
                    EmitInstance(field.Instance);
                    _code.GetAddress(members.GetField(field.Field));
                    RemoveInstance(field.Instance);
                    break;
                default:
                    EmitExpression(addressOf.Operand);
                    break;
            }
            if (addressOf.Type is DSharpPointerTypeSymbol pointerType)
            {
                var pointerTypeBuilder = members.GetType(pointerType);
                var constructor = pointerTypeBuilder.Constructors.FirstOrDefault(c => c.Parameters.Count == 1);
                if (constructor != null)
                {
                    _code.New(constructor);
                    _code.PopOffset(1);
                }
            }
        }

        private void EmitDereference(DSharpBoundDereferenceExpression dereference)
        {
            EmitExpression(dereference.Operand);
            _code.ReadOnAddress(members.GetType(dereference.Type));
            _code.PopPreviousTwo();
        }

        private void EmitDelegateCreation(DSharpBoundDelegateCreationExpression delegateCreation)
        {
            EmitInstance(delegateCreation.Instance);
            _code.LoadMethodInformation(members.GetMethod(delegateCreation.Method));
            if (delegateCreation.Type is DSharpNamedTypeSymbol delegateType)
            {
                var constructor = delegateCreation.Instance != null
                    ? delegateType.GetConstructors().FirstOrDefault(c => c.Parameters.Length == 2)
                    : delegateType.GetConstructors().FirstOrDefault(c => c.Parameters.Length == 1);
                if (constructor != null)
                {
                    _code.New(members.GetMethod(constructor));
                }
            }
            if (delegateCreation.Instance != null)
            {
                _code.PopPreviousTwo();
            }
            else
            {
                _code.PopOffset(1);
            }
        }

        private void EmitAssignmentTarget(DSharpBoundExpression target)
        {
            switch (target)
            {
                case DSharpBoundFieldExpression field:
                    _code.StorePropertyOrField(members.GetField(field.Field));
                    break;
                case DSharpBoundPropertyExpression property:
                    _code.StorePropertyOrField(members.GetProperty(property.Property));
                    break;
            }
        }

        private void EmitInstance(DSharpBoundExpression? instance)
        {
            if (instance != null)
            {
                EmitExpression(instance);
            }
        }

        private void RemoveInstance(DSharpBoundExpression? instance)
        {
            if (instance != null)
            {
                _code.PopOffset(1);
            }
        }
        #endregion
    }
}
