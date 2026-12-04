

public class Program
{
    public static void ProcessFile(string path)
    {
        string path2 = Path.Combine(path,"directory");

        Directory.CreateDirectory(path2);

        string path3 = Path.Combine(path2 , "data.txt");
        

       //File.Create(path3);

       File.WriteAllLines(path3,new String[]{"content", "C#" , "hard"});

       FileInfo a = new FileInfo(path3);

       Console.WriteLine(a.Length); 

       File.AppendAllLines(path3,new String[]{"czwartaLinijka"});

       String[] strings = File.ReadAllLines(path3); 
       
       foreach (string line in strings)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine($"Liczba linii: {strings.Length}");
     

       string path4 = Path.Combine(path2,"data_backup.txt");

       File.Copy(path3,path4,true);

       string backupPath = Path.Combine(path2, "backup.txt"); 
       File.Move(path4, backupPath, true); 
       
       if (File.Exists(backupPath))
        {
                Console.WriteLine("Plik istnieje");
        }
    }
    public static void CleanDirectory(string directory)
    {
        int Count = 0;
        foreach(String name in Directory.EnumerateFiles(directory,"*.tmp", SearchOption.TopDirectoryOnly))
        {
            FileInfo info = new FileInfo(name);

            if(info.Length < 100)
            {
                File.Delete(name);
                Count++;
            }
        }
        Console.WriteLine(Count);
    }   


    public static void Main()
        {
            string directory = Directory.GetCurrentDirectory();

            DateTime date = new DateTime(2026, 1, 30);

            List<FileInfo> files = FindFiles(directory, date).ToList();

            foreach (FileInfo file in files)
            {
                Console.WriteLine($"{file.Name}: {file.Length} B");
            }

            Console.WriteLine($"Liczba plików: {files.Count}");
            Console.WriteLine($"Łączny rozmiar: {files.Sum(f => f.Length)} B");
    }
}