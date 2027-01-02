using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;

namespace DSharpLanguage.Compiler.Syntax
{
    public partial class DSharpParser
    {
        #region Pratt
        private DSharpExpressionNode ParseExpressionCore(int minPrecedence = DSharpOperatorPrecedence.None)
        {
            var left = ParseUnaryExpression();
            while (true)
            {
                var kind = _stream.CurrentKind;
                if (kind == DSharpTokenKind.Question && DSharpOperatorPrecedence.Conditional >= minPrecedence)
                {
                    left = ParseConditionalExpression(left);
                    continue;
                }
                if (kind == DSharpTokenKind.Switch && DSharpOperatorPrecedence.Switch >= minPrecedence)
                {
                    return ParseSwitchExpression(left);
                }
                if (kind == DSharpTokenKind.Is && DSharpOperatorPrecedence.Relational >= minPrecedence)
                {
                    left = ParseIsExpression(left);
                    continue;
                }
                if (kind == DSharpTokenKind.As && DSharpOperatorPrecedence.Relational >= minPrecedence)
                {
                    var asToken = _stream.Eat();
                    left = new DSharpAsExpressionNode(left, asToken, ParseType(false));
                    continue;
                }
                int precedence = GetCurrentBinaryPrecedence();
                if (precedence == DSharpOperatorPrecedence.None || precedence < minPrecedence)
                {
                    break;
                }
                var operatorToken = EatBinaryOperator();
                int nextMinimum = DSharpOperatorPrecedence.IsRightAssociative(precedence) ? precedence : precedence + 1;
                var right = ParseExpressionCore(nextMinimum);
                left = CreateBinaryNode(left, operatorToken, right);
            }
            return left;
        }

        private int GetCurrentBinaryPrecedence()
        {
            if (_stream.CurrentKind == DSharpTokenKind.Greater && IsShiftRightAhead())
            {
                return DSharpOperatorPrecedence.Shift;
            }
            return DSharpOperatorPrecedence.Get(_stream.CurrentKind);
        }

        private bool IsShiftRightAhead()
            => _stream.Check(DSharpTokenKind.Greater) &&
               _stream.Check(DSharpTokenKind.Greater, 1) &&
               _stream.Peek(1).IsAdjacentTo(_stream.Current);

        private DSharpTokenNode EatBinaryOperator()
        {
            if (_stream.CurrentKind == DSharpTokenKind.Greater && IsShiftRightAhead())
            {
                var first = _stream.Current;
                _stream.Eat();
                var second = _stream.Current;
                _stream.Eat();
                return DSharpSyntaxToken.Combine(first, second, DSharpTokenKind.ShiftRight);
            }
            return _stream.Eat();
        }

        private static DSharpExpressionNode CreateBinaryNode(DSharpExpressionNode left, DSharpTokenNode operatorToken, DSharpExpressionNode right)
        {
            var kind = operatorToken.TokenKind;
            if (kind.ToAssignmentOperator() != null)
            {
                return new DSharpAssignmentExpressionNode(left, operatorToken, right);
            }
            if (kind == DSharpTokenKind.IfNull)
            {
                return new DSharpNullCoalescingExpressionNode(left, operatorToken, right);
            }
            return new DSharpBinaryExpressionNode(left, operatorToken, right);
        }

        private DSharpExpressionNode ParseConditionalExpression(DSharpExpressionNode condition)
        {
            var question = _stream.Eat();
            var whenTrue = ParseExpressionCore();
            var colon = _stream.Expect(DSharpTokenKind.Colon);
            var whenFalse = ParseExpressionCore(DSharpOperatorPrecedence.Conditional);
            return new DSharpConditionalExpressionNode(condition, question, whenTrue, colon, whenFalse);
        }
        #endregion

