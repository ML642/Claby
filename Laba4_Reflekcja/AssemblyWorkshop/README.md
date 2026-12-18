# Zestawy .NET — warsztat

Przykłady z dotychczasowych ćwiczeń są uporządkowane w `Workshop.Host/Program.cs`.
Czytaj i uruchamiaj je po kolei. Komentarze i komunikaty są po polsku;
nazwy zmiennych i typów są po angielsku.

## Uruchamianie

Polecenia wykonuj w katalogu `AssemblyWorkshop`:

```powershell
dotnet run --project .\Workshop.Host
```

Kompilacja całego rozwiązania:

```powershell
dotnet build .\AssemblyWorkshop.slnx
```

Uruchomienie ostatniej skompilowanej wersji bez ponownej kompilacji:

```powershell
dotnet run --project .\Workshop.Host --no-build
```

Osobny przykład systemu pluginów:

```powershell
dotnet run --project .\Plugin.Host
```

Instrukcja i małe zadania: [Plugin.Host/README.md](Plugin.Host/README.md).

## Pliki i ich zadania

| Plik | Rola |
| --- | --- |
| `AssemblyWorkshop.slnx` | Grupuje podstawowe ćwiczenia i pięć projektów systemu pluginów. |
| `Workshop.Host/Program.cs` | Zawiera kolejne przykłady i punkt wejścia aplikacji. |
| `Workshop.Host/Workshop.Host.csproj` | Konfiguruje aplikację i odwołanie do biblioteki. |
| `Workshop.TextTools/Workshop.TextTools.csproj` | Konfiguruje bibliotekę, jej wersję i osadzony plik. |
| `Workshop.TextTools/TextOperations.cs` | Definiuje publiczny typ używany przez aplikację. |
| `Workshop.TextTools/HiddenHelper.cs` | Definiuje typ internal do porównania metod GetTypes i GetExportedTypes. |
| `Workshop.TextTools/message.txt` | Zwykły tekst osadzony w DLL jako EmbeddedResource. |
| `Workshop.TextTools/Resources.resx` | Domyślne napisy; klucz greeting ma wartość Hello!. |
| `Workshop.TextTools/Resources.pl.resx` | Polskie napisy; ten sam klucz ma wartość Cześć!. |

Biblioteka kompiluje się do `Workshop.TextTools.dll`, a kod aplikacji do
`Workshop.Host.dll`. Przy zwykłej kompilacji obie DLL znajdziesz w
`Workshop.Host/bin/Debug/net10.0`, ponieważ biblioteka jest kopiowana do aplikacji.

`using Workshop.TextTools;` pozwala używać krótkiej nazwy `TextOperations`.
Nie przenosi tego typu do zestawu aplikacji. Metoda `Reverse` odwraca elementy
UTF-16; w tym przykładzie używamy tekstu ASCII.

## Kolejność przykładów w Program.cs

1. **Zestaw aplikacji.** GetExecutingAssembly, nazwa, wersja i ścieżka do DLL.
2. **Zestaw biblioteki.** typeof(TextOperations).Assembly i informacje o bibliotece.
3. **Porównanie.** Dwa obiekty Assembly oraz zestaw punktu wejścia.
4. **Typy.** GetTypes pokazuje oba typy; GetExportedTypes tylko publiczny TextOperations.
5. **Odwołania.** GetReferencedAssemblies odczytuje bezpośrednie zależności aplikacji.
6. **Zasoby.** GetManifestResourceNames wypisuje nazwy zasobów wewnątrz biblioteki.
7. **Plik tekstowy.** GetManifestResourceStream i StreamReader odczytują message.txt.
8. **Tłumaczenia.** ResourceManager pobiera greeting najpierw dla en, potem dla pl.
9. **Kontekst biblioteki.** GetLoadContext wskazuje Default; Assemblies pozwala przejrzeć jego zestawy.
10. **LoadFromAssemblyPath.** Bezwzględna ścieżka do DLL; wynik w kontekście Plugins.Path.
11. **LoadFromStream.** FileStream z bajtami DLL; wynik w osobnym kontekście Plugins.Stream.
12. **LoadFromAssemblyName.** Nazwa zestawu; przykład współdzielenia z Default i użycia pamięci podręcznej.
13. **System pluginów.** Osobny Plugin.Host ładuje Reverse, Rot13 i Figgle przez wspólny kontrakt ITextPlugin.

## Dwa sposoby czytania zasobów

`message.txt` zawiera zwykły tekst. Otwieramy go przez GetManifestResourceStream,
a następnie czytamy przez StreamReader. Nazwa zasobu to
`Workshop.TextTools.message.txt`.

Pliki `.resx` są przetwarzane podczas kompilacji na binarny format `.resources`.
Do odczytu ich wartości służy ResourceManager. Podajemy mu nazwę bazową
`Workshop.TextTools.Resources` bez rozszerzenia, a do GetString przekazujemy klucz
`greeting`. Próba odczytu binarnego `.resources` przez StreamReader daje nieczytelny tekst.

Dla `CurrentUICulture = en` nie ma osobnego tłumaczenia, więc używany jest domyślny
`Resources.resx`. Dla `pl` używany jest `Resources.pl.resx`. Oczekiwany wynik przykładu 8:

```text
en: Hello!
pl: Cześć!
```

Polski zasób trafia do osobnego zestawu satelickiego
`Workshop.Host/bin/Debug/net10.0/pl/Workshop.TextTools.resources.dll`.
Dlatego nie pojawia się na liście zasobów głównego `Workshop.TextTools.dll`.

## Trzy sposoby dynamicznego ładowania

W przykładach używamy istniejącego pliku biblioteki. Pobieramy jego pełną ścieżkę
przez `libraryAssembly.Location`. Każdy z trzech sposobów ma własny kontekst.

| Metoda | Co przekazujemy | Oczekiwany kontekst wyniku |
| --- | --- | --- |
| `pathContext.LoadFromAssemblyPath(assemblyPath)` | Bezwzględna ścieżka do pliku DLL | `Plugins.Path` |
| `streamContext.LoadFromStream(assemblyStream, assemblySymbols: null)` | Strumień bajtów DLL; bez symboli PDB | `Plugins.Stream` |
| `nameContext.LoadFromAssemblyName(requestedAssemblyName)` | Tożsamość zestawu, w tym przykładzie jego krótka nazwa | `Default` |

Przy ładowaniu ze strumienia właściwość `Location` jest pusta: metoda dostaje
strumień bajtów, a nie ścieżkę do pliku. Zestaw pozostaje załadowany po zamknięciu strumienia.

Zwróć uwagę na trzeci przykład: kontekst `Plugins.Name` nie ma własnej logiki
wyszukiwania. Standardowy mechanizm znajduje istniejący zestaw w `Default`,
więc zwrócony obiekt jest równy `libraryAssembly`, a jego kontekstem nadal jest `Default`.
Samo wywołanie metody na danym kontekście nie gwarantuje utworzenia w nim nowej kopii.

Na końcu wywołujemy `LoadFromAssemblyName` także na `pathContext`. Tym razem
zwrócony zostaje obiekt `assemblyFromPath` z pamięci podręcznej tego kontekstu.

`LoadFromAssemblyName` nie wyszukuje dowolnych DLL na całym dysku. Nowe pluginy
z własnymi zależnościami będą wymagać odpowiedniej logiki wyszukiwania.

## Małe eksperymenty

- Zmień HiddenHelper z internal na public i porównaj listy typów.
- Zmień AssemblyVersion w projekcie biblioteki i odczytaj wersję po kompilacji.
- Zmień message.txt, uruchom z --no-build, a potem bez tej opcji. Porównaj tekst.
- Zmień CurrentUICulture na es. Ponieważ nie ma hiszpańskiego tłumaczenia,
  otrzymasz wartość domyślną Hello!.

## System pluginów

Pięć nowych projektów pokazuje pełny przepływ: DLL → Assembly → Type → obiekt
ITextPlugin → wynik metody ApplyOperation. Każdy plugin ma osobny kontekst,
a wspólna biblioteka Plugin.Common pozostaje w Default.

Plugin.Figgle ma zależność NuGet Figgle.Fonts 0.6.6. Jego prywatne biblioteki
są kopiowane do katalogu pluginu i ładowane przez AssemblyDependencyResolver.
Kompilacja Plugin.Host automatycznie buduje i przygotowuje wszystkie pluginy.

Czytaj kod oraz zadania w [Plugin.Host/README.md](Plugin.Host/README.md).
Dotychczasowe przykłady nadal uruchamia się przez Workshop.Host.
