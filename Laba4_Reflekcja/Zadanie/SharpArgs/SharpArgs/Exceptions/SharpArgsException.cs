namespace SharpArgs.Exceptions;

// Minimalna klasa bazowa wyjątków dla tego przykładu.
public abstract class SharpArgsException : Exception
{
    protected SharpArgsException(string message)
        : base(message)
    {
    }
}
