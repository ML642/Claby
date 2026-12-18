namespace SharpArgs.Exceptions;

public sealed class DuplicateValuesException<T> : SharpArgsException
{
    public IReadOnlyList<T> Values { get; }

    public DuplicateValuesException(IEnumerable<T> values)
        : this(values.ToArray())
    {
    }

    private DuplicateValuesException(T[] values)
        : base($"Powtórzone krótkie formy flag: {string.Join(", ", values)}.")
    {
        Values = Array.AsReadOnly(values);
    }
}
