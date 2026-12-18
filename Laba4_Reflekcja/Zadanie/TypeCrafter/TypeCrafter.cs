using System.Reflection;

namespace TypeCrafter;

public class ParseException : Exception
{
    public ParseException() { }

    public ParseException(string message) 
        : base(message) { }

    public ParseException(string message, Exception innerException) 
        : base(message, innerException) { }
}

public static class TypeCrafter
{
    public static T CraftInstance<T>()
    {
        Type objectType = typeof(T);
        ConstructorInfo? constructor = objectType.GetConstructor(Type.EmptyTypes);

        if(constructor is null)
        {
            throw new InvalidOperationException($"Typ {objectType.FullName} musi mieć publiczny konstruktor bez parametrów.");
        }   

        object instance = constructor.Invoke(null);

        //reading the properties
        foreach (PropertyInfo property in objectType.GetProperties())
        {   
            if(property.PropertyType == typeof(String))
            {
                Console.Write($"Podaj {property.Name}: ");

                string value = Console.ReadLine() ?? string.Empty;

                property.SetValue(instance,value);
            }
            else
            {
                Type propertyType = property.PropertyType;

                MethodInfo? tryParseMethod = propertyType.GetMethod(
                    "TryParse",
                    BindingFlags.Public | BindingFlags.Static,
                    binder: null,
                    types: new[]
                    {
                        typeof(string),
                        typeof(IFormatProvider),
                        propertyType.MakeByRefType()
                    },
                    modifiers: null
                );

                Console.WriteLine($"Typ: {propertyType.Name}, znaleziono TryParse: {tryParseMethod is not null}");


                if (tryParseMethod is not null)
                {
                    Console.WriteLine($"Podaj {property.Name} ({propertyType.Name}): ");
                    string? input = Console.ReadLine();

                    object?[] arguments = { input, null, null };
                
                    bool success = tryParseMethod.Invoke(null, arguments) is true;

                    if (!success)
                        {
                            throw new ParseException(
                                $"Nie można przekształcić '{input}' na {propertyType.FullName}.");
                        }
                    property.SetValue(instance, arguments[2]);
                }
                else
                {
                MethodInfo craftMethod = typeof(TypeCrafter).GetMethod(
                            nameof(CraftInstance),
                            BindingFlags.Public | BindingFlags.Static
                        ) ?? throw new InvalidOperationException(
                            "Nie znaleziono metody CraftInstance.");
                
                        MethodInfo craftForProperty = craftMethod.MakeGenericMethod(propertyType);


                        object? nestedInstance = craftForProperty.Invoke(
                            null,
                            BindingFlags.DoNotWrapExceptions,
                            binder: null,
                            parameters: null,
                            culture: null
                        );
                        property.SetValue(instance, nestedInstance);
                }
                


               
            
            
            }
        }


        return (T)instance;
       // return ;
    }
}