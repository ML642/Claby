using System.Reflection;
using System.Runtime.Loader;
using Plugin.Common;

namespace Plugin.Host;

internal static class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== System pluginów: wspólny kontrakt i osobne konteksty ===");

        string input = args.Length == 0 ? "Hello, World!" : string.Join(" ", args);
        Assembly contractAssembly = typeof(ITextPlugin).Assembly;

        Console.WriteLine($"Tekst wejściowy: {input}");
        Console.WriteLine($"Kontrakt: {contractAssembly.GetName().Name}");
        Console.WriteLine($"Kontekst kontraktu: {AssemblyLoadContext.GetLoadContext(contractAssembly)?.Name}");

        // Host zna ścieżki DLL, ale nie odwołuje się do klas ReversePlugin itd.
        string[] pluginPaths =
        {
            Path.Combine("Plugins", "Reverse", "Plugin.Reverse.dll"),
            Path.Combine("Plugins", "Rot13", "Plugin.Rot13.dll"),
            Path.Combine("Plugins", "Figgle", "Plugin.Figgle.dll")
        };

        foreach (string pluginPath in pluginPaths)
        {
            Console.WriteLine($"\n--- {Path.GetFileNameWithoutExtension(pluginPath)} ---");
            string result = ApplyPluginOperation(input, pluginPath);
            Console.WriteLine("Wynik:");
            Console.WriteLine(result);
        }
    }

    private static string ApplyPluginOperation(string input, string pluginPath)
    {
        // 1. Szukamy pliku względem katalogu aplikacji, niezależnie od katalogu roboczego.
        string fullPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, pluginPath));

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                "Brak pluginu. Uruchom dotnet run --project .\\Plugin.Host z katalogu AssemblyWorkshop.",
                fullPath);
        }

        // 2. Tworzymy nowy kontekst; konstruktor przygotowuje resolver zależności.
        PluginLoadContext context = new PluginLoadContext(fullPath);

        try
        {
            // 3. Ładujemy główny zestaw pluginu.
            Assembly pluginAssembly = context.LoadFromAssemblyPath(fullPath);

            // 4. Szukamy jednej publicznej, konkretnej klasy implementującej wspólny kontrakt.
            // Single zgłosi wyjątek, jeśli pasujących typów będzie zero lub więcej niż jeden.
            Type pluginType = pluginAssembly.ExportedTypes.Single(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.ContainsGenericParameters &&
                typeof(ITextPlugin).IsAssignableFrom(type));

            Console.WriteLine($"Typ pluginu: {pluginType.FullName}");
            Console.WriteLine($"Kontekst pluginu: {AssemblyLoadContext.GetLoadContext(pluginAssembly)?.Name}");

            // 5. Tworzymy obiekt przez publiczny konstruktor bez parametrów.
            ITextPlugin plugin = Activator.CreateInstance(pluginType) as ITextPlugin
                ?? throw new InvalidOperationException("Nie udało się utworzyć obiektu ITextPlugin.");

            // 6. Wywołujemy zwykłą metodę interfejsu. Nie potrzebujemy MethodInfo.Invoke.
            string result = plugin.ApplyOperation(input);

            // Zależności, np. Figgle.Fonts, mogły zostać załadowane dopiero przy wywołaniu metody.
            Console.WriteLine("Zestawy należące do kontekstu pluginu:");
            foreach (Assembly loadedAssembly in context.Assemblies)
            {
                Console.WriteLine($"  {loadedAssembly.GetName().Name}");
            }

            string? contractName = typeof(ITextPlugin).Assembly.GetName().Name;
            bool hasPrivateContract = context.Assemblies.Any(assembly =>
                assembly.GetName().Name == contractName);
            Console.WriteLine($"Osobna kopia Plugin.Common w kontekście pluginu: {hasPrivateContract}");

            return result;
        }
        finally
        {
            // 7. finally wykona się także po return lub wyjątku.
            // Unload rozpoczyna wyładowywanie; pamięć zostanie zwolniona później,
            // kiedy nie będzie już kodu i zewnętrznych referencji utrzymujących plugin.
            if (context.IsCollectible)
            {
                Console.WriteLine($"Zlecono wyładowanie kontekstu: {context.Name}");
                context.Unload();
            }
        }
    }
}
