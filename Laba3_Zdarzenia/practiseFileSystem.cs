

using System.Data;
using System.Runtime.CompilerServices;

public class Program
{
    public static IEnumerable<string> GetFileNames(string directory)
    {
        foreach(string name in Directory.EnumerateFiles(directory))
        {
            Console.WriteLine(name);
            Console.WriteLine(Path.GetFileName(name));
            Console.WriteLine(Path.GetExtension(name));
            Console.WriteLine(Path.ChangeExtension(name,".txt"));

            yield return name;
        }
    }

    public static IEnumerable<FileInfo> FindFiles(
    string directory,
    DateTime maxDate)
    {
        foreach(string name in Directory.EnumerateFiles( Path.Combine(Directory.GetCurrentDirectory(),directory), "*",SearchOption.AllDirectories))
        {
            FileInfo file = new FileInfo (  name );
            DateTime dateTime = new DateTime(2007);
            DateTime date = new DateTime(2026, 1, 30);

            Console.WriteLine(date.Year);   // 2026
            Console.WriteLine(date.Month);  // 1
            Console.WriteLine(date.Day);    // 30
            
            if( file.Extension == ".txt" &&
                file.FullName != " " &&
                file.Length > 30 &&
                file.CreationTime < maxDate
            )
            {
                yield return file;
            }
        }
    }




    public static IEnumerable<FileInfo> StaticFindFiles(
    string directory,
    DateTime maxDate)
    {
        foreach(string name in Directory.EnumerateFiles( Path.Combine(Directory.GetCurrentDirectory(),directory), "*",SearchOption.AllDirectories))
        {
            FileInfo file = new FileInfo (  name );
            DateTime date = new DateTime(2026, 1, 30);

            Console.WriteLine(date.Year);   // 2026
            Console.WriteLine(date.Month);  // 1
            Console.WriteLine(date.Day);    // 30
            
            if( Path.GetExtension(name  ) == ".txt" &&
                file.Length > 30 &&
                file.CreationTime < maxDate
            )
            {
                yield return file;
            }
        }
    }

    
    public static void Create(string name = "repo")
    {
        Directory.CreateDirectory(name);
        Directory.SetCurrentDirectory(name);
        Directory.CreateDirectory("logs");


    }




    public static void OrganizeFiles(string directory)
    {   
        int count = 0;
        //Directory.SetCurrentDirectory(directory);
        string backup = Path.Combine(directory, "backup");
        DirectoryInfo a = Directory.CreateDirectory(backup);

        foreach( string name in Directory.EnumerateFiles(directory, "*.txt",SearchOption.TopDirectoryOnly))
        {
            
                string new_path = Path.Combine(directory, "backup", Path.GetFileName(name));

                File.Copy(name,new_path,true);

                string newName =
                            Path.GetFileNameWithoutExtension(name)
                            + "_copy"
                            + Path.GetExtension(name);
                string final_path = Path.Combine(backup, newName);


                File.Move(new_path, final_path, true);
                count++;
        }

    }

    public static void Main()
        {
            string directory = Directory.GetCurrentDirectory();

            // DateTime date = new DateTime(2026, 1, 30);

            // List<FileInfo> files = FindFiles(directory, date).ToList();

            // foreach (FileInfo file in files)
            // {
            //     Console.WriteLine($"{file.Name}: {file.Length} B");
            // }

            // Console.WriteLine($"Liczba plików: {files.Count}");
            // Console.WriteLine($"Łączny rozmiar: {files.Sum(f => f.Length)} B");

            string filePath = "abc";

            using Stream a = new FileStream(filePath,FileMode.Create,FileAccess.ReadWrite);

            using CountingStream st = new CountingStream(a, leaveOpen: true);

            st.Seek(2, SeekOrigin.Begin);

            st.Seek(-2, SeekOrigin.End);

            byte[] replacement = { 99, 100 };
            st.Write(replacement, 0, replacement.Length);
        }
}
