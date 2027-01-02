using System.Collections.Immutable;
using System.Runtime.CompilerServices;

namespace DSharpLanguage.Compiler
{
    internal static class Extensions
    {
#if NETSTANDARD2_1
        extension(char)
        {
            public static bool IsBetween(char c, char minInclusive, char maxInclusive) =>
                (uint)(c - minInclusive) <= (uint)(maxInclusive - minInclusive);
            public static bool IsAsciiDigit(char c) => IsBetween(c, '0', '9');
        }
        extension<T>(ReadOnlySpan<T> span)
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool Contains(T item) => IndexOf(span, item) >= 0;
            public int IndexOf(T item)
            {
                for (int i = 0; i < span.Length; i++)
                {
                    if (EqualityComparer<T>.Default.Equals(span[i], item))
                    {
                        return i;
                    }
                }

                return -1;
            }
        }
        extension<T>(IReadOnlyList<T> list)
        {
            public ImmutableArray<T> ToImmutableArray() => [.. list];
        }
        extension<T>(IEnumerable<T> enumerable)
        {
            public ImmutableArray<T> ToImmutableArray()
            {
                return [.. enumerable];
            }
        }
#endif
        extension<T>(ImmutableArray<T> items)
        {
            public ImmutableArray<TCast> Cast<TCast>(Func<T, TCast> cast)
            {
                TCast[] newItems = new TCast[items.Length];

                for (int i = 0; i < items.Length; i++)
                {
                    newItems[i] = cast(items[i]);
                }

                return ImmutableArray.Create(newItems);
            }
        }
    }
}
