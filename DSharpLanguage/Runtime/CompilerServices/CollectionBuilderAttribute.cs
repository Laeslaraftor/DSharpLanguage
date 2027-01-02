namespace System.Runtime.CompilerServices
{
#if NETSTANDARD2_1_OR_GREATER
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface | AttributeTargets.Struct, Inherited = false)]
    internal sealed class CollectionBuilderAttribute(Type type, string methodName) : Attribute
    {
        public Type Type { get; } = type;
        public string MethodName { get; } = methodName;
    }
#endif
}
