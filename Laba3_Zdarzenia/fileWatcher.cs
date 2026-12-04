using System;
using System.IO;
using System.Threading;

public class RepositoryWatcher
{
    private int created = 0;
    private int changed = 0;
    private int deleted = 0;
    private int renamed = 0;

    public void Start(string directory)
    {
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException(directory);

        using FileSystemWatcher watcher = new FileSystemWatcher(directory)
        {
            Filter = "*.cs",
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName
                         | NotifyFilters.LastWrite
                         | NotifyFilters.CreationTime
                         | NotifyFilters.Size,
            EnableRaisingEvents = false
        };

        watcher.Created += (sender, e) =>
        {
            Interlocked.Increment(ref created);

            Console.WriteLine($"[CREATED] {e.FullPath}");
        };

        watcher.Changed += (sender, e) =>
        {
            Interlocked.Increment(ref changed);

            Console.WriteLine($"[CHANGED] {e.FullPath}");
        };

        watcher.Deleted += (sender, e) =>
        {
            Interlocked.Increment(ref deleted);

            Console.WriteLine($"[DELETED] {e.FullPath}");
        };

        watcher.Renamed += (sender, e) =>
        {
            Interlocked.Increment(ref renamed);

            Console.WriteLine(
                $"[RENAMED] {e.OldFullPath} -> {e.FullPath}");
        };

        watcher.Error += (sender, e) =>
        {
            Console.WriteLine(
                $"[ERROR] {e.GetException().Message}");
        };

        Console.WriteLine($"Monitoring: {directory}");
        Console.WriteLine("Press Enter to stop.");

        watcher.EnableRaisingEvents = true;

        Console.ReadLine();

        watcher.EnableRaisingEvents = false;

        Console.WriteLine("\nStatistics:");
        Console.WriteLine($"Created: {created}");
        Console.WriteLine($"Changed: {changed}");
        Console.WriteLine($"Deleted: {deleted}");
        Console.WriteLine($"Renamed: {renamed}");
    }
}

public class Program
{
    public static void Main()
    {
        string repo = Path.Combine(
            Directory.GetCurrentDirectory(), "repo");

        Directory.CreateDirectory(repo);

        RepositoryWatcher watcher = new RepositoryWatcher();

        watcher.Start(repo);
    }
}