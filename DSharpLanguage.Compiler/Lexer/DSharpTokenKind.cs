using DSharpLanguage.CodeAnalyzer;

namespace DSharpLanguage.Compiler.Lexer
{
    /// <summary>
    /// Kind of syntax token. Keywords are contiguous (Var..NotKeyword) for fast range checks
    /// </summary>
    [GenerateInformation(EnumValuesInformation.Full)]
    public enum DSharpTokenKind : byte
    {
        #region Keywords

        [Keyword("var")]
        Var,
        [Keyword("return")]
        Return,
        [Keyword("yield")]
        Yield,
        [Keyword("if")]
        If,
        [Keyword("else")]
        Else,
        [Keyword("switch")]
        Switch,
        [Keyword("case")]
        Case,
        [Keyword("default")]
        Default,
        [Keyword("do")]
        Do,
        [Keyword("while")]
        While,
        [Keyword("for")]
        For,
        [Keyword("foreach")]
        Foreach,
        [Keyword("break")]
        Break,
        [Keyword("continue")]
        Continue,
        [Keyword("await")]
        Await,
        [Keyword("extern")]
        Extern,
        [Keyword("static")]
        Static,
        [Keyword("partial")]
        Partial,
        [Keyword("where")]
        Where,
        [Keyword("notnull")]
        NotNull,
        [Keyword("readonly")]
        ReadOnly,
        [Keyword("struct")]
        Struct,
        [Keyword("class")]
        Class,
        [Keyword("interface")]
        Interface,
        [Keyword("enum")]
        Enum,
        [Keyword("unsafe")]
        Unsafe,
        [Keyword("operator")]
        Operator,
        [Keyword("implicit")]
        Implicit,
        [Keyword("explicit")]
        Explicit,
        [Keyword("as")]
        As,
        [Keyword("is")]
        Is,
        [Keyword("in")]
        In,
        [Keyword("ref")]
        Ref,
        [Keyword("out")]
        Out,
        [Keyword("params")]
        Params,
        [Keyword("void")]
        Void,
        [Keyword("object")]
        Object,
        [Keyword("string")]
        String,
        [Keyword("char")]
        Char,
        [Keyword("int")]
        Int,
        [Keyword("uint")]
        UInt,
        [Keyword("long")]
        Long,
        [Keyword("ulong")]
        ULong,
        [Keyword("nint")]
        Nint,
        [Keyword("nuint")]
        Nuint,
        [Keyword("short")]
        Short,
        [Keyword("ushort")]
        UShort,
        [Keyword("byte")]
        Byte,
        [Keyword("sbyte")]
        SByte,
        [Keyword("decimal")]
        Decimal,
        [Keyword("double")]
        Double,
        [Keyword("float")]
        Float,
        [Keyword("bool")]
        Bool,
        [Keyword("delegate")]
        Delegate,
        [Keyword("event")]
        Event,
        [Keyword("get")]
        Get,
        [Keyword("set")]
        Set,
        [Keyword("add")]
        Add,
        [Keyword("remove")]
        Remove,
        [Keyword("new")]
        New,
        [Keyword("stackalloc")]
        Stackalloc,
        [Keyword("throw")]
        Throw,
        [Keyword("namespace")]
        Namespace,
        [Keyword("using")]
        Using,
        [Keyword("lock")]
        Lock,
        [Keyword("this")]
        This,
        [Keyword("base")]
        Base,
        [Keyword("nameof")]
        NameOf,
        [Keyword("typeof")]
        TypeOf,
        [Keyword("sizeof")]
        SizeOf,
        [Keyword("public")]
        Public,
        [Keyword("private")]
        Private,
        [Keyword("protected")]
        Protected,
        [Keyword("internal")]
        Internal,
        [Keyword("virtual")]
        Virtual,
        [Keyword("abstract")]
        Abstract,
        [Keyword("sealed")]
        Sealed,
        [Keyword("override")]
        Override,
        [Keyword("try")]
        Try,
        [Keyword("catch")]
        Catch,
        [Keyword("finally")]
        Finally,
        [Keyword("not")]
        NotKeyword,

        #endregion

        #region Literals

        /// <summary>
        /// true keyword. Token value contains boolean literal
        /// </summary>
        [Keyword("true")]
        True,
        /// <summary>
        /// false keyword. Token value contains boolean literal
        /// </summary>
        [Keyword("false")]
        False,
        /// <summary>
        /// null keyword. Token value contains null literal
        /// </summary>
        [Keyword("null")]
        Null,

