namespace SharpArgs.Exceptions;

public sealed class InvalidTypeException : SharpArgsException
{
    public InvalidTypeException(string propertyName, Type actualType, Type expectedType)
        : base($"Właściwość '{propertyName}' ma typ {actualType.Name}; wymagany typ: {expectedType.Name}.")
    {
    }
}
