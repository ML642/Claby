using Plugin.Common;

namespace Plugin.Rot13;

// ROT13 przesuwa litery alfabetu łacińskiego o 13 pozycji.
// Spacje, cyfry, znaki interpunkcyjne i pozostałe znaki pozostają bez zmian.
public class Rot13Plugin : ITextPlugin
{
    public string ApplyOperation(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        char[] characters = input.ToCharArray();

        for (int index = 0; index < characters.Length; index++)
        {
            char character = characters[index];

            if (character >= 'a' && character <= 'z')
            {
                characters[index] = (char)('a' + (character - 'a' + 13) % 26);
            }
            else if (character >= 'A' && character <= 'Z')
            {
                characters[index] = (char)('A' + (character - 'A' + 13) % 26);
            }
        }

        return new string(characters);
    }
}
