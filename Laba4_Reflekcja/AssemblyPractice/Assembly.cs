/*
ASSEMBLY — KRÓTKA ŚCIĄGA

Assembly (zestaw) to skompilowany kod i informacje o nim, zwykle w pliku .dll.
W naszym projekcie: AssemblyPractice.dll.
Zawiera m.in. typ Calculator i jego metody Add, Multiply oraz AddOut.

Ten plik zawiera tylko komentarz. Kopiuj wybrane przykłady do Program.cs,
przed deklaracją delegata. Nie deklaruj ponownie istniejących zmiennych.
Do przykładów potrzebne jest: using System.Reflection;

1. POBIERANIE ZESTAWU

    Assembly assembly = typeof(Calculator).Assembly;

Pobiera zestaw, w którym zadeklarowano Calculator.
Nie tworzy nowego zestawu ani obiektu Calculator.

    Assembly current = Assembly.GetExecutingAssembly();

Pobiera zestaw zawierający aktualnie wykonywany kod.
U nas obie instrukcje wskazują AssemblyPractice.dll.
Gdy Calculator znajduje się w osobnej bibliotece, wyniki mogą być różne.

2. WCZYTYWANIE INNEJ BIBLIOTEKI

    Assembly plugin = Assembly.LoadFrom("Plugin.dll");

Wczytuje bibliotekę ze wskazanej ścieżki. Plik musi istnieć.
Samo wczytanie nie tworzy obiektów klas pluginu.

3. INFORMACJE O ZESTAWIE

    Console.WriteLine(assembly.GetName().Name);    // AssemblyPractice
    Console.WriteLine(assembly.GetName().Version); // Wersja zestawu
    Console.WriteLine(assembly.Location);          // Ścieżka do DLL

Location pokazuje ścieżkę przy zwykłym uruchomieniu naszego projektu.
Nie każdy sposób publikowania lub wczytywania zapewnia taką ścieżkę.

4. WSZYSTKIE TYPY

    foreach (Type t in assembly.GetTypes())
    {
        Console.WriteLine(t.FullName);
    }

GetTypes() zwraca opisy typów, nie ich instancje.
GetExportedTypes() zwraca typy publicznie dostępne spoza zestawu.

5. JEDEN KONKRETNY TYP

    Type? foundType = assembly.GetType("AssemblyPractice.Calculator");

Szukamy po pełnej nazwie typu, razem z przestrzenią nazw.
Wynik null oznacza, że typu nie znaleziono.

6. TWORZENIE OBIEKTU

    object? instance = assembly.CreateInstance("AssemblyPractice.Calculator");

Tworzy obiekt za pomocą publicznego konstruktora bez parametrów.
Gdy typu nie znaleziono, zwraca null.
Gdy nie ma odpowiedniego konstruktora, zgłasza wyjątek.

Alternatywa, gdy mamy już opis typu:

    if (foundType is not null)
    {
        object? anotherInstance = Activator.CreateInstance(foundType);
    }

7. ZALEŻNOŚCI

    foreach (AssemblyName reference in assembly.GetReferencedAssemblies())
    {
        Console.WriteLine(reference.Name);
    }

To informacje o zestawach, do których odwołuje się nasz zestaw.
Nie jest to lista wszystkich bibliotek aktualnie wczytanych do programu.

8. ZASOBY WBUDOWANE W DLL

    foreach (string resourceName in assembly.GetManifestResourceNames())
    {
        Console.WriteLine(resourceName);
    }

Plik musi być dodany w projekcie jako EmbeddedResource.
Do odczytu użyj dokładnej nazwy wypisanej przez powyższą pętlę:

    using Stream? stream = assembly.GetManifestResourceStream("AssemblyPractice.data.txt");
    if (stream is not null)
    {
        using StreamReader reader = new StreamReader(stream);
        Console.WriteLine(reader.ReadToEnd());
    }

NAJWAŻNIEJSZE ROZRÓŻNIENIE

    Assembly   -> opis zestawu: jakie typy zawiera?
    Type       -> opis typu: jakie ma metody i właściwości?
    MethodInfo -> opis metody: jak ją wywołać?
    object     -> instancja, np. utworzony obiekt Calculator

    GetType("...")      -> znajdź opis typu
    CreateInstance("...") -> utwórz obiekt

Materiały:
https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/assembly/
https://learn.microsoft.com/dotnet/api/system.reflection.assembly
*/
