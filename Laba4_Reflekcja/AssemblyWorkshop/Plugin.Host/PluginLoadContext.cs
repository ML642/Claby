using System.Reflection;
using System.Runtime.Loader;

namespace Plugin.Host;

// Jeden obiekt tego kontekstu obsługuje jeden plugin i jego prywatne zależności.
internal class PluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;

    public PluginLoadContext(string pluginPath)
        : base(name: Path.GetFileNameWithoutExtension(pluginPath), isCollectible: true)
    {
        // pluginPath wskazuje główną DLL. Resolver korzysta z jej .deps.json.
        _resolver = new AssemblyDependencyResolver(pluginPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        Console.WriteLine($"  [Load] Szukam: {assemblyName.Name}");

        // Resolver znajduje ścieżkę. Sam nie ładuje kodu do kontekstu.
        string? dependencyPath = _resolver.ResolveAssemblyToPath(assemblyName);

        if (dependencyPath is not null)
        {
            Console.WriteLine($"  [Load] Wczytuję do {Name}: {Path.GetFileName(dependencyPath)}");
            return LoadFromAssemblyPath(dependencyPath);
        }

        // Dla Plugin.Common i bibliotek systemowych pozwalamy kontynuować
        // standardowe wyszukiwanie, w tym wykorzystać zestawy z Default.
        Console.WriteLine("  [Load] Brak prywatnej DLL; kontynuacja standardowego wyszukiwania.");
        return null;
    }
}
