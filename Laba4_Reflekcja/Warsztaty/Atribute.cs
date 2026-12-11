using System.Reflection;
using System.Linq;


[AttributeUsage(
    AttributeTargets.Class | AttributeTargets.Method,
    AllowMultiple = false,
    Inherited = false
)]

public class MyTestAttribute : Attribute
{   

    public string Description { get; }

    public int Priority { get; set; } = 1;

    
    public MyTestAttribute(string description)
    {
        Description = description;
    }
}

public class Calculator
{
    [MyTest("Checks addition", Priority = 1)]
    public void TestAdd()
    {
        Console.WriteLine(2 + 3);
    }

    [MyTest("Checks multiplication")]
    public void TestMultiply()
    {
        Console.WriteLine(2 * 3);
    }

    public void Helper()
    {
        Console.WriteLine("Not a test");
    }
}




[My(1, NamedArgument=2)]
class HelloWorld
{
    
    [Obsolete("Use NewMethod instead")]
    public void OldMethod()
    {
        Console.WriteLine("Old");
    }


    public void reading()
    {
        Type type = typeof(Calculator);

        foreach (MethodInfo method in type.GetMethods())
        {
            MyTestAttribute? attribute =
                method.GetCustomAttribute<MyTestAttribute>();

            Attribute[] attributes =
                       method.GetCustomAttributes().ToArray();

            

            if (attribute != null)
            {
                Console.WriteLine(method.Name);
                Console.WriteLine(attribute.Description);
            }
        }
    }

    
    public static void RunTests(object obj){
        Type type = obj.GetType();

        foreach (MethodInfo method in type.GetMethods())
        {
            MyTestAttribute? attribute =
                method.GetCustomAttribute<MyTestAttribute>();

            if (attribute != null && method.GetParameters().Length != 0)
            {  
                Console.WriteLine($"{method.Name}: {attribute.Description}");

                method.Invoke(obj, null);
            }
        }

    } 
}




public class Program
{
    public static void Log(
        string message,
        [CallerMemberName] string caller = "",
        [CallerFilePath] string file = "",
        [CallerLineNumber] int line = 0)
    {
        Console.WriteLine($"Message: {message}");

        Console.WriteLine($"Method: {caller}");
        Console.WriteLine($"File: {file}");
        Console.WriteLine($"Line: {line}");
    }

    public static void Check(
    bool condition,
    [CallerArgumentExpression(nameof(condition))]
    string expression = "")
    {
    if (!condition)
        Console.WriteLine($"Failed: {expression}");
    }
    public static void Test()
    {
        Log("Something happened");
    }

    public static void Main()
    {
        Test();
    }


}


