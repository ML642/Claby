using SharpArgs;
using SharpArgs.Exceptions;

Console.WriteLine("=== SharpArgs: przykład ValidateFlags ===");

ShowValidation("1. Poprawna konfiguracja", new ValidOptions());
ShowValidation("2. Flaga na właściwości int", new InvalidTypeOptions());
ShowValidation("3. Dwie flagi z krótką formą v", new DuplicateShortOptions());

static void ShowValidation(string title, SharpOptions options)
{
    Console.WriteLine($"\n--- {title} ---");

    try
    {
        options.ValidateFlags();
        Console.WriteLine("OK: konfiguracja flag jest poprawna.");
    }
    catch (SharpArgsException exception)
    {
        Console.WriteLine($"{exception.GetType().Name}: {exception.Message}");
    }
}

public sealed class ValidOptions : SharpOptions
{
    [Flag("verbose", 'v', Long = "verbose", Help = "Pokaż dodatkowe informacje.")]
    public bool Verbose { get; set; }

    [Flag("help", 'h', Long = "help")]
    public bool Help { get; set; }

    // Brak [Flag]: ta właściwość nie musi mieć typu bool.
    public string FileName { get; set; } = string.Empty;
}

public sealed class InvalidTypeOptions : SharpOptions
{
    [Flag("count", 'c')]
    public int Count { get; set; }
}

public sealed class DuplicateShortOptions : SharpOptions
{
    [Flag("verbose", 'v')]
    public bool Verbose { get; set; }

    [Flag("version", 'v')]
    public bool Version { get; set; }
}
