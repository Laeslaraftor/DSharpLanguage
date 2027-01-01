using DSharpLanguage.Compiler.Ast.Nodes;

namespace DSharpLanguage.Compiler
{
    /// <summary>
    /// Exception that was caught by compiler
    /// </summary>
    public class DSharpCompilerException : Exception
    {
        public DSharpCompilerException(string message, AstNode node, Exception? innerException = null) 
            : base(message, innerException)
        {
            _node = node;
        }
        public DSharpCompilerException(string message, IEnumerable<AstNode> nodes, Exception? innerException = null)
            : base(message, innerException)
        {
            Nodes = nodes;
        }

        /// <summary>
        /// Failed to compile node
        /// </summary>
        public AstNode? Node
        {
            get
            {
                if (_node != null)
                {
                    return _node;
                }

                return Nodes?.FirstOrDefault();
            }
        }
        public IEnumerable<AstNode>? Nodes { get; }
        public override string Message
        {
            get
            {
                var result = base.Message;
                var node = Node;

                if (node == null)
                {
                    return result;
                }

                return result + " " + node.Token.ToPositionString();
            }
        }

        private readonly AstNode? _node;
    }
}
