namespace Workshop.TextTools;

// Typ publiczny: aplikacja może korzystać z niego przez odwołanie do biblioteki.
public static class TextOperations
{
    // Prosty przykład wywołania kodu z innego zestawu.
    // Odwracamy elementy UTF-16; w ćwiczeniu używamy tekstu ASCII.
    public static string Reverse(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        char[] characters = input.ToCharArray();
        Array.Reverse(characters);

        return new string(characters);
    }
}
