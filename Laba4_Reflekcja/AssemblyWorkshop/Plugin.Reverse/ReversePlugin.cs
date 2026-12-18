using Plugin.Common;

namespace Plugin.Reverse;

// Publiczna, konkretna klasa z domyślnym konstruktorem bez parametrów.
public class ReversePlugin : ITextPlugin
{
    public string ApplyOperation(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        // Odwracamy elementy UTF-16. W ćwiczeniu używamy tekstu ASCII.
        char[] characters = input.ToCharArray();
        Array.Reverse(characters);
        return new string(characters);
    }
}
