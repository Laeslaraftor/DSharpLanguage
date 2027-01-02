using System;
using System.Collections.Generic;
using System.Text;

namespace DSharpLanguage.Compiler.Symbols
{
    /// <summary>
    /// Unique key of type declaration: namespace + nested type chain + name + arity.
    /// Two declarations with same key are partial parts of one type.
    /// </summary>
    public readonly struct DSharpDeclarationKey(string @namespace, string containingTypePath, string name, int arity)
        : IEquatable<DSharpDeclarationKey>
    {
        public string Namespace { get; } = @namespace;
        public string ContainingTypePath { get; } = containingTypePath;
        public string Name { get; } = name;
        public int Arity { get; } = arity;

        /// <summary>
        /// Metadata-style name: Namespace.Outer.Inner.Name`arity
        /// </summary>
        public string MetadataName
        {
            get
            {
                var result = Name;
                if (Arity > 0)
                {
                    result += "`" + Arity;
                }
                if (ContainingTypePath.Length > 0)
                {
                    result = ContainingTypePath + "." + result;
                }
                if (Namespace.Length > 0)
                {
                    result = Namespace + "." + result;
                }
                return result;
            }
        }

        public bool Equals(DSharpDeclarationKey other) =>
            Namespace == other.Namespace &&
            ContainingTypePath == other.ContainingTypePath &&
            Name == other.Name &&
            Arity == other.Arity;

        public override bool Equals(object? obj) => obj is DSharpDeclarationKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Namespace, ContainingTypePath, Name, Arity);
        public override string ToString() => MetadataName;

        public static bool operator ==(DSharpDeclarationKey l, DSharpDeclarationKey r) => l.Equals(r);
        public static bool operator !=(DSharpDeclarationKey l, DSharpDeclarationKey r) => !l.Equals(r);
    }
}