        /// <summary>
        /// Number literal. Token value contains parsed number or null when number is invalid
        /// </summary>
        NumberLiteral,
        /// <summary>
        /// String literal (regular or verbatim). Token value contains unescaped string
        /// </summary>
        StringLiteral,
        /// <summary>
        /// Char literal. Token value contains char
        /// </summary>
        CharLiteral,
        /// <summary>
        /// Identifier (regular or @verbatim). Token value contains name without @
        /// </summary>
        Identifier,

        #endregion

        #region Operators

        /// <summary>
        /// =
        /// </summary>
        Assign,
        /// <summary>
        /// ??=
        /// </summary>
        AssignIfNull,
        /// <summary>
        /// ??
        /// </summary>
        IfNull,
        /// <summary>
        /// +
        /// </summary>
        Plus,
        /// <summary>
        /// 
        /// -</summary>
        Minus,
        /// <summary>
        /// *
        /// </summary>
        Multiply,
        /// <summary>
        /// /
        /// </summary>
        Divide,
        /// <summary>
        /// %
        /// </summary>
        Mod,
        /// <summary>
        /// &lt;&lt;
        /// </summary>
        ShiftLeft,
        /// <summary>
        /// &gt;&gt;. Never produced by lexer (generics closing), parser combines two Greater tokens
        /// </summary>
        ShiftRight,
        /// <summary>
        /// ^
        /// </summary>
        Xor,
        /// <summary
        /// >==
        /// </summary>
        Equal,
        /// <summary>
        /// !=
        /// </summary>
        NotEqual,
        /// <summary>
        /// &lt;
        /// </summary>
        Less,
        /// <summary>
        /// &gt;
        /// </summary>
        Greater,
        /// <summary>
        /// &lt;=
        /// </summary>
        LessEqual,
        /// <summary>
        /// &gt;=
        /// </summary>
        GreaterEqual,
        /// <summary>
        /// &amp;&amp;
        /// </summary>
        LogicalAnd,
        /// <summary>
        /// ||
        /// </summary>
        LogicalOr,
        /// <summary>
        /// &amp;
        /// </summary>
        And,
        /// <summary>
        /// |
        /// </summary>
        Or,
        /// <summary>
        /// !
        /// </summary>
        Not,
        /// <summary>
        /// ++
        /// </summary>
        Increment,
        /// <summary>
        /// --
        /// </summary>
        Decrement,
        /// <summary>
        /// +=
        /// </summary>
        PlusAssign,
        /// <summary>
        /// -=
        /// </summary>
        MinusAssign,
        /// <summary>
        /// /=
        /// </summary>
        DivideAssign,
        /// <summary>
        /// *=
        /// </summary>
        MultiplyAssign,
        /// <summary>
        /// %=
        /// </summary>
        ModAssign,
        /// <summary>
        /// |=
        /// </summary>
        OrAssign,
        /// <summary>
        /// &amp;=
        /// </summary>
        AndAssign,
        /// <summary>
        /// ^=
        /// </summary>
        XorAssign,
        /// <summary>
        /// =&gt;
        /// </summary>
        Lambda,
        /// <summary>
        /// -&gt;
        /// </summary>
        Arrow,

        #endregion

        #region Punctuation

        /// <summary>
        /// (
        /// </summary>
        LeftParen,
        /// <summary>
        /// )
        /// </summary>
        RightParen,
        /// <summary>
        /// {
        /// </summary>
        LeftBrace,
        /// <summary>
        /// }
        /// </summary>
        RightBrace,
        /// <summary>
        /// [
        /// </summary>
        LeftBracket,
        /// <summary>
        /// ]
        /// </summary>
        RightBracket,
        /// <summary>
        /// ,
        /// </summary>
        Comma,
        /// <summary>
        /// .
        /// </summary>
        Dot,
        /// <summary>
        /// ;
        /// </summary>
        Semicolon,
        /// <summary>
        /// :
        /// </summary>
        Colon,
        /// <summary>
        /// ?
        /// </summary>
        Question,
        /// <summary>
        /// ?.
        /// </summary>
        QuestionDot,
        /// <summary>
        /// ~
        /// </summary>
        Tilde,

        #endregion

        #region Special

        /// <summary>
        /// Unknown character. Always paired with diagnostic
        /// </summary>
        BadToken,
        /// <summary>
        /// End of source text. Always last token
        /// </summary>
        EndOfFile

        #endregion
    }
}
