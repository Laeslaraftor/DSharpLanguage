using DSharpLanguage.Compiler.Formatter;
using DSharpLanguage.Runtime;

namespace DSharpLanguage.Compiler.Builders.References
{
    internal class DSharpOperatorReferenceBuilder(IDSharpReferencesProvider referencesProvider, IDSharpOperatorInfo operatorInfo)
        : DSharpParameterizedMemberReferenceBuilder<IDSharpOperatorInfo>(referencesProvider, operatorInfo), IDSharpOperatorReference
    {
        public override DSharpMetadataTokenType MemberType => DSharpMetadataTokenType.Operator;
        public DSharpOperatorType OperatorType => Member.Type;
        public DSharpBinaryOperator? BinaryOperator => Member.BinaryOperator;
        public DSharpUnaryOperator? UnaryOperator => Member.UnaryOperator;

        protected override void WriteImpl(IDSharpAssembly assembly, Stream stream) => DSharpReferenceFormatter.WriteOperator(assembly, this, stream);
    }
}
