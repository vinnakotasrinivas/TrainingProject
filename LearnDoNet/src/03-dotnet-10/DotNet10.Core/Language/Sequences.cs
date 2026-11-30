namespace DotNet10.Language;

public static class Sequences
{
    /// <summary>
    /// C# 14 extension members. <c>At</c> and <c>CountItems</c> are called on
    /// any <see cref="IEnumerable{T}"/>. An extension indexer (<c>values[1]</c>)
    /// is a C# 15 feature, so this path uses a method.
    /// </summary>
    extension<T>(IEnumerable<T> values)
    {
        public T At(int index) => values.ElementAt(index);

        public int CountItems => values.Count();
    }
}
