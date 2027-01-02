#if NETSTANDARD2_1_OR_GREATER

using System.Runtime.CompilerServices;

namespace System.Collections.Immutable
{
    internal static class ImmutableArrayBuilder
    {
        internal static ImmutableArray<T> Create<T>(ReadOnlySpan<T> items)
        {
            if (items.Length == 0)
            {
                return default;
            }

            return new(items.ToArray());
        }
    }
    public static class ImmutableArray
    {
        public static ImmutableArray<T> Create<T>() => default;
        public static ImmutableArray<T> Create<T>(T item1) => new([item1]);
        public static ImmutableArray<T> Create<T>(T item1, T item2) => new([item1, item2]);
        public static ImmutableArray<T> Create<T>(params T[] items) => new(items);
        public static ImmutableArray<T> Create<T>(ReadOnlySpan<T> items)
        {
            if (items.Length == 0)
            {
                return default;
            }

            return new(items.ToArray());
        }

        public static ImmutableArray<T>.Builder CreateBuilder<T>() => [];
        public static ImmutableArray<T>.Builder CreateBuilder<T>(int capacity) => [with(capacity)];
    }
    [CollectionBuilder(typeof(ImmutableArray), nameof(ImmutableArray.Create))]
    public readonly struct ImmutableArray<T>(T[] items) : IEnumerable<T>
    {
        public T this[int index] => _items[index];
        public int Length => _items?.Length ?? 0;
        public bool IsDefault => _items == null;
        public bool IsDefaultOrEmpty => _items == null || _items.Length == 0;

        private readonly T[] _items = items;

        public IEnumerator<T> GetEnumerator()
        {
            foreach (var item in _items)
            {
                yield return item;
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #region Static

        public static readonly ImmutableArray<T> Empty = new([]);

        #endregion

        #region Classes

        public class Builder : List<T>
        {
            public Builder()
            {
            }
            public Builder(int capacity) : base(capacity)
            {
            }

            public ImmutableArray<T> ToImmutable() => new([.. this]);
        }

        #endregion
    }
}

#endif