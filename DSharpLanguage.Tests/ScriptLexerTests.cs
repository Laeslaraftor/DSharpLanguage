using DSharpLanguage.Compiler.Lexer;
using DSharpLanguage.Compiler.Syntax;

namespace DSharpLanguage.Tests
{
    internal class ScriptLexerTests
    {
        public const string ScriptPathTemplate = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\{0}.txt";
        public const string SimpleScriptPath = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\SimpleScriptExample.txt";
        public const string ExpressionsScriptPath = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\ExpressionsScript.txt";
        public const string MathScriptPath = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\MathScript.txt";
        public const string StandardLibTestProgramPath = @"F:\Projects\DSharpLanguage\DSharpLanguage\StandardLibrary\Test\Program.cs";
        public const string TypeDetectionScriptPath = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\TypeDetectionScript.txt";
        public const string CapturingTestPath = @"F:\Projects\DSharpLanguage\DSharpLanguage.Tests\CodeExample\CapturingTest.txt";

        [Test]
        public static void Tokenize()
        {
            var lexer = GetLexer();

            if (lexer.Diagnostics.Count > 0)
            {
                Console.WriteLine("Diagnostics:");

                foreach (var message in lexer.Diagnostics)
                {
                    Console.WriteLine(message);
                }

                Console.WriteLine();
            }

            Console.WriteLine("Tokens:");

            foreach (var token in lexer.Tokens)
            {
                Console.WriteLine(token);
            }
        }
        [Test]
        public static void ParseProgram()
        {
            var lexer = GetLexer();
            var tree = DSharpParser.Parse(lexer);

            Console.WriteLine(tree);

            if (tree.Diagnostics.Count > 0)
            {
                Console.WriteLine("Diagnostics:");

                foreach (var message in tree.Diagnostics)
                {
                    Console.WriteLine(message.ToString(lexer.Source));
                }

                Console.WriteLine();
            }
            if (tree.Tokens.Count > 0)
            {
                Console.WriteLine("Tokens:");

                foreach (var token in tree.Tokens)
                {
                    Console.WriteLine(token);
                }

                Console.WriteLine();
            }            

            Console.WriteLine("Full file: ");
            Console.WriteLine(tree.ToFullString());
        }

        private static DSharpLexResult GetLexer()
        {
            return DSharpSourceLexer.LexFile(StandardLibTestProgramPath);
        }
    }
}
