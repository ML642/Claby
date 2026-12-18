# Ćwiczenie 13 — system pluginów

To osobny przykład obok podstawowych ćwiczeń w `Workshop.Host`.
Host ładuje trzy DLL, wyszukuje implementacje `ITextPlugin`, tworzy obiekty
i wywołuje ich metodę. Komentarze w `Program.cs` opisują kroki 1–7.

## Uruchomienie

Z katalogu `AssemblyWorkshop`:

```powershell
dotnet run --project .\Plugin.Host
```

Własny tekst wejściowy:

```powershell
dotnet run --project .\Plugin.Host -- "Abc XYZ 123!"
```

Pierwsze uruchomienie pobiera z NuGet pakiet `Figgle.Fonts` w wersji 0.6.6
i jego zależności. Kompilacja hosta buduje pluginy i kopiuje ich pliki do
osobnych podkatalogów `Plugins` obok pliku aplikacji.

## Kolejność czytania

1. `../Plugin.Common/ITextPlugin.cs` — wspólny kontrakt.
2. `../Plugin.Reverse/ReversePlugin.cs` — najprostsza implementacja.
3. `Program.cs` — ładowanie, wyszukiwanie typu, tworzenie obiektu i wywołanie.
4. `PluginLoadContext.cs` — szukanie i ładowanie zależności.
5. `../Plugin.Figgle/Plugin.Figgle.csproj` — zewnętrzna zależność oraz ustawienia kontraktu.
6. `Plugin.Host.csproj` — automatyczne budowanie i kopiowanie plików pluginów.

## Projekty

| Projekt | Zadanie |
| --- | --- |
| Plugin.Host | Zna interfejs i ścieżki DLL; tworzy konteksty i wywołuje pluginy. |
| Plugin.Common | Definiuje ITextPlugin i jest ładowany w Default. |
| Plugin.Reverse | Odwraca elementy UTF-16; używaj tekstu ASCII w tym ćwiczeniu. |
| Plugin.Rot13 | Przesuwa litery A–Z i a–z o 13 pozycji. |
| Plugin.Figgle | Korzysta z Figgle.Fonts i Figgle do tworzenia napisów ASCII. |

W hoście odwołania do projektów pluginów mają `ReferenceOutputAssembly=false`.
Zapewniają kolejność kompilacji, ale nie pozwalają pisać w hoście
`new ReversePlugin()`. Zwykłe odwołanie host ma tylko do `Plugin.Common`.

## Co zaobserwować

Dla domyślnego tekstu wyniki dwóch pierwszych pluginów to:

```text
Plugin.Reverse: !dlroW ,olleH
Plugin.Rot13: Uryyb, Jbeyq!
```

Plugin.Figgle zwróci wielowierszowy napis ASCII. W jego kontekście zobaczysz
`Plugin.Figgle`, `Figgle.Fonts` i `Figgle`. Pakiety Figgle nie powinny trafić do Default.

Każdy plugin ma własny kontekst o nazwie swojej głównej DLL, np. `Plugin.Reverse`.
Kontrakt `Plugin.Common` jest wspólny i pozostaje w `Default`. Dla każdego pluginu
program powinien wypisać:

```text
Osobna kopia Plugin.Common w kontekście pluginu: False
```

Wpisy `[Load]` pokazują żądania zależności. Gdy resolver zwróci null,
standardowy mechanizm może znaleźć potrzebny zestaw w Default.

## Pliki po kompilacji

```text
Plugin.Host/bin/Debug/net10.0/
├── Plugin.Host.dll
├── Plugin.Common.dll
└── Plugins/
    ├── Reverse/
    │   ├── Plugin.Reverse.dll
    │   └── Plugin.Reverse.deps.json
    ├── Rot13/
    │   ├── Plugin.Rot13.dll
    │   └── Plugin.Rot13.deps.json
    └── Figgle/
        ├── Plugin.Figgle.dll
        ├── Plugin.Figgle.deps.json
        ├── Figgle.Fonts.dll
        └── Figgle.dll
```

Mogą pojawić się także pliki PDB i runtimeconfig.json. `Plugin.Common.dll`
powinien być przy hoście, a nie w prywatnych katalogach pluginów.
Zadanie kopiowania jest przygotowane do zwykłego `dotnet build` / `dotnet run`;
publikowanie aplikacji byłoby osobnym ćwiczeniem.

## Małe zadania — wykonuj po jednym

1. Uruchom przykład. Znajdź w wyjściu nazwę kontekstu wspólnego kontraktu.
2. Otwórz `Program.cs`. Znajdź moment, w którym Assembly zmienia się w Type,
   a następnie opis typu jest wykorzystywany do utworzenia obiektu.
3. Uruchom host dla `Abc XYZ 123!`. Przewidź wyniki Reverse i Rot13.
4. W `PluginLoadContext.Load` ustaw breakpoint. Sprawdź assemblyName dla Plugin.Common
   oraz dla Figgle.Fonts. Porównaj ścieżki znalezione przez resolver.
5. Otwórz `Plugins/Figgle/Plugin.Figgle.deps.json` w katalogu wyjściowym.
   Znajdź informacje o Figgle.Fonts i Figgle.
6. Dodaj do Plugin.Reverse drugą publiczną klasę implementującą ITextPlugin.
   Uruchom i wyjaśnij wyjątek z Single, a następnie cofnij tę zmianę.
7. Po kompilacji tymczasowo zmień nazwę Figgle.Fonts.dll w katalogu wyjściowym pluginu.
   Uruchom z `--no-build`, obejrzyj błąd i przywróć nazwę. Zwykłe uruchomienie
   ponownie kopiuje brakujące pliki.
8. Dodaj własny plugin Uppercase. Zaimplementuj ten sam interfejs, zbuduj bibliotekę,
   dostarcz jej pliki do osobnego katalogu i dopisz ścieżkę do listy hosta.

Unload jedynie rozpoczyna wyładowywanie. Ten przykład nie wymusza GC
i nie mierzy chwili odzyskania pamięci.

## Źródła

- [System pluginów w dokumentacji .NET](https://learn.microsoft.com/en-us/dotnet/core/tutorials/creating-app-with-plugin-support)
- [Dokumentacja i przykłady Figgle](https://github.com/drewnoakes/figgle)
