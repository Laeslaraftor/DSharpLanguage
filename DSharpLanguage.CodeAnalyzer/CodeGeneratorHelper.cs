using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace DSharpLanguage.CodeAnalyzer
{
    internal static class CodeGeneratorHelper
    {
        public const string Tab = "    ";
        public const string ImmutableArrayFullName = "global::System.Collections.Immutable.ImmutableArray";
        public const string ReadOnlyDictionaryFullName = "global::System.Collections.ObjectModel.ReadOnlyDictionary";
        public const string DictionaryFullName = "global::System.Collections.Generic.Dictionary";
        public const string OperationEnumFullName = "global::DSharpLanguage.Runtime.DSharpBytecodeOperation";
        public const string ExecutorAttributeFullName = "global::DSharpLanguage.Runtime.ExecutorAttribute";
        public const string InfoStructFullName = "global::DSharpLanguage.Runtime.Executor.Bytecode.DSharpOperationExecutorInfo";
        public const string NameAttributeFullName = "global::DSharpLanguage.CodeAnalyzer.NameAttribute";
        public const string IgnoreAttributeFullName = "global::DSharpLanguage.CodeAnalyzer.IgnoreAttribute";

        private static readonly Dictionary<string, string> _generatedTypes = [];

        public static string GetIndent(int indent)
        {
            string result = string.Empty;

            for (int i = 0; i < indent; i++)
            {
                result += Tab;
            }

            return result;
        }
        public static void AddGeneratedType(string shortName, string fullName)
        {
            lock (_generatedTypes)
            {
                if (!_generatedTypes.ContainsKey(shortName))
                {
                    _generatedTypes.Add(shortName, fullName);
                }
            }
        }
        public static bool IsTypeGenerated(string shortName)
        {
            lock (_generatedTypes)
            {
                return _generatedTypes.ContainsKey(shortName);
            }
        }
        public static bool TryGetGeneratedType(string shortName, [NotNullWhen(true)] out string? fullName)
        {
            lock (_generatedTypes)
            {
                return _generatedTypes.TryGetValue(shortName, out fullName);
            }
        }
    }
}