        #region Unary and postfix
        private DSharpExpressionNode ParseUnaryExpression()
        {
            var kind = _stream.CurrentKind;
            if (DSharpOperatorPrecedence.IsPrefixUnary(kind))
            {
                var operatorToken = _stream.Eat();
                return new DSharpPrefixUnaryExpressionNode(operatorToken, ParseUnaryExpression());
            }
            switch (kind)
            {
                case DSharpTokenKind.Throw:
                    {
                        var keyword = _stream.Eat();
                        var expression = DSharpOperatorPrecedence.CanStartExpression(_stream.CurrentKind) ? ParseExpressionCore() : null;
                        return new DSharpThrowExpressionNode(keyword, expression);
                    }
                case DSharpTokenKind.Ref:
                    {
                        var keyword = _stream.Eat();
                        return new DSharpRefExpressionNode(keyword, ParseUnaryExpression());
                    }
                case DSharpTokenKind.Out:
                    return ParseOutExpression();
                case DSharpTokenKind.Unsafe when IsLambdaAhead():
                case DSharpTokenKind.Delegate when IsLambdaAhead():
                    return ParseLambdaExpression();
                case DSharpTokenKind.LeftParen:
                    {
                        if (IsLambdaAhead())
                        {
                            return ParseLambdaExpression();
                        }
                        if (Speculate(TryParseCast, out var cast))
                        {
                            return cast!;
                        }
                        var open = _stream.Eat();
                        var expression = ParseExpressionCore();
                        var close = _stream.Expect(DSharpTokenKind.RightParen);
                        return ParsePostfix(new DSharpParenthesizedExpressionNode(open, expression, close));
                    }
                case DSharpTokenKind.Identifier when _stream.Check(DSharpTokenKind.Lambda, 1):
                    return ParseLambdaExpression();
            }
            return ParsePostfix(ParsePrimaryExpression());
        }

        private DSharpExpressionNode ParsePostfix(DSharpExpressionNode expression)
        {
            while (true)
            {
                switch (_stream.CurrentKind)
                {
                    case DSharpTokenKind.Dot:
                        {
                            var dot = _stream.Eat();
                            expression = new DSharpMemberAccessExpressionNode(expression, dot, ParseSimpleName());
                            continue;
                        }
                    case DSharpTokenKind.QuestionDot:
                        {
                            var operatorToken = _stream.Eat();
                            expression = new DSharpConditionalAccessExpressionNode(expression, operatorToken, ParseSimpleName());
                            continue;
                        }
                    case DSharpTokenKind.Arrow:
                        {
                            var arrow = _stream.Eat();
                            expression = new DSharpPointerAccessExpressionNode(expression, arrow, ParseSimpleName());
                            continue;
                        }
                    case DSharpTokenKind.LeftParen:
                        expression = new DSharpInvocationExpressionNode(expression, ParseArgumentList(DSharpTokenKind.LeftParen, DSharpTokenKind.RightParen));
                        continue;
                    case DSharpTokenKind.LeftBracket:
                        expression = new DSharpElementAccessExpressionNode(expression, ParseArgumentList(DSharpTokenKind.LeftBracket, DSharpTokenKind.RightBracket));
                        continue;
                    case DSharpTokenKind.Increment or DSharpTokenKind.Decrement:
                        expression = new DSharpPostfixUnaryExpressionNode(expression, _stream.Eat());
                        continue;
                    default:
                        return expression;
                }
            }
        }

        private DSharpExpressionNode ParseSimpleName()
        {
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            if (Speculate(TryParseTypeArguments, out var arguments))
            {
                return new DSharpGenericNameExpressionNode(name, arguments!);
            }
            return new DSharpIdentifierExpressionNode(name);
        }

