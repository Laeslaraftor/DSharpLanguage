using DSharpLanguage.Runtime;
using DSharpLanguage.Runtime.Executor;
using DSharpLanguage.Runtime.Executor.TypesInfo;

namespace DSharpLanguage.Example
{
    public unsafe class StandardExternalMethodsProvider : IDSharpExternalMethodsProvider
    {
        public DSharpExternalMethod? GetMethod(IDSharpMethodInfo methodInfo)
        {
            //if (methodInfo.Name == "WriteLine" && methodInfo.DeclaringType.Name == "Console")
            //{
            //    return ConsoleWriteLine;
            //}

            throw new NotImplementedException();
        }

        private static DSharpLiteralValue? ConsoleWriteLine(DSharpObject* instance,
                                                            DSharpRuntimeMethodInfo* methodInfo,
                                                            UnmanagedArray<DSharpRuntimeTypeInfo> genericParameters,
                                                            UnmanagedArray<DSharpExecutionLocalVariable> arguments)
        {
            if (arguments.Length > 0)
            {
                var textArg = arguments[0];
                var stringInstance = *(DSharpObject**)textArg.Buffer.StackPointer;
                string text = DSharpObjectConverter.ToString(stringInstance);

                Console.WriteLine(text);
            }

            return null;
        }
    }
}
