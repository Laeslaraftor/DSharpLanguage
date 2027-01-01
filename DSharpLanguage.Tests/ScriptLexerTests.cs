using DSharpLanguage.Compiler.Ast;
using DSharpLanguage.Compiler.Ast.Nodes;
using DSharpLanguage.Compiler.Lexer;

namespace DSharpLanguage.Tests
{
    internal class ScriptLexerTests
    {
        public const string ScriptPathTemplate = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\{0}.txt";
        public const string SimpleScriptPath = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\SimpleScriptExample.txt";
        public const string ExpressionsScriptPath = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\ExpressionsScript.txt";
        public const string MathScriptPath = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\MathScript.txt";
        public const string TypeDetectionScriptPath = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\TypeDetectionScript.txt";
        public const string CapturingTestPath = @"F:\Projects\DialogMaker\DSharpLanguage.Tests\CodeExample\CapturingTest.txt";

        [Test]
        public static void Tokenize()
        {
            var lexer = GetLexer();

            foreach (var token in lexer.Tokens)
            {
                Console.WriteLine(token);
            }
        }
        [Test]
        public static void ParseProgram()
        {
            var lexer = GetLexer();
            var program = DSharpAstParser.ParseScript("Example", lexer);

            Console.WriteLine(program.ToString());
            Console.WriteLine();
            Console.WriteLine("Functions:");

            foreach (var statement in program.Statements)
            {
                if (statement is InvokableStatementNode invokableStatement)
                {
                    Console.WriteLine(invokableStatement.ToString().Trim());
                    Console.WriteLine();
                }
            }
        }

        private static DSharpLexer GetLexer()
        {
            var script = File.ReadAllText(MathScriptPath);
            DSharpLexer lexer = new();
            lexer.Tokenize(script);

            return lexer;
        }
    }
}