        private DSharpExpressionNode ParsePrimaryExpression()
        {
            var kind = _stream.CurrentKind;
            switch (kind)
            {
                case DSharpTokenKind.NumberLiteral or DSharpTokenKind.StringLiteral or DSharpTokenKind.CharLiteral or
                     DSharpTokenKind.True or DSharpTokenKind.False or DSharpTokenKind.Null:
                    return new DSharpLiteralExpressionNode(_stream.Eat());
                case DSharpTokenKind.This:
                    return new DSharpThisExpressionNode(_stream.Eat());
                case DSharpTokenKind.Base:
                    return new DSharpBaseExpressionNode(_stream.Eat());
                case DSharpTokenKind.Identifier:
                    return ParseSimpleName();
                case DSharpTokenKind.LeftBracket:
                    {
                        var open = _stream.Eat();
                        var elements = ParseSeparatedList(DSharpTokenKind.RightBracket, static p => p.ParseExpressionCore());
                        var close = _stream.Expect(DSharpTokenKind.RightBracket);
                        return new DSharpCollectionExpressionNode(open, elements, close);
                    }
                case DSharpTokenKind.New or DSharpTokenKind.Stackalloc:
                    return ParseCreationExpression();
                case DSharpTokenKind.TypeOf or DSharpTokenKind.SizeOf:
                    {
                        var keyword = _stream.Eat();
                        var open = _stream.Expect(DSharpTokenKind.LeftParen);
                        var type = ParseType();
                        var close = _stream.Expect(DSharpTokenKind.RightParen);
                        return keyword.TokenKind == DSharpTokenKind.TypeOf
                            ? new DSharpTypeOfExpressionNode(keyword, open, type, close)
                            : new DSharpSizeOfExpressionNode(keyword, open, type, close);
                    }
                case DSharpTokenKind.NameOf:
                    {
                        var keyword = _stream.Eat();
                        var open = _stream.Expect(DSharpTokenKind.LeftParen);
                        var expression = ParseExpressionCore();
                        var close = _stream.Expect(DSharpTokenKind.RightParen);
                        return new DSharpNameOfExpressionNode(keyword, open, expression, close);
                    }
            }
            if (kind.IsKeyword() && kind != DSharpTokenKind.Var)
            {
                // predefined type name in expression position (e.g. int.MaxValue)
                return new DSharpIdentifierExpressionNode(_stream.Eat());
            }
            if (IsPredefinedType(kind, false))
            {
                // predefined type name in expression position (e.g. int.MaxValue)
                return new DSharpIdentifierExpressionNode(_stream.Eat());
            }
            _stream.AddDiagnostic(DSharpDiagnostics.Parser.InvalidExpressionStart(kind, _stream.CurrentPosition));
            return new DSharpIdentifierExpressionNode(_stream.CreateMissing(DSharpTokenKind.Identifier));
        }

        private DSharpExpressionNode ParseOutExpression()
        {
            var keyword = _stream.Eat();
            if (Speculate(TryParseDeclarationExpression, out var declaration))
            {
                return new DSharpOutExpressionNode(keyword, null, declaration!);
            }
            return new DSharpOutExpressionNode(keyword, null, ParseUnaryExpression());
        }

        private DSharpExpressionNode? TryParseDeclarationExpression()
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
            return new DSharpDeclarationExpressionNode(type, _stream.Eat());
        }
        #endregion

        #region Arguments and initializers
        private DSharpArgumentListNode ParseArgumentList(DSharpTokenKind openKind, DSharpTokenKind closeKind)
        {
            var open = _stream.Expect(openKind);
            var arguments = ParseSeparatedList(closeKind, static p => p.ParseExpressionCore());
            var close = _stream.Expect(closeKind);
            return new(open, arguments, close);
        }

        private DSharpSeparatedListNode<T> ParseSeparatedList<T>(DSharpTokenKind closeKind, Func<DSharpParser, T> itemParser)
            where T : DSharpSyntaxNode
        {
            List<T> items = [];
            List<DSharpTokenNode> separators = [];
            while (!_stream.Check(closeKind) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                items.Add(itemParser(this));
                if (!_stream.Check(DSharpTokenKind.Comma))
                {
                    break;
                }
                separators.Add(_stream.Eat());
                if (_stream.Position == before)
                {
                    break;
                }
            }
            return SeparatedList(items, separators);
        }

        private DSharpInitializerExpressionNode? TryParseInitializer(bool memberInitializer)
        {
            if (!_stream.Check(DSharpTokenKind.LeftBrace))
            {
                return null;
            }
            var open = _stream.Eat();
            var items = ParseSeparatedList(DSharpTokenKind.RightBrace, p => memberInitializer ? p.ParseMemberInitializer() : p.ParseExpressionCore());
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(open, items, close);
        }

        private DSharpExpressionNode ParseMemberInitializer()
        {
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var equals = _stream.Expect(DSharpTokenKind.Assign);
            var value = _stream.Check(DSharpTokenKind.LeftBrace)
                ? TryParseInitializer(false)!
                : ParseExpressionCore();
            return new DSharpMemberInitializerExpressionNode(name, equals, value);
        }
        #endregion

        #region Creation
        private DSharpExpressionNode ParseCreationExpression()
        {
            var keyword = _stream.Eat();
            DSharpTypeNode? type = null;
            if (!_stream.Check(DSharpTokenKind.LeftBracket) && !_stream.Check(DSharpTokenKind.LeftParen))
            {
                type = ParseTypeSuffixes(ParseTypeName(false), allowArraySuffixes: false);
            }
            if (_stream.Check(DSharpTokenKind.LeftBracket))
            {
                List<DSharpArrayRankNode> ranks = [];
                while (_stream.Check(DSharpTokenKind.LeftBracket))
                {
                    var open = _stream.Eat();
                    DSharpSeparatedListNode<DSharpExpressionNode>? sizes = null;
                    if (!_stream.Check(DSharpTokenKind.RightBracket))
                    {
                        sizes = ParseSeparatedList(DSharpTokenKind.RightBracket, static p => p.ParseExpressionCore());
                    }
                    var close = _stream.Expect(DSharpTokenKind.RightBracket);
                    ranks.Add(new(open, sizes, close));
                }
                var arrayInitializer = TryParseInitializer(false);
                return new DSharpArrayCreationExpressionNode(keyword, type, ListNode(ranks), arrayInitializer);
            }
            DSharpArgumentListNode? arguments = null;
            if (_stream.Check(DSharpTokenKind.LeftParen))
            {
                arguments = ParseArgumentList(DSharpTokenKind.LeftParen, DSharpTokenKind.RightParen);
            }
            var initializer = TryParseInitializer(true);
            if (arguments == null && initializer == null)
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.ExpectedToken(DSharpTokenKind.LeftParen, _stream.CurrentKind, _stream.CurrentPosition));
                arguments = new(DSharpTokenNode.Missing(DSharpTokenKind.LeftParen, _stream.CurrentPosition),
                    SeparatedList<DSharpExpressionNode>([], []),
                    DSharpTokenNode.Missing(DSharpTokenKind.RightParen, _stream.CurrentPosition));
            }
            return new DSharpObjectCreationExpressionNode(keyword, type, arguments, initializer);
        }
        #endregion

        #region Lambdas
        private bool IsLambdaAhead()
        {
            int offset = _stream.Check(DSharpTokenKind.Unsafe) ? 1 : 0;
            if (_stream.Check(DSharpTokenKind.Delegate, offset))
            {
                return true;
            }
            if (_stream.Check(DSharpTokenKind.Identifier, offset) && _stream.Check(DSharpTokenKind.Lambda, offset + 1))
            {
                return true;
            }
            if (!_stream.Check(DSharpTokenKind.LeftParen, offset))
            {
                return false;
            }
            int depth = 0;
            for (int i = offset; ; i++)
            {
                var kind = _stream.PeekKind(i);
                if (kind is DSharpTokenKind.EndOfFile or DSharpTokenKind.Semicolon or DSharpTokenKind.LeftBrace)
                {
                    return false;
                }
                if (kind == DSharpTokenKind.LeftParen)
                {
                    depth++;
                }
                else if (kind == DSharpTokenKind.RightParen)
                {
                    depth--;
                    if (depth == 0)
                    {
                        return _stream.PeekKind(i + 1) == DSharpTokenKind.Lambda;
                    }
                }
            }
        }

        private DSharpExpressionNode ParseLambdaExpression()
        {
            DSharpTokenNode? unsafeToken = null;
            if (_stream.Check(DSharpTokenKind.Unsafe))
            {
                unsafeToken = _stream.Eat();
            }
            if (_stream.Check(DSharpTokenKind.Delegate))
            {
                var delegateToken = _stream.Eat();
                DSharpParameterListNode? delegateParameters = null;
                if (_stream.Check(DSharpTokenKind.LeftParen))
                {
                    delegateParameters = ParseParameterList(true);
                }
                var delegateBody = ParseBlock();
                return new DSharpAnonymousMethodExpressionNode(unsafeToken, delegateToken, delegateParameters, delegateBody);
            }
            DSharpParameterListNode? parameters = null;
            DSharpTokenNode? singleParameter = null;
            if (_stream.Check(DSharpTokenKind.LeftParen))
            {
                parameters = ParseParameterList(true);
            }
            else
            {
                singleParameter = _stream.Expect(DSharpTokenKind.Identifier);
            }
            var arrow = _stream.Expect(DSharpTokenKind.Lambda);
            DSharpSyntaxNode body = _stream.Check(DSharpTokenKind.LeftBrace) ? ParseBlock() : ParseExpressionCore();
            return new DSharpLambdaExpressionNode(unsafeToken, parameters, singleParameter, arrow, body);
        }

        private DSharpParameterListNode ParseParameterList(bool allowUntyped)
        {
            var open = _stream.Expect(DSharpTokenKind.LeftParen);
            var parameters = ParseSeparatedList(DSharpTokenKind.RightParen, p => p.ParseParameter(allowUntyped));
            var close = _stream.Expect(DSharpTokenKind.RightParen);
            return new(open, parameters, close);
        }

        private DSharpParameterNode ParseParameter(bool allowUntyped)
        {
            List<DSharpTokenNode> modifiers = [];
            while (_stream.CheckAny(DSharpTokenKind.Ref, DSharpTokenKind.Out, DSharpTokenKind.This, DSharpTokenKind.Params))
            {
                modifiers.Add(_stream.Eat());
            }
            DSharpTypeNode? type = null;
            if (allowUntyped)
            {
                Speculate(TryParseParameterType, out type);
            }
            else
            {
                type = ParseType();
            }
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            DSharpTokenNode? equals = null;
            DSharpExpressionNode? defaultValue = null;
            if (_stream.Check(DSharpTokenKind.Assign))
            {
                equals = _stream.Eat();
                defaultValue = ParseExpressionCore();
            }
            return new(ListNode(modifiers), type, name, equals, defaultValue);
        }

        private DSharpTypeNode? TryParseParameterType()
        {
            if (!IsTypeStart(_stream.CurrentKind))
            {
                return null;
            }
            var type = ParseType();
            return _stream.Check(DSharpTokenKind.Identifier) ? type : null;
        }
        #endregion

        #region Patterns
        private DSharpPatternNode ParsePattern()
        {
            var kind = _stream.CurrentKind;
            if (kind is DSharpTokenKind.NumberLiteral or DSharpTokenKind.StringLiteral or DSharpTokenKind.CharLiteral or
                DSharpTokenKind.True or DSharpTokenKind.False or DSharpTokenKind.Null)
            {
                return new DSharpLiteralPatternNode(new DSharpLiteralExpressionNode(_stream.Eat()));
            }
            if (kind == DSharpTokenKind.LeftBrace)
            {
                return ParsePropertyPattern();
            }
            if (_stream.Check(DSharpTokenKind.Identifier) && _stream.Peek().ValueText == "_")
            {
                return new DSharpDiscardPatternNode(_stream.Eat());
            }
            if (!IsTypeStart(kind))
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.InvalidPattern(_stream.CurrentPosition));
                var missing = new DSharpNameTypeNode(DSharpTokenNode.Missing(DSharpTokenKind.Identifier, _stream.CurrentPosition), null);
                return new DSharpTypePatternNode(missing, null, null);
            }
            var type = ParseType();
            DSharpTokenNode? designation = null;
            if (_stream.Check(DSharpTokenKind.Identifier))
            {
                designation = _stream.Eat();
            }
            var properties = _stream.Check(DSharpTokenKind.LeftBrace) ? ParsePropertyPattern() : null;
            return new DSharpTypePatternNode(type, designation, properties);
        }

        private DSharpPropertyPatternNode ParsePropertyPattern()
        {
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var subpatterns = ParseSeparatedList(DSharpTokenKind.RightBrace, static p => p.ParseSubpattern());
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(open, subpatterns, close);
        }

        private DSharpSubpatternNode ParseSubpattern()
        {
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var colon = _stream.Expect(DSharpTokenKind.Colon);
            return new(name, colon, ParseExpressionCore());
        }

        private DSharpExpressionNode ParseIsExpression(DSharpExpressionNode expression)
        {
            var isToken = _stream.Eat();
            DSharpTokenNode? notToken = null;
            if (_stream.Check(DSharpTokenKind.NotKeyword))
            {
                notToken = _stream.Eat();
            }
            return new DSharpIsExpressionNode(expression, isToken, notToken, ParsePattern());
        }

        private DSharpExpressionNode ParseSwitchExpression(DSharpExpressionNode expression)
        {
            var switchToken = _stream.Eat();
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var arms = ParseSeparatedList(DSharpTokenKind.RightBrace, static p => p.ParseSwitchArm());
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new DSharpSwitchExpressionNode(expression, switchToken, open, arms, close);
        }

        private DSharpSwitchArmNode ParseSwitchArm()
        {
            var pattern = ParsePattern();
            var arrow = _stream.Expect(DSharpTokenKind.Lambda);
            return new(pattern, arrow, ParseExpressionCore());
        }
        #endregion

        #region Cast
        private DSharpExpressionNode? TryParseCast()
        {
            if (!_stream.Check(DSharpTokenKind.LeftParen))
            {
                return null;
            }
            int start = _stream.Position;
            var open = _stream.Eat();
            if (!IsTypeStart(_stream.CurrentKind))
            {
                _stream.Position = start;
                return null;
            }
            var type = ParseType();
            if (!_stream.Check(DSharpTokenKind.RightParen))
            {
                _stream.Position = start;
                return null;
            }
            var close = _stream.Eat();
            var follower = _stream.CurrentKind;
            if (!DSharpOperatorPrecedence.CanStartExpression(follower))
            {
                _stream.Position = start;
                return null;
            }
            // (a)+b is parenthesized expression, (int)+b is cast
            if (IsSimpleTypeName(type) && IsBinaryContinuation(follower))
            {
                _stream.Position = start;
                return null;
            }
            return new DSharpCastExpressionNode(open, type, close, ParseUnaryExpression());
        }

        private static bool IsSimpleTypeName(DSharpTypeNode type)
            => type is DSharpNameTypeNode { TypeArguments: null, IsPredefined: false, IsVar: false };

        private static bool IsBinaryContinuation(DSharpTokenKind kind) => kind is
            DSharpTokenKind.Plus or DSharpTokenKind.Minus or DSharpTokenKind.Multiply or
            DSharpTokenKind.Divide or DSharpTokenKind.Mod or DSharpTokenKind.And or
            DSharpTokenKind.Or or DSharpTokenKind.Xor or DSharpTokenKind.Less or
            DSharpTokenKind.Greater or DSharpTokenKind.IfNull or DSharpTokenKind.Question or
            DSharpTokenKind.Is or DSharpTokenKind.As or DSharpTokenKind.Equal or DSharpTokenKind.NotEqual;
        #endregion
    }
}
