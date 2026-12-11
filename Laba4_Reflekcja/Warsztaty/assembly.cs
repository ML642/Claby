using System.Reflection;

Assembly assembly = Assembly.GetExecutingAssembly();

// get info about Name and info about it 
AssemblyName info = assembly.GetName();





Console.WriteLine(assembly.GetName().Name);
Console.WriteLine(info.Version); // 1.0.0.0




// to get all of the types in our program
Type[] types = assembly.GetTypes();

foreach (Type currentType in types)
{
    Console.WriteLine(currentType.FullName);
}

foreach (Type currentType in types)
{
    Console.WriteLine($"Name: {currentType.Name}");
    Console.WriteLine($"FullName: {currentType.FullName}");
}

Type? foundType = assembly.GetType("AssemblyPractice.Calculator");
if (foundType is not null)
{
    Console.WriteLine($"found type: {foundType.Name}");
}
else
{
    Console.WriteLine("Havent found a type");
}


Assembly assembly = typeof(Calculator).Assembly;

Console.WriteLine(caller.GetName().Name);


using Stream? stream =
    assembly.GetManifestResourceStream("AssemblyPractice.instruction.txt");

if (stream is not null)
{
    using StreamReader reader = new StreamReader(stream);
    Console.WriteLine(reader.ReadToEnd());
}