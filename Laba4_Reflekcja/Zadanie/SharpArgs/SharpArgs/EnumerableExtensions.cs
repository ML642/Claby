namespace SharpArgs;

// Pomocnicza implementacja dla samodzielnego przykładu.
// W projekcie startowym z uczelni można użyć dostarczonego FindDuplicates<T>.
internal static class EnumerableExtensions
{
    public static IEnumerable<T> FindDuplicates<T>(this IEnumerable<T> values)
    {
        return values
            .GroupBy(value => value)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);
    }
}
