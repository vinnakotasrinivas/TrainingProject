namespace DotNet11.Core.Platform;

public static class SequenceIndexer
{
    /// <summary>
    /// C# 15 extension indexer. Callers write <c>values[1]</c> even though
    /// <see cref="IEnumerable{T}"/> has no indexer of its own.
    /// <see cref="Enumerable.ElementAt{TSource}(IEnumerable{TSource}, int)"/>
    /// walks the sequence, so this is fine for a short list and a poor fit
    /// for a hot path.
    /// </summary>
    extension<T>(IEnumerable<T> values)
    {
        public T this[int index] => values.ElementAt(index);
    }
}
