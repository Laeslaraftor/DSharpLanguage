using DSharpLanguage.Compiler.Diagnostics;
using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax.Nodes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Syntax
{
    public partial class DSharpParser
    {
        #region Entry
        /// <summary>
        /// Parse full source file
        /// </summary>
        public DSharpSyntaxTree ParseCompilationUnit(string source) => ParseCompilationUnit(DSharpSourceLexer.LexSource(source));

        /// <summary>
        /// Parse full source file from lex result
        /// </summary>
        public DSharpSyntaxTree ParseCompilationUnit(DSharpLexResult lexResult) => Parse(lexResult, static p => p.ParseCompilationUnitCore());

        private DSharpCompilationUnitNode ParseCompilationUnitCore()
        {
            var usings = new List<DSharpUsingDirectiveNode>();
            var members = new List<DSharpMemberDeclarationNode>();
            while (!_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                if (_stream.Check(DSharpTokenKind.Using))
                {
                    usings.Add(ParseUsingDirective());
                }
                else if (_stream.Check(DSharpTokenKind.Namespace) && IsFileScopedNamespaceAhead())
                {
                    members.Add(ParseFileScopedNamespace());
                    break;
                }
                else
                {
                    var member = ParseMemberDeclaration(insideType: false, containerName: null);
                    if (member != null)
                    {
                        members.Add(member);
                    }
                }
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            return new(ListNode(usings), ListNode(members));
        }

        private bool IsFileScopedNamespaceAhead()
        {
            int offset = 1;
            while (_stream.Check(DSharpTokenKind.Identifier, offset))
            {
                offset++;
                if (_stream.Check(DSharpTokenKind.Dot, offset))
                {
                    offset++;
                    continue;
                }
                break;
            }
            return _stream.Check(DSharpTokenKind.Semicolon, offset);
        }
        #endregion

        #region Usings and namespaces
        private DSharpUsingDirectiveNode ParseUsingDirective()
        {
            var keyword = _stream.Eat();
            DSharpTokenNode? staticKeyword = null;
            if (_stream.Check(DSharpTokenKind.Static))
            {
                staticKeyword = _stream.Eat();
            }
            var name = ParseQualifiedName();
            var semicolon = ExpectSemicolon();
            return new(keyword, staticKeyword, name, semicolon);
        }

        private DSharpNamespaceDeclarationNode ParseNamespaceDeclaration(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var keyword = _stream.Eat();
            var name = ParseQualifiedName();
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var usings = new List<DSharpUsingDirectiveNode>();
            var members = new List<DSharpMemberDeclarationNode>();
            while (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                if (_stream.Check(DSharpTokenKind.Using))
                {
                    usings.Add(ParseUsingDirective());
                }
                else
                {
                    var member = ParseMemberDeclaration(insideType: false, containerName: null);
                    if (member != null)
                    {
                        members.Add(member);
                    }
                }
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(DSharpSyntaxKind.NamespaceDeclaration, keyword, name, open, ListNode(usings), ListNode(members), close, null);
        }

        private DSharpNamespaceDeclarationNode ParseFileScopedNamespace()
        {
            var keyword = _stream.Eat();
            var name = ParseQualifiedName();
            var semicolon = ExpectSemicolon();
            var usings = new List<DSharpUsingDirectiveNode>();
            var members = new List<DSharpMemberDeclarationNode>();
            while (!_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                if (_stream.Check(DSharpTokenKind.Using))
                {
                    usings.Add(ParseUsingDirective());
                }
                else
                {
                    var member = ParseMemberDeclaration(insideType: false, containerName: null);
                    if (member != null)
                    {
                        members.Add(member);
                    }
                }
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            return new(DSharpSyntaxKind.FileScopedNamespaceDeclaration, keyword, name, null, ListNode(usings), ListNode(members), null, semicolon);
        }

        private DSharpTypeNode ParseQualifiedName()
        {
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            DSharpTypeNode result = new DSharpNameTypeNode(name, null);
            while (_stream.Check(DSharpTokenKind.Dot) && _stream.Check(DSharpTokenKind.Identifier, 1))
            {
                var dot = _stream.Eat();
                var right = _stream.Eat();
                result = new DSharpQualifiedTypeNode(result, dot, new DSharpNameTypeNode(right, null));
            }
            return result;
        }
        #endregion

        #region Members dispatch
        private DSharpMemberDeclarationNode? ParseMemberDeclaration(bool insideType, string? containerName)
        {
            var attributes = ParseAttributeLists();
            var modifiers = ParseModifiers();
            switch (_stream.CurrentKind)
            {
                case DSharpTokenKind.Namespace:
                    return ParseNamespaceDeclaration(attributes, modifiers);
                case DSharpTokenKind.Class or DSharpTokenKind.Struct or DSharpTokenKind.Interface or DSharpTokenKind.Enum:
                    return ParseTypeDeclaration(attributes, modifiers);
                case DSharpTokenKind.Delegate:
                    return ParseDelegateDeclaration(attributes, modifiers);
                case DSharpTokenKind.Tilde:
                    return ParseDestructor(attributes, modifiers);
                case DSharpTokenKind.Implicit or DSharpTokenKind.Explicit:
                    return ParseConversionOperator(attributes, modifiers);
                case DSharpTokenKind.Operator:
                    return ParseOperator(attributes, modifiers, returnType: null);
                case DSharpTokenKind.Event:
                    return ParseEvent(attributes, modifiers);
                case DSharpTokenKind.Identifier when insideType && _stream.Check(DSharpTokenKind.LeftParen, 1):
                    return ParseConstructor(attributes, modifiers);
            }
            if (!IsTypeStart(_stream.CurrentKind))
            {
                _stream.AddDiagnostic(DSharpDiagnostics.Parser.UnexpectedToken(_stream.CurrentKind, _stream.CurrentPosition));
                _stream.SkipTo(DSharpTokenKind.Semicolon, DSharpTokenKind.RightBrace, DSharpTokenKind.Class,
                    DSharpTokenKind.Struct, DSharpTokenKind.Interface, DSharpTokenKind.Enum);
                if (_stream.Check(DSharpTokenKind.Semicolon))
                {
                    _stream.Eat();
                }
                return null;
            }
            var type = ParseType();
            if (_stream.Check(DSharpTokenKind.This))
            {
                return ParseIndexer(attributes, modifiers, type);
            }
            if (_stream.Check(DSharpTokenKind.Operator))
            {
                return ParseOperator(attributes, modifiers, type);
            }
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            if (_stream.Check(DSharpTokenKind.LeftParen) || _stream.Check(DSharpTokenKind.Less))
            {
                return ParseMethod(attributes, modifiers, type, name);
            }
            if (_stream.Check(DSharpTokenKind.LeftBrace) || _stream.Check(DSharpTokenKind.Lambda))
            {
                return ParseProperty(attributes, modifiers, type, name);
            }
            return ParseField(attributes, modifiers, type, name);
        }

        private DSharpSyntaxListNode<DSharpTokenNode> ParseModifiers()
        {
            var modifiers = new List<DSharpTokenNode>();
            while (IsModifier(_stream.CurrentKind))
            {
                modifiers.Add(_stream.Eat());
            }
            return ListNode(modifiers);
        }

        private static bool IsModifier(DSharpTokenKind kind) => kind is
            DSharpTokenKind.Public or DSharpTokenKind.Private or DSharpTokenKind.Protected or DSharpTokenKind.Internal or
            DSharpTokenKind.Static or DSharpTokenKind.Abstract or DSharpTokenKind.Sealed or DSharpTokenKind.Virtual or
            DSharpTokenKind.Override or DSharpTokenKind.ReadOnly or DSharpTokenKind.Unsafe or DSharpTokenKind.Extern or
            DSharpTokenKind.Partial;
        #endregion

        #region Type declarations
        private DSharpTypeDeclarationNode ParseTypeDeclaration(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var keyword = _stream.Eat();
            var kind = keyword.TokenKind switch
            {
                DSharpTokenKind.Struct => DSharpSyntaxKind.StructDeclaration,
                DSharpTokenKind.Interface => DSharpSyntaxKind.InterfaceDeclaration,
                DSharpTokenKind.Enum => DSharpSyntaxKind.EnumDeclaration,
                _ => DSharpSyntaxKind.ClassDeclaration
            };
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var typeParameters = TryParseTypeParameterList();
            DSharpParameterListNode? parameters = null;
            if (_stream.Check(DSharpTokenKind.LeftParen) && kind != DSharpSyntaxKind.EnumDeclaration)
            {
                parameters = ParseParameterList(false);
            }
            var baseList = TryParseBaseList();
            var constraints = ParseConstraintClauses();
            if (kind == DSharpSyntaxKind.EnumDeclaration)
            {
                return ParseEnumBody(attributes, modifiers, keyword, name, baseList, constraints);
            }
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var members = ParseTypeMembers(name.ValueText);
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            DSharpTokenNode? semicolon = null;
            if (_stream.Check(DSharpTokenKind.Semicolon))
            {
                semicolon = _stream.Eat();
            }
            return new(kind, attributes, modifiers, keyword, name, typeParameters, parameters, null,
                baseList, constraints, open, members, close, semicolon);
        }

        private DSharpTypeDeclarationNode ParseEnumBody(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTokenNode keyword,
            DSharpTokenNode name,
            DSharpBaseListNode? baseList,
            DSharpSyntaxListNode<DSharpWhereClauseNode> constraints)
        {
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var members = new List<DSharpMemberDeclarationNode>();
            while (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                var memberAttributes = ParseAttributeLists();
                var memberName = _stream.Expect(DSharpTokenKind.Identifier);
                DSharpTokenNode? equals = null;
                DSharpExpressionNode? value = null;
                if (_stream.Check(DSharpTokenKind.Assign))
                {
                    equals = _stream.Eat();
                    value = ParseExpressionCore();
                }
                members.Add(new DSharpEnumMemberDeclarationNode(memberAttributes, memberName, equals, value));
                if (_stream.Check(DSharpTokenKind.Comma))
                {
                    _stream.Eat();
                }
                else
                {
                    break;
                }
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(DSharpSyntaxKind.EnumDeclaration, attributes, modifiers, keyword, name, null, null, null,
                baseList, constraints, open, ListNode(members), close, null);
        }

        private DSharpTypeDeclarationNode ParseDelegateDeclaration(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var keyword = _stream.Eat();
            var returnType = ParseType();
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var typeParameters = TryParseTypeParameterList();
            var parameters = ParseParameterList(false);
            var constraints = ParseConstraintClauses();
            var semicolon = ExpectSemicolon();
            return new(DSharpSyntaxKind.DelegateDeclaration, attributes, modifiers, keyword, name, typeParameters,
                parameters, returnType, null, constraints, null,
                new DSharpSyntaxListNode<DSharpMemberDeclarationNode>([]), null, semicolon);
        }

        private DSharpSyntaxListNode<DSharpMemberDeclarationNode> ParseTypeMembers(string containerName)
        {
            var members = new List<DSharpMemberDeclarationNode>();
            while (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                var member = ParseMemberDeclaration(insideType: true, containerName);
                if (member != null)
                {
                    members.Add(member);
                }
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            return ListNode(members);
        }

        private DSharpTypeParameterListNode? TryParseTypeParameterList()
        {
            if (!_stream.Check(DSharpTokenKind.Less))
            {
                return null;
            }
            var open = _stream.Eat();
            var parameters = ParseSeparatedList(DSharpTokenKind.Greater, static p => p.ParseTypeParameter());
            var close = _stream.Expect(DSharpTokenKind.Greater);
            return new(open, parameters, close);
        }

        private DSharpTypeParameterNode ParseTypeParameter()
        {
            var attributes = ParseAttributeLists();
            DSharpTokenNode? variance = null;
            if (_stream.CheckAny(DSharpTokenKind.In, DSharpTokenKind.Out))
            {
                variance = _stream.Eat();
            }
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            return new(attributes, variance, name);
        }

        private DSharpBaseListNode? TryParseBaseList()
        {
            if (!_stream.Check(DSharpTokenKind.Colon))
            {
                return null;
            }
            var colon = _stream.Eat();
            var types = ParseSeparatedList(DSharpTokenKind.LeftBrace, static p => p.ParseType(false),
                stopAlsoOn: [DSharpTokenKind.Where]);
            return new(colon, types);
        }

        private DSharpSyntaxListNode<DSharpWhereClauseNode> ParseConstraintClauses()
        {
            var clauses = new List<DSharpWhereClauseNode>();
            while (_stream.Check(DSharpTokenKind.Where))
            {
                clauses.Add(ParseWhereClause());
            }
            return ListNode(clauses);
        }
        #endregion

        #region Members
        private DSharpFieldDeclarationNode ParseField(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTypeNode type,
            DSharpTokenNode firstName)
        {
            var declarators = new List<DSharpVariableDeclaratorNode>();
            var separators = new List<DSharpTokenNode>();
            declarators.Add(ParseVariableDeclarator(firstName));
            while (_stream.Check(DSharpTokenKind.Comma))
            {
                separators.Add(_stream.Eat());
                var name = _stream.Expect(DSharpTokenKind.Identifier);
                declarators.Add(ParseVariableDeclarator(name));
            }
            var declaration = new DSharpVariableDeclarationNode(type, SeparatedList(declarators, separators));
            var semicolon = ExpectSemicolon();
            return new(attributes, modifiers, declaration, semicolon);
        }

        private DSharpVariableDeclaratorNode ParseVariableDeclarator(DSharpTokenNode name)
        {
            DSharpTokenNode? equals = null;
            DSharpExpressionNode? initializer = null;
            if (_stream.Check(DSharpTokenKind.Assign))
            {
                equals = _stream.Eat();
                initializer = ParseExpressionCore();
            }
            return new(name, equals, initializer);
        }

        private DSharpPropertyDeclarationNode ParseProperty(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTypeNode type,
            DSharpTokenNode name)
        {
            DSharpAccessorListNode? accessors = null;
            DSharpTokenNode? arrow = null;
            DSharpExpressionNode? expressionBody = null;
            DSharpTokenNode? equals = null;
            DSharpExpressionNode? initializer = null;
            if (_stream.Check(DSharpTokenKind.LeftBrace))
            {
                accessors = ParseAccessorList();
                if (_stream.Check(DSharpTokenKind.Assign))
                {
                    equals = _stream.Eat();
                    initializer = ParseExpressionCore();
                }
            }
            else
            {
                arrow = _stream.Expect(DSharpTokenKind.Lambda);
                expressionBody = ParseExpressionCore();
            }
            var semicolon = ParsePropertySemicolon(accessors, initializer);
            return new(attributes, modifiers, type, name, accessors, arrow, expressionBody, equals, initializer, semicolon);
        }
        private DSharpTokenNode ParsePropertySemicolon(DSharpAccessorListNode? accessors, DSharpExpressionNode? initializer)
        {
            if (accessors != null && initializer == null)
            {
                return _stream.Check(DSharpTokenKind.Semicolon)
                    ? _stream.Eat()
                    : DSharpTokenNode.Missing(DSharpTokenKind.Semicolon, _stream.CurrentPosition);
            }
            else
            {
                return ExpectSemicolon();
            }
        }

        private DSharpIndexerDeclarationNode ParseIndexer(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTypeNode type)
        {
            var thisKeyword = _stream.Eat();
            var parameters = ParseParameterList(DSharpTokenKind.LeftBracket, DSharpTokenKind.RightBracket, false);
            DSharpAccessorListNode? accessors = null;
            DSharpTokenNode? arrow = null;
            DSharpExpressionNode? expressionBody = null;
            if (_stream.Check(DSharpTokenKind.LeftBrace))
            {
                accessors = ParseAccessorList();
            }
            else if (_stream.Check(DSharpTokenKind.Lambda))
            {
                arrow = _stream.Eat();
                expressionBody = ParseExpressionCore();
            }
            var semicolon = ParsePropertySemicolon(accessors, null);
            return new(attributes, modifiers, type, thisKeyword, parameters, accessors, arrow, expressionBody, semicolon);
        }

        private DSharpMethodDeclarationNode ParseMethod(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTypeNode returnType,
            DSharpTokenNode name)
        {
            var typeParameters = TryParseTypeParameterList();
            var parameters = ParseParameterList(false);
            var constraints = ParseConstraintClauses();
            var (arrow, body, semicolon) = ParseMethodBody();
            return new(attributes, modifiers, returnType, name, typeParameters, parameters, constraints, arrow, body, semicolon);
        }

        private DSharpConstructorDeclarationNode ParseConstructor(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var name = _stream.Eat();
            var parameters = ParseParameterList(false);
            DSharpConstructorInitializerNode? initializer = null;
            if (_stream.Check(DSharpTokenKind.Colon))
            {
                var colon = _stream.Eat();
                var thisOrBase = _stream.Expect(_stream.Check(DSharpTokenKind.Base) ? DSharpTokenKind.Base : DSharpTokenKind.This);
                var arguments = ParseArgumentList(DSharpTokenKind.LeftParen, DSharpTokenKind.RightParen);
                initializer = new(colon, thisOrBase, arguments);
            }
            var (_, body, semicolon) = ParseMethodBody();
            return new(attributes, modifiers, name, parameters, initializer, body, semicolon);
        }

        private DSharpDestructorDeclarationNode ParseDestructor(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var tilde = _stream.Eat();
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            var parameters = ParseParameterList(false);
            var (_, body, semicolon) = ParseMethodBody();
            return new(attributes, modifiers, tilde, name, parameters, body, semicolon);
        }

        private DSharpOperatorDeclarationNode ParseOperator(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers,
            DSharpTypeNode? returnType)
        {
            returnType ??= ParseType();
            var operatorKeyword = _stream.Expect(DSharpTokenKind.Operator);
            var operatorToken = _stream.Eat();
            var parameters = ParseParameterList(false);
            var (arrow, body, semicolon) = ParseMethodBody();
            return new(attributes, modifiers, returnType, operatorKeyword, operatorToken, parameters, arrow, body, semicolon);
        }

        private DSharpConversionOperatorDeclarationNode ParseConversionOperator(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var implicitOrExplicit = _stream.Eat();
            var operatorKeyword = _stream.Expect(DSharpTokenKind.Operator);
            var targetType = ParseType();
            var parameters = ParseParameterList(false);
            var (arrow, body, semicolon) = ParseMethodBody();
            return new(attributes, modifiers, implicitOrExplicit, operatorKeyword, targetType, parameters, arrow, body, semicolon);
        }

        private DSharpEventDeclarationNode ParseEvent(DSharpSyntaxListNode<DSharpAttributeListNode> attributes,
            DSharpSyntaxListNode<DSharpTokenNode> modifiers)
        {
            var eventKeyword = _stream.Eat();
            var type = ParseType();
            var name = _stream.Expect(DSharpTokenKind.Identifier);
            DSharpAccessorListNode? accessors = null;
            if (_stream.Check(DSharpTokenKind.LeftBrace))
            {
                accessors = ParseAccessorList();
            }
            var semicolon = ParsePropertySemicolon(accessors, null);
            return new(attributes, modifiers, eventKeyword, type, name, accessors, semicolon);
        }

        private (DSharpTokenNode? arrow, DSharpSyntaxNode? body, DSharpTokenNode semicolon) ParseMethodBody()
        {
            if (_stream.Check(DSharpTokenKind.LeftBrace))
            {
                var block = ParseBlock();
                var optionalSemicolon = _stream.Check(DSharpTokenKind.Semicolon)
                    ? _stream.Eat()
                    : DSharpTokenNode.Missing(DSharpTokenKind.Semicolon, _stream.CurrentPosition);
                return (null, block, optionalSemicolon);
            }
            if (_stream.Check(DSharpTokenKind.Lambda))
            {
                var arrow = _stream.Eat();
                var expression = ParseExpressionCore();
                return (arrow, expression, ExpectSemicolon());
            }
            return (null, null, ExpectSemicolon());
        }

        private DSharpAccessorListNode ParseAccessorList()
        {
            var open = _stream.Expect(DSharpTokenKind.LeftBrace);
            var accessors = new List<DSharpAccessorDeclarationNode>();
            while (!_stream.Check(DSharpTokenKind.RightBrace) && !_stream.IsEndOfFile)
            {
                int before = _stream.Position;
                var attributes = ParseAttributeLists();
                var modifiers = ParseModifiers();
                var keyword = _stream.Eat();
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
                accessors.Add(new(attributes, modifiers, keyword, arrow, body, semicolon));
                if (_stream.Position == before)
                {
                    _stream.SkipOne();
                }
            }
            var close = _stream.Expect(DSharpTokenKind.RightBrace);
            return new(open, ListNode(accessors), close);
        }

        private DSharpParameterListNode ParseParameterList(DSharpTokenKind openKind, DSharpTokenKind closeKind, bool allowUntyped)
        {
            var open = _stream.Expect(openKind);
            var parameters = ParseSeparatedList(closeKind, p => p.ParseParameter(allowUntyped));
            var close = _stream.Expect(closeKind);
            return new(open, parameters, close);
        }
        #endregion

        #region Attributes
        private DSharpSyntaxListNode<DSharpAttributeListNode> ParseAttributeLists()
        {
            var lists = new List<DSharpAttributeListNode>();
            while (_stream.Check(DSharpTokenKind.LeftBracket))
            {
                var open = _stream.Eat();
                var attributes = ParseSeparatedList(DSharpTokenKind.RightBracket, static p => p.ParseAttribute());
                var close = _stream.Expect(DSharpTokenKind.RightBracket);
                lists.Add(new(open, attributes, close));
            }
            return ListNode(lists);
        }

        private DSharpAttributeNode ParseAttribute()
        {
            var type = ParseTypeName(false);
            DSharpArgumentListNode? arguments = null;
            if (_stream.Check(DSharpTokenKind.LeftParen))
            {
                var open = _stream.Eat();
                var args = ParseSeparatedList(DSharpTokenKind.RightParen, static p => p.ParseAttributeArgument());
                var close = _stream.Expect(DSharpTokenKind.RightParen);
                arguments = new(open, args, close);
            }
            return new(type, arguments);
        }

        private DSharpExpressionNode ParseAttributeArgument()
        {
            if (_stream.Check(DSharpTokenKind.Identifier) && _stream.Check(DSharpTokenKind.Assign, 1))
            {
                var name = _stream.Eat();
                var equals = _stream.Eat();
                var value = ParseExpressionCore();
                return new DSharpMemberInitializerExpressionNode(name, equals, value);
            }
            return ParseExpressionCore();
        }
        #endregion

        #region Extra
        private DSharpSeparatedListNode<T> ParseSeparatedList<T>(DSharpTokenKind closeKind,
            Func<DSharpParser, T> itemParser,
            DSharpTokenKind[]? stopAlsoOn = null) where T : DSharpSyntaxNode
        {
            var items = new List<T>();
            var separators = new List<DSharpTokenNode>();
            while (!_stream.Check(closeKind) && !_stream.IsEndOfFile && !IsStopToken(stopAlsoOn))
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

        private bool IsStopToken(DSharpTokenKind[]? kinds)
        {
            if (kinds == null)
            {
                return false;
            }
            foreach (var kind in kinds)
            {
                if (_stream.Check(kind))
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
