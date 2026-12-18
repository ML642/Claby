using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.Loader;
using Workshop.TextTools;

Console.WriteLine("=== Zestawy .NET: praktyka ===");
Console.WriteLine($"Wynik metody z biblioteki: {TextOperations.Reverse("Assembly")}");

// 1. ZESTAW APLIKACJI
// GetExecutingAssembly() zwraca zestaw zawierający wykonywany tutaj kod.
// Assembly opisuje zestaw, a AssemblyName przechowuje jego tożsamość.
Console.WriteLine("\n--- 1. Zestaw aplikacji ---");

Assembly applicationAssembly = Assembly.GetExecutingAssembly();
AssemblyName applicationIdentity = applicationAssembly.GetName();

Console.WriteLine($"Nazwa: {applicationIdentity.Name}");
Console.WriteLine($"Wersja: {applicationIdentity.Version}");
Console.WriteLine($"Plik: {applicationAssembly.Location}");

// 2. ZESTAW BIBLIOTEKI
// typeof(TextOperations) opisuje typ. Jego właściwość Assembly wskazuje zestaw,
// w którym ten typ został zadeklarowany. Nie tworzymy obiektu TextOperations.
Console.WriteLine("\n--- 2. Zestaw biblioteki ---");

Assembly libraryAssembly = typeof(TextOperations).Assembly;
AssemblyName libraryIdentity = libraryAssembly.GetName();

Console.WriteLine($"Nazwa: {libraryIdentity.Name}");
Console.WriteLine($"Wersja: {libraryIdentity.Version}");
Console.WriteLine($"Plik: {libraryAssembly.Location}");

// 3. PORÓWNANIE ZESTAWÓW I PUNKT WEJŚCIA
// GetEntryAssembly() zwraca zestaw z punktem wejścia aplikacji.
// Znak ? uwzględnia możliwość otrzymania null w niektórych środowiskach.
Console.WriteLine("\n--- 3. Porównanie zestawów ---");

Assembly? entryAssembly = Assembly.GetEntryAssembly();

Console.WriteLine($"Aplikacja i biblioteka to ten sam zestaw: {applicationAssembly == libraryAssembly}");
Console.WriteLine($"Zestaw punktu wejścia: {entryAssembly?.GetName().Name ?? "brak"}");
Console.WriteLine($"Punkt wejścia znajduje się w zestawie aplikacji: {entryAssembly == applicationAssembly}");

// 4. TYPY W BIBLIOTECE
// GetTypes() zwraca opisy wszystkich typów, także internal.
// Name to krótka nazwa typu, a FullName zawiera również przestrzeń nazw.
// GetExportedTypes() zwraca typy publicznie dostępne poza zestawem.
Console.WriteLine("\n--- 4. Typy w bibliotece ---");
Console.WriteLine("Wszystkie typy:");

foreach (Type libraryType in libraryAssembly.GetTypes())
{
    Console.WriteLine($"  Nazwa: {libraryType.Name}; pełna nazwa: {libraryType.FullName}");
}

Console.WriteLine("Typy dostępne poza zestawem:");

foreach (Type exportedType in libraryAssembly.GetExportedTypes())
{
    Console.WriteLine($"  {exportedType.FullName}");
}

// 5. ZALEŻNOŚCI APLIKACJI
// GetReferencedAssemblies() odczytuje informacje o bezpośrednich odwołaniach.
// Samo wywołanie tej metody nie ładuje tych zestawów do pamięci.
Console.WriteLine("\n--- 5. Odwołania do innych zestawów ---");

foreach (AssemblyName dependency in applicationAssembly.GetReferencedAssemblies())
{
    Console.WriteLine($"  {dependency.Name}, wersja {dependency.Version}");
}

// 6. NAZWY ZASOBÓW
// Nazwa zasobu to identyfikator wewnątrz zestawu, a nie ścieżka na dysku.
Console.WriteLine("\n--- 6. Zasoby biblioteki ---");

foreach (string resourceName in libraryAssembly.GetManifestResourceNames())
{
    Console.WriteLine($"  {resourceName}");
}

// 7. PLIK TEKSTOWY OSADZONY W DLL
// GetManifestResourceStream() otwiera bajty wybranego zasobu.
// StreamReader odczytuje je jako tekst. using zwalnia używane zasoby.
// W ten sposób czytamy message.txt; pliki .resources mają format binarny.
Console.WriteLine("\n--- 7. Odczyt osadzonego pliku message.txt ---");

string messageResourceName = "Workshop.TextTools.message.txt";
using Stream? messageStream = libraryAssembly.GetManifestResourceStream(messageResourceName);

if (messageStream is null)
{
    Console.WriteLine($"Nie znaleziono zasobu: {messageResourceName}");
}
else
{
    using StreamReader messageReader = new StreamReader(messageStream);
    Console.WriteLine(messageReader.ReadToEnd());
}

// 8. NAPISY Z PLIKÓW .RESX
// .resx zawiera pary klucz-wartość i jest kompilowany do binarnego .resources.
// ResourceManager otrzymuje nazwę bazową bez rozszerzenia i zestaw z zasobem.
// GetString() wybiera tłumaczenie według CurrentUICulture w chwili odczytu.
Console.WriteLine("\n--- 8. Ten sam klucz w dwóch językach ---");

