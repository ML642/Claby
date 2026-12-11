namespace AssemblyPractice;

// Klasa do badania za pomocą refleksji. Rozwiązania zadań pisz w Program.cs.
public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }

    public void AddOut(int a, int b, out int result)
    {
        result = a + b;
    }
}
