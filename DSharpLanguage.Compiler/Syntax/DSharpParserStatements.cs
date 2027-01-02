using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    public partial class DSharpParser
    {
        #region Statements
        private DSharpStatementNode ParseStatement()
        {
            switch (_stream.CurrentKind)
            {
                case DSharpTokenKind.LeftBrace: return ParseBlock();
                case DSharpTokenKind.Semicolon: return new DSharpEmptyStatementNode(_stream.Eat());
                case DSharpTokenKind.If: return ParseIfStatement();
                case DSharpTokenKind.While: return ParseWhileStatement();
                case DSharpTokenKind.Do: return ParseDoWhileStatement();
                case DSharpTokenKind.For: return ParseForStatement();
                case DSharpTokenKind.Foreach: return ParseForEachStatement();
                case DSharpTokenKind.Try: return ParseTryStatement();
                case DSharpTokenKind.Lock: return ParseLockStatement();
                case DSharpTokenKind.Using: return ParseUsingStatement();
                case DSharpTokenKind.Switch: return ParseSwitchStatement();
                case DSharpTokenKind.Unsafe when _stream.Check(DSharpTokenKind.LeftBrace, 1):
                    return new DSharpUnsafeStatementNode(_stream.Eat(), ParseBlock());
                case DSharpTokenKind.Return:
                    {
                        var keyword = _stream.Eat();
                        var expression = _stream.Check(DSharpTokenKind.Semicolon) ? null : ParseExpressionCore();
                        return new DSharpReturnStatementNode(keyword, expression, ExpectSemicolon());
                    }
                case DSharpTokenKind.Yield:
                    {
                        var yield = _stream.Eat();
                        if (_stream.Check(DSharpTokenKind.Break))
                        {
                            var breakToken = _stream.Eat();
                            return new DSharpYieldBreakStatementNode(yield, breakToken, ExpectSemicolon());
                        }
                        var returnToken = _stream.Expect(DSharpTokenKind.Return);
                        var expression = ParseExpressionCore();
                        return new DSharpYieldReturnStatementNode(yield, returnToken, expression, ExpectSemicolon());
                    }
                case DSharpTokenKind.Break:
                    return new DSharpBreakStatementNode(_stream.Eat(), ExpectSemicolon());
                case DSharpTokenKind.Continue:
                    return new DSharpContinueStatementNode(_stream.Eat(), ExpectSemicolon());
                case DSharpTokenKind.Throw:
                    {
                        var keyword = _stream.Eat();
                        var expression = _stream.Check(DSharpTokenKind.Semicolon) ? null : ParseExpressionCore();
                        return new DSharpThrowStatementNode(keyword, expression, ExpectSemicolon());
                    }
            }
            if (Speculate(TryParseLocalFunction, out var localFunction))
            {
                return localFunction!;
            }
            if (Speculate(TryParseLocalDeclaration, out var declaration))
            {
                return new DSharpLocalDeclarationStatementNode(null, declaration!, ExpectSemicolon());
            }
            var coreExpression = ParseExpressionCore();
            return new DSharpExpressionStatementNode(coreExpression, ExpectSemicolon());
        }

        private DSharpBlockNode ParseBlock()
        {
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var statements = ParseStatementList(DSharpTokenKind.RightBrace);
            if (!_stream.Check(DSharpTokenKind.RightBrace))
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.UnterminatedBlock(open.Span));
            }
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(open, ListNode(statements), close);
        }

        private List<DSharpStatementNode> ParseStatementList(DSharpTokenKind closeKind)
        {
            List<DSharpStatementNode> statements = [];
            while (!_stream.Check(closeKind) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                statements.Add(ParseStatement());
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            return statements;
        }

        private DSharpStatementNode ParseEmbeddedStatement() => ParseStatement();

        private DSharpTokenNode ExpectSemicolon()
        {
            if (_stream.Check(DSharpTokenKind.Semicolon))
            {
                return _stream.Eat();
            }
            _stream.AddDiagnostic(DSharpDiagnostics.Parser.ExpectedToken(DSharpTokenKind.Semicolon, _stream.CurrentKind, _stream.CurrentPosition));
            if (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                _stream.SkipTo(DSharpTokenKind.Semicolon, DSharpTokenKind.RightBrace, DSharpTokenKind.LeftBrace,
    DSharpTokenKind.If, DSharpTokenKind.While, DSharpTokenKind.For, DSharpTokenKind.Foreach,
    DSharpTokenKind.Return, DSharpTokenKind.Try, DSharpTokenKind.Var, DSharpTokenKind.Switch,
    DSharpTokenKind.Do, DSharpTokenKind.Break, DSharpTokenKind.Continue, DSharpTokenKind.Throw,
    DSharpTokenKind.Yield, DSharpTokenKind.Lock, DSharpTokenKind.Using,
    DSharpTokenKind.Namespace, DSharpTokenKind.Class, DSharpTokenKind.Struct,
    DSharpTokenKind.Interface, DSharpTokenKind.Enum,
    DSharpTokenKind.Public, DSharpTokenKind.Private, DSharpTokenKind.Protected, DSharpTokenKind.Internal);
            }
            return _stream.Check(DSharpTokenKind.Semicolon) ? _stream.Eat() : DSharpTokenNode.Missing(DSharpTokenKind.Semicolon, _stream.CurrentPosition);
        }

        private DSharpStatementNode ParseIfStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var condition = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            var then = ParseEmbeddedStatement();
            DSharpTokenNode? elseKeyword = null;
            DSharpStatementNode? otherwise = null;
            if (_stream.Check(DSharpTokenKind.Else))
            {
                elseKeyword = _stream.Eat();
                otherwise = ParseEmbeddedStatement();
            }
            return new DSharpIfStatementNode(keyword, open, condition, close, then, elseKeyword, otherwise);
        }

        private DSharpStatementNode ParseWhileStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var condition = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new DSharpWhileStatementNode(keyword, open, condition, close, ParseEmbeddedStatement());
        }

        private DSharpStatementNode ParseDoWhileStatement()
        {
            var keyword = _stream.Eat();
            var body = ParseEmbeddedStatement();
            var whileKeyword = _stream.Expect(DSharpTokenKind.While);
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var condition = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new DSharpDoWhileStatementNode(keyword, body, whileKeyword, open, condition, close, ExpectSemicolon());
        }

        private DSharpStatementNode ParseForStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            DSharpSyntaxNode? initializer = null;
            if (!_stream.Check(DSharpTokenKind.Semicolon))
            {
                if (Speculate(TryParseLocalDeclaration, out var declaration))
                {
                    initializer = declaration;
                }
                else
                {
                    initializer = ParseSeparatedList(DSharpTokenKind.Semicolon, static p => p.ParseExpressionCore());
                }
            }
            var firstSemicolon = _stream.Expect(DSharpTokenKind.Semicolon);
            DSharpExpressionNode? condition = _stream.Check(DSharpTokenKind.Semicolon) ? null : ParseExpressionCore();
            var secondSemicolon = _stream.Expect(DSharpTokenKind.Semicolon);
            DSharpSeparatedListNode<DSharpExpressionNode>? incrementors = null;
            if (!_stream.Check(DSharpTokenKind.RightParen))
            {
                incrementors = ParseSeparatedList(DSharpTokenKind.RightParen, static p => p.ParseExpressionCore());
            }
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new DSharpForStatementNode(keyword, open, initializer, firstSemicolon, condition, secondSemicolon, incrementors, close, ParseEmbeddedStatement());
        }

        private DSharpStatementNode ParseForEachStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            DSharpTypeNode? type = null;
            if (!(_stream.Check(DSharpTokenKind.Identifier) && _stream.Check(DSharpTokenKind.In, 1)))
            {
                type = ParseType();
            }
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var inKeyword = _stream.Expect(DSharpTokenKind.In);
            var expression = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new DSharpForEachStatementNode(keyword, open, type, name, inKeyword, expression, close, ParseEmbeddedStatement());
        }

        private DSharpStatementNode ParseTryStatement()
        {
            var keyword = _stream.Eat();
            var body = ParseBlock();
            List<DSharpCatchClauseNode> catches = [];
            while (_stream.Check(DSharpTokenKind.Catch))
            {
                var catchKeyword = _stream.Eat();
                DSharpTokenNode? open = null;
                DSharpTypeNode? type = null;
                DSharpTokenNode? name = null;
                DSharpTokenNode? close = null;
                if (_stream.Check(DSharpTokenKind.LeftParen))
                {
                    open = _stream.Eat();
                    type = ParseType();
                    name = _stream.Check(DSharpTokenKind.Identifier) ? _stream.Eat() : null;
                    close = _stream.Expect(DSharpTokenKind.RightParen);
                }
                catches.Add(new(catchKeyword, open, type, name, close, ParseBlock()));
            }
            DSharpFinallyClauseNode? finallyClause = null;
            if (_stream.Check(DSharpTokenKind.Finally))
            {
                var finallyKeyword = _stream.Eat();
                finallyClause = new(finallyKeyword, ParseBlock());
            }
            if (catches.Count == 0 && finallyClause == null)
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.MissingCatchOrFinally(keyword.Span));
            }
            return new DSharpTryStatementNode(keyword, body, ListNode(catches), finallyClause);
        }

        private DSharpStatementNode ParseLockStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var expression = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new DSharpLockStatementNode(keyword, open, expression, close, ParseEmbeddedStatement());
        }

        private DSharpStatementNode ParseUsingStatement()
        {
            var keyword = _stream.Eat();
            if (_stream.Check(DSharpTokenKind.LeftParen))
            {
                var open = _stream.Eat();
                DSharpSyntaxNode resource;
                if (Speculate(TryParseLocalDeclaration, out var declaration))
                {
                    resource = declaration!;
                }
                else
                {
                    resource = ParseExpressionCore();
                }
                var close = _stream.Expect(DSharpTokenKind.RightParen);
                return new DSharpUsingStatementNode(keyword, open, resource, close, ParseEmbeddedStatement());
            }
            var localDeclaration = TryParseLocalDeclaration()
                ?? new DSharpVariableDeclarationNode(ParseType(), SeparatedList<DSharpVariableDeclaratorNode>([], []));
            return new DSharpUsingStatementNode(keyword, null, localDeclaration, null, null) is var statement
                ? new DSharpLocalDeclarationStatementNode(null, localDeclaration, ExpectSemicolon())
                : statement;
        }

        private DSharpStatementNode ParseSwitchStatement()
        {
            var keyword = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var expression = ParseExpressionCore();
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            var openBrace = _stream.Expect(DSharpTokenKind.LeftBrace);
            List<DSharpSwitchSectionNode> sections = [];
            while (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                List<DSharpSyntaxNode> labels = [];
                while (_stream.CheckAny(DSharpTokenKind.Case, DSharpTokenKind.Default))
                {
                    var labelKeyword = _stream.Eat();
                    DSharpExpressionNode? labelExpression = null;
                    if (labelKeyword.TokenKind == DSharpTokenKind.Case)
                    {
                        labelExpression = ParseExpressionCore();
                    }
                    var colon = _stream.Expect(DSharpTokenKind.Colon);
                    labels.Add(new DSharpSwitchArmNode(new DSharpLiteralPatternNode(new DSharpLiteralExpressionNode(labelKeyword)), colon,
                        labelExpression ?? new DSharpIdentifierExpressionNode(DSharpTokenNode.Missing(DSharpTokenKind.Identifier, _stream.CurrentPosition))));
                }
                if (labels.Count == 0)
                {
                    _stream.AddDiagnostic(DSharpDiagnostics.Parser.UnexpectedToken(_stream.CurrentKind, _stream.CurrentPosition));
                    _stream.SkipTo(DSharpTokenKind.Case, DSharpTokenKind.Default, DSharpTokenKind.RightBrace);
                    if (_stream.Position == before)
                    {
                        _stream.SkipOne();
                    }
                    continue;
                }
                List<DSharpStatementNode> statements = [];
                while (!_stream.CheckAny(DSharpTokenKind.Case, DSharpTokenKind.Default, DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
                {
                    int statementStart = _stream.Position;
                    statements.Add(ParseStatement());
                    if (_stream.Position == statementStart)
                    {
                        _stream.SkipOne();
                    }
                }
                sections.Add(new(ListNode(labels), ListNode(statements)));
            }
            var closeBrace = _stream.Expect(DSharpTokenKind.RightBrace);
            return new DSharpSwitchStatementNode(keyword, open, expression, close, openBrace, ListNode(sections), closeBrace);
        }
        #endregion

        #region Declarations in statements
        private DSharpVariableDeclarationNode? TryParseLocalDeclaration()
        {
            if (!IsTypeStart(_stream.CurrentKind))
            {
                return null;
            }
            var type = ParseType();
            if (!_stream.Check(DSharpTokenKind.Identifier))
            {
                return null;
            }
            List<DSharpVariableDeclaratorNode> declarators = [];
            List<DSharpTokenNode> separators = [];
            while (true)
            {
                var name = _stream.Eat();
                DSharpTokenNode? equals = null;
                DSharpExpressionNode? initializer = null;
                if (_stream.Check(DSharpTokenKind.Assign))
                {
                    equals = _stream.Eat();
                    initializer = ParseExpressionCore();
                }
                declarators.Add(new(name, equals, initializer));
                if (!_stream.Check(DSharpTokenKind.Comma) || !_stream.Check(DSharpTokenKind.Identifier, 1))
                {
                    break;
                }
                separators.Add(_stream.Eat());
            }
            if (!_stream.CheckAny(DSharpTokenKind.Semicolon, DSharpTokenKind.RightParen, DSharpTokenKind.RightBrace, DSharpTokenKind.EndOfFile))
            {
                return null;
            }
            return new(type, SeparatedList(declarators, separators));
        }

        private DSharpStatementNode? TryParseLocalFunction()
        {
            List<DSharpTokenNode> modifiers = [];
            while (_stream.CheckAny(DSharpTokenKind.Static, DSharpTokenKind.Unsafe, DSharpTokenKind.Extern))
            {
                modifiers.Add(_stream.Eat());
            }
            if (!IsTypeStart(_stream.CurrentKind))
            {
                return null;
            }
            var returnType = ParseType();
            if (!_stream.Check(DSharpTokenKind.Identifier))
            {
                return null;
            }
            var name = _stream.Eat();
            Speculate(TryParseTypeArguments, out var typeParameters);
            if (!_stream.Check(DSharpTokenKind.LeftParen))
            {
                return null;
            }
            var parameters = ParseParameterList(false);
            List<DSharpWhereClauseNode> constraints = [];
            while (_stream.Check(DSharpTokenKind.Where))
            {
                constraints.Add(ParseWhereClause());
            }
            DSharpTokenNode? arrow = null;
            DSharpSyntaxNode? body = null;
            DSharpTokenNode semicolon;
            if (_stream.Check(DSharpTokenKind.LeftBrace))
            {
                body = ParseBlock();
                semicolon = DSharpTokenNode.Missing(DSharpTokenKind.Semicolon, _stream.CurrentPosition);
            }
            else if (_stream.Check(DSharpTokenKind.Lambda))
            {
                arrow = _stream.Eat();
                body = ParseExpressionCore();
                semicolon = ExpectSemicolon();
            }
            else
            {
                semicolon = ExpectSemicolon();
            }
            return new DSharpLocalFunctionStatementNode(ListNode(modifiers), returnType, name, typeParameters, parameters, ListNode(constraints), arrow, body, semicolon);
        }

        private DSharpWhereClauseNode ParseWhereClause()
        {
            var keyword = _stream.Eat();
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var colon = _stream.Expect(DSharpTokenKind.Colon);
            List<DSharpSyntaxNode> constraints = [];
            List<DSharpTokenNode> separators = [];
            while (true)
            {
                if (_stream.Check(DSharpTokenKind.Struct) || _stream.Check(DSharpTokenKind.NotNull))
                {
                    constraints.Add(new DSharpNameTypeNode(_stream.Eat(), null));
                }
                else if (_stream.Check(DSharpTokenKind.New))
                {
                    var newToken = _stream.Eat();
                    var open = _stream.Expect(DSharpTokenKind.LeftParen);
                    var close = _stream.Expect(DSharpTokenKind.RightParen);
                    constraints.Add(new DSharpObjectCreationExpressionNode(newToken, null,
                        new(open, SeparatedList<DSharpExpressionNode>([], []), close), null));
                }
                else
                {
                    constraints.Add(ParseType());
                }
                if (!_stream.Check(DSharpTokenKind.Comma))
                {
                    break;
                }
                separators.Add(_stream.Eat());
            }
            return new(keyword, name, colon, SeparatedList(constraints, separators));
        }
        #endregion
    }
}