ResourceManager resourceManager = new ResourceManager(
    "Workshop.TextTools.Resources", // resource
    libraryAssembly // assembly
);


// Dla en nie mamy osobnego pliku; użyte zostają wartości z Resources.resx.
CultureInfo.CurrentUICulture = new CultureInfo("en");
Console.WriteLine($"en: {resourceManager.GetString("greeting")}");

// Dla pl używane są wartości z Resources.pl.resx.
CultureInfo.CurrentUICulture = new CultureInfo("pl");
Console.WriteLine($"pl: {resourceManager.GetString("greeting")}");

// 9. KONTEKST JUŻ ZAŁADOWANEJ BIBLIOTEKI
// GetLoadContext() sprawdza, gdzie znajduje się istniejący obiekt Assembly.
Console.WriteLine("\n--- 9. Zestawy w kontekście biblioteki ---");

AssemblyLoadContext? loadContext = AssemblyLoadContext.GetLoadContext(libraryAssembly);
Console.WriteLine($"Kontekst: {loadContext?.Name}");

if (loadContext is not null)
{
    foreach (Assembly loadedAssembly in loadContext.Assemblies)
    {
        Console.WriteLine($"  {loadedAssembly.GetName().Name}");
    }
}

// 10. LOAD FROM ASSEMBLY PATH: ZNAMY ŚCIEŻKĘ DO DLL
// Location daje nam bezwzględną ścieżkę do istniejącego pliku biblioteki.
// Wskazujemy kontekst, do którego chcemy załadować zestaw.
Console.WriteLine("\n--- 10. LoadFromAssemblyPath: plik DLL ---");

string assemblyPath = libraryAssembly.Location;
AssemblyLoadContext pathContext = new AssemblyLoadContext("Plugins.Path", isCollectible: true);

Assembly assemblyFromPath = pathContext.LoadFromAssemblyPath(assemblyPath);

Console.WriteLine($"Plik: {assemblyPath}");
Console.WriteLine($"Zestaw: {assemblyFromPath.GetName().Name}");
Console.WriteLine($"Kontekst: {AssemblyLoadContext.GetLoadContext(assemblyFromPath)?.Name}");
Console.WriteLine($"Ten sam obiekt co w Default: {assemblyFromPath == libraryAssembly}");

// 11. LOAD FROM STREAM: MAMY BAJTY DLL W STRUMIENIU
// Otwieramy ten sam plik jako FileStream. Nie używamy StreamReader:
// to binarny kod zestawu, a nie zwykły tekst ani plik .resources.
// Osobny kontekst pozwala pokazać ładowanie ze strumienia bez użycia poprzedniego wyniku.
Console.WriteLine("\n--- 11. LoadFromStream: bajty DLL ---");

AssemblyLoadContext streamContext = new AssemblyLoadContext("Plugins.Stream", isCollectible: true);

using (FileStream assemblyStream = File.OpenRead(assemblyPath))
{
    // assemblySymbols to opcjonalny strumień symboli debugowania (PDB).
    // W tym przykładzie wystarcza sam strumień DLL, więc przekazujemy null.
    Assembly assemblyFromStream = streamContext.LoadFromStream(assemblyStream, assemblySymbols: null);

    Console.WriteLine($"Zestaw: {assemblyFromStream.GetName().Name}");
    Console.WriteLine($"Kontekst: {AssemblyLoadContext.GetLoadContext(assemblyFromStream)?.Name}");
    Console.WriteLine($"Location jest puste: {assemblyFromStream.Location == string.Empty}");
}

// 12. LOAD FROM ASSEMBLY NAME: ZNAMY NAZWĘ, NIE PODAJEMY ŚCIEŻKI
// AssemblyName opisuje tożsamość zestawu. Tutaj wystarcza jego krótka nazwa.
// Zwykły nowy kontekst może skorzystać z zestawu dostępnego w Default.
Console.WriteLine("\n--- 12. LoadFromAssemblyName: nazwa zestawu ---");

AssemblyName requestedAssemblyName = new AssemblyName("Workshop.TextTools");
AssemblyLoadContext nameContext = new AssemblyLoadContext("Plugins.Name", isCollectible: true);

Assembly assemblyFromName = nameContext.LoadFromAssemblyName(requestedAssemblyName);

Console.WriteLine($"Szukana nazwa: {requestedAssemblyName.Name}");
Console.WriteLine($"Zestaw: {assemblyFromName.GetName().Name}");
Console.WriteLine($"Kontekst wyniku: {AssemblyLoadContext.GetLoadContext(assemblyFromName)?.Name}");
Console.WriteLine($"Ten sam obiekt co w Default: {assemblyFromName == libraryAssembly}");

// Gdy szukamy w pathContext, zestaw jest już w jego pamięci podręcznej.
// Metoda zwraca wtedy obiekt z przykładu 10, bez ponownego ładowania pliku.
Assembly cachedAssembly = pathContext.LoadFromAssemblyName(requestedAssemblyName);
Console.WriteLine($"W Plugins.Path zwrócono ten sam obiekt: {cachedAssembly == assemblyFromPath}");

