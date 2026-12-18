using System.Reflection;
using SharpArgs.Exceptions;

namespace SharpArgs;

public abstract class SharpOptions
{
    // Walidujemy konfigurację atrybutów modelu, a nie argumenty wiersza poleceń.
    public void ValidateFlags()
    {
        List<string> shortForms = new List<string>();

        // GetType() daje rzeczywisty typ modelu, np. ValidOptions z projektu konsolowego.
        foreach (PropertyInfo property in GetType().GetProperties())
        {
            FlagAttribute? flag = property.GetCustomAttribute<FlagAttribute>();

            // Właściwości bez [Flag] nie podlegają tej walidacji.
            if (flag is null)
            {
                continue;
            }

            // Wymagany jest dokładnie bool; np. int i bool? nie pasują.
            if (property.PropertyType != typeof(bool))
            {
                throw new InvalidTypeException(property.Name, property.PropertyType, typeof(bool));
            }

            // Atrybut przechowuje char, ale zadanie wymaga wyjątku dla string.
            shortForms.Add(flag.Short.ToString());
        }

        // Zgodnie z treścią zadania korzystamy z FindDuplicates<T>.
        // ToArray materializuje wynik, aby nie obliczać go ponownie.
        string[] duplicates = shortForms.FindDuplicates().ToArray();

        if (duplicates.Length > 0)
        {
            throw new DuplicateValuesException<string>(duplicates);
        }
    }
}
