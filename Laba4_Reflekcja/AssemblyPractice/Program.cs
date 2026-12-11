using System.Reflection;
using AssemblyPractice;

// Ćwiczenia na podstawie wykładu:
// https://csharp.mini.pw.edu.pl/pl/lectures/08.reflection/reflection/
// Wykonuj zadania po kolei, bezpośrednio pod odpowiednim komentarzem TODO.
// Uruchamianie z katalogu projektu: dotnet run

Console.WriteLine("=== Assembly i refleksja: ćwiczenia ===");

// GOTOWY PRZYKŁAD
// Type opisuje typ. Assembly opisuje zestaw zawierający ten typ.
// Tutaj nie tworzymy obiektu klasy Calculator.
Type calculatorType = typeof(Calculator);
Assembly assembly = calculatorType.Assembly;


Console.WriteLine($"Typ: {calculatorType.FullName}");
Console.WriteLine($"Zestaw: {assembly.GetName().Name}");
Console.WriteLine($"Wersja: {assembly.GetName().Version}");

Console.WriteLine("\n--- Zadanie 1: jakie typy znajdują się w zestawie? ---");
// TODO 1:
// Pobierz typy za pomocą assembly.GetTypes().
// Przejdź po nich pętlą foreach i wypisz FullName każdego typu.
// Wśród wyników powinien znaleźć się AssemblyPractice.Calculator.
// Mogą pojawić się również inne typy, w tym wygenerowane przez kompilator.

foreach (Type assemblyType in assembly.GetTypes())
{
    Console.WriteLine(assemblyType.FullName);
}

Console.WriteLine("\n--- Zadanie 2: jakie metody zadeklarowano w Calculator? ---");
// TODO 2:
// Wywołaj calculatorType.GetMethods(), przejdź po wynikach i wypisz Name.
// Dlaczego wśród wyników znajdują się ToString i GetHashCode?
// Następnie przekaż do GetMethods flagi:
// BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly
// Sprawdź, które metody pozostały.

Type? type = assembly.GetType("AssemblyPractice.Calculator");

if (type is not null)
{
    foreach (MethodInfo declaredMethod in type.GetMethods(
        BindingFlags.Public |
        BindingFlags.Instance |
        BindingFlags.DeclaredOnly))
    {
        Console.WriteLine(declaredMethod.Name);
    }
}




Console.WriteLine("\n--- Zadanie 3: wywołaj Add za pomocą refleksji ---");
Calculator calc = new Calculator();
// TODO 3:
// Znajdź metodę: calculatorType.GetMethod(nameof(Calculator.Add)).
// GetMethod zwraca MethodInfo? — sprawdź, czy wynik nie jest null.
// Na znalezionym obiekcie MethodInfo wywołaj Invoke(calc, new object[] { 2, 3 }).
// Wypisz zwróconą wartość. Oczekiwany wynik: 5.
// Wyjaśnij: dlaczego Invoke potrzebuje obiektu calc?

MethodInfo? addMethod = calculatorType.GetMethod(nameof(Calculator.Add));

if (addMethod is not null)
{
    object? result = addMethod.Invoke(calc, new object[] { 2, 3 });
    Console.WriteLine(result); // 5
}

Console.WriteLine("\n--- Zadanie 4: utwórz delegat do metody Add ---");
// TODO 4:
// Ponownie pobierz MethodInfo metody Add (lub użyj obiektu znalezionego wcześniej).
// Utwórz Func<int, int, int> za pomocą Delegate.CreateDelegate.
// Przekaż argumenty: typeof(Func<int, int, int>), calc, znaleziony obiekt MethodInfo.
// Rzutuj wynik CreateDelegate na Func<int, int, int>.
// Wywołaj delegat z argumentami 7 i 8. Oczekiwany wynik: 15.

MethodInfo? method = calculatorType.GetMethod(nameof(Calculator.Add));

if (method is not null)
{
    Func<int, int, int> add =
        (Func<int, int, int>)Delegate.CreateDelegate(
            typeof(Func<int, int, int>),
            calc,
            method
        );

    Console.WriteLine(add(7, 8)); // 15
}

Console.WriteLine("\n--- Zadanie 5: delegat z parametrem out (dodatkowe) ---");
// TODO 5:
// Pobierz MethodInfo metody Calculator.AddOut.
// Utwórz delegat typu AddOutDelegate za pomocą Delegate.CreateDelegate.
// Func nie obsługuje parametrów out, dlatego własny typ delegata zadeklarowano poniżej.
// Wywołaj delegat z argumentami 10, 20 i out int result.
// Wypisz result. Oczekiwany wynik: 30.

MethodInfo? outMethod = calculatorType.GetMethod(nameof(Calculator.AddOut));

if (outMethod is not null)
{
    AddOutDelegate addOut =
        (AddOutDelegate)Delegate.CreateDelegate(
            typeof(AddOutDelegate),
            calc,
            outMethod
        );

    addOut(10, 20, out int result);
    Console.WriteLine(result); // 30
}

// Typ delegata do zadania 5. Deklaracje typów umieszczaj po głównym kodzie programu.
public delegate void AddOutDelegate(int a, int b, out int result);
