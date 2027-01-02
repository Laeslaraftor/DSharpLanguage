using DSharpLanguage.CodeAnalyzer;

namespace DSharpLanguage.Compiler.Syntax
{
    /// <summary>
    /// Kind of syntax node
    /// </summary>
    [GenerateInformation(EnumValuesInformation.OnlyValues)]
    public enum DSharpSyntaxKind
    {
        #region Infrastructure

        Token,
        List,
        SeparatedList,
        TypeParameterList,
        BaseList,
        AccessorList,
        CompilationUnit,

        #endregion

        #region Types

        NameType,
        QualifiedType,
        ArrayType,
        NullableType,
        PointerType,
        TypeArgumentList,
        ArrayRankSpecifier,
        TypeParameter,

        #endregion

        #region Expressions

        LiteralExpression,
        IdentifierExpression,
        GenericNameExpression,
        MemberAccessExpression,
        ConditionalAccessExpression,
        PointerAccessExpression,
        InvocationExpression,
        ElementAccessExpression,
        ArgumentList,
        ParenthesizedExpression,
        CastExpression,
        PrefixUnaryExpression,
        PostfixUnaryExpression,
        BinaryExpression,
        AssignmentExpression,
        NullCoalescingExpression,
        ConditionalExpression,
        IsExpression,
        AsExpression,
        SwitchExpression,
        SwitchExpressionArm,
        LambdaExpression,
        AnonymousMethodExpression,
        ObjectCreationExpression,
        ArrayCreationExpression,
        CollectionExpression,
        InitializerExpression,
        MemberInitializerExpression,
        TypeOfExpression,
        NameOfExpression,
        SizeOfExpression,
        ThisExpression,
        BaseExpression,
        ThrowExpression,
        RefExpression,
        OutExpression,
        DeclarationExpression,

        #endregion

        #region Patterns

        LiteralPattern,
        TypePattern,
        DiscardPattern,
        PropertyPattern,
        PropertyPatternClause,
        Subpattern,

        #endregion

        #region Declarations

        FileScopedNamespaceDeclaration,
        VariableDeclaration,
        DelegateDeclaration,
        VariableDeclarator,
        FieldDeclaration,
        PropertyDeclaration,
        IndexerDeclaration,
        MethodDeclaration,
        ConstructorDeclaration,
        DestructorDeclaration,
        OperatorDeclaration,
        ConversionOperatorDeclaration,
        EventDeclaration,
        EnumMemberDeclaration,
        AccessorDeclaration,
        EnumDeclaration,
        NamespaceDeclaration,
        StructDeclaration,
        InterfaceDeclaration,
        ClassDeclaration,

        ConstructorInitializer,

        #endregion

        #region Statements

        Block,
        EmptyStatement,
        LocalDeclarationStatement,
        ExpressionStatement,
        IfStatement,
        WhileStatement,
        DoWhileStatement,
        ForStatement,
        ForEachStatement,
        TryStatement,
        CatchClause,
        FinallyClause,
        LockStatement,
        UnsafeStatement,
        UsingStatement,
        ReturnStatement,
        YieldReturnStatement,
        YieldBreakStatement,
        BreakStatement,
        ContinueStatement,
        ThrowStatement,
        SwitchStatement,
        SwitchSection,
        LocalFunctionStatement,
        UsingDirective,

        #endregion

        #region Shared

        Parameter,
        ParameterList,
        WhereClause,
        AttributeList,
        Attribute,

        #endregion
    }
}
