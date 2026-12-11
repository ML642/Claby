
using System.Reflection;

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public void Hello()
    {
        Console.WriteLine("Hello!");
    }
}


public class Student
{
    public string Name { get; set; } = "";
    public int Age { get; set; }

    public void Introduce()
    {
        Console.WriteLine($"I'm {Name}");
    }

    public static void Inspect(Type type)
    {
        type Stude = typeof(Student);

        Console.WriteLine(type.Name);

        Console.WriteLine("Properties:");

        foreach (PropertyInfo property in type.GetProperties())
        {   
            Console.WriteLine($"{property.PropertyType},{property.Name}");
        }

        Console.WriteLine("Methods:");

        foreach (MethodInfo method in type.GetMethods())
        {
            Console.WriteLine(method.ReturnType , method.Name);
        }

    }


    public static void Main()
    {
        Student student = new Student
        {
            Name = "Adam",
            Age = 20
        };

        Inspect(typeof(Student));

        PropertyInfo? property = typeof(Student).GetProperty("Name");


        FieldInfo? field = typeof(Student).GetField(
            "age",
            BindingFlags.NonPublic | BindingFlags.Instance
        ); // for private fields

        object info = property!.GetValue(student);

        property.SetValue(student,"jan");




        Calculator calc = new Calculator();

        Type type = calc.GetType();

        MethodInfo? method = type.GetMethod("Add");

        object? result = method!.Invoke(
            calc,
            new object[]{2,3} // here we have an array of parameters like char**
        );

        MethodInfo? method = type.GetMethod("Hello");

        object? result = method!.Invoke(
            calc,
            null
        );


        // for a static method 
        MethodInfo method = typeof(Calculator).GetMethod("Multiply")!;

        object? result = method.Invoke(null, new object[] { 4, 5 });

        Console.WriteLine(result); // 20



        Console.WriteLine(result);

    



        // dynamic creation 
        Student? student = CreateStudent(
        typeof(Student), "Adam", 20
            ) as Student;


        // get type from a string 

        string typeName = "Demo.Student";

        // Krok 1 — wyszukujemy typ na podstawie jego nazwy
        Type? type = Type.GetType(typeName);

        if (type != null)
        {
            // Krok 2 — tworzymy obiekt za pomocą refleksji
            object? obj = Activator.CreateInstance(type, "Adam");

            // Krok 3 — pobieramy informację o właściwości "Name"
            PropertyInfo? property = type.GetProperty("Name");

            // Krok 4 — odczytujemy wartość właściwości utworzonego obiektu
            Console.WriteLine(property?.GetValue(obj)); // Adam
        }


        Console.WriteLine(student?.Name); // Adam
        Console.WriteLine(student?.Age);  // 20



        // creating our own Invoke so we dont have to Invoke everytime we want to call a
        // function 

        Calculator calc = new Calculator();

        MethodInfo method = typeof(Calculator).GetMethod("Add")!;

        Func<int, int, int> add =
            (Func<int, int, int>)Delegate.CreateDelegate(
                typeof(Func<int, int, int>),
                calc,
                method
            );

            // delegate void AddDelegate(int a, int b, out int result);

            AddDelegate add = (AddDelegate)Delegate.CreateDelegate(
                typeof(AddDelegate),
                calc,
                method
            );

        Console.WriteLine(add(2, 3)); // 5
        Console.WriteLine(add(5, 6)); // 11



        // generics with an open parameter 
        Type open = typeof(List<>); // List<>


        // closing the parameter 
        Type closed = open.MakeGenericType(typeof(string));

        object obj = Activator.CreateInstance(closed)!;

        IList list = (IList)obj;

        list.Add("Adam");
        list.Add("Jan");

        Console.WriteLine(list.Count); // 2

        Console.WriteLine(open.IsGenericTypeDefinition); // True
        Console.WriteLine(closed == typeof(List<string>)); // True
    }


    public static object? CreateStudent(
        Type type,
        string name,
        int age)
    {
        ConstructorInfo? constructor = type.GetConstructor(
            new Type[] { typeof(string), typeof(int) }
        );

        if (constructor == null)
        {
            return null;
        }

        object? obj = constructor.Invoke(
            new object[] { name, age }
        );

        return obj;


        // Or just call the Activator
        // return Activator.CreateInstance(type,name,age);
    }   


    public static void DoubleAllInts(object obj)
    {
        FieldInfo[]? infoTab = obj.GetType().GetFields();

        // if we need to include the static fields 
        // FieldInfo[] infoTab = obj.GetType().GetFields(
        //     BindingFlags.Public |
        //     BindingFlags.NonPublic |
        //     BindingFlags.Instance
        // );
        

        foreach(PropertyInfo info in infoTab)
        {
            if(info.FieldType == typeof(int))
            {
                int current = (int)info.GetValue(obj)!;
                
                info.SetValue(obj,current * 2);
            }
        }
    }


    public void Showparams()
    {
        MethodInfo method = typeof(Calculator).GetMethod("Add")!;

        foreach (ParameterInfo p in method.GetParameters())
        {
            Console.WriteLine($"{p.Name}: {p.ParameterType.Name}");
        }




        Console.WriteLine(method.ReturnType.Name);
    }


}


