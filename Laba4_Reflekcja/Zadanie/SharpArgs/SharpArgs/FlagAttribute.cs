namespace SharpArgs;

// Krótka forma ma typ char: 'v' oznacza flagę -v.
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class FlagAttribute : Attribute
{
    public string Id { get; }
    public char Short { get; }
    public string? Long { get; set; }
    public string? Help { get; set; }

    public FlagAttribute(string id, char shortForm)
    {
        Id = id;
        Short = shortForm;
    }
}
