
using System.Diagnostics.Tracing;
using System.Runtime.InteropServices;


using System;
using System.IO;

public class Program
{
    public static void ProcessLogs(string inputPath, string outputPath)
    {
        using Stream st  =  new FileStream(inputPath, FileMode.Open, FileAccess.Read);

        using StreamReader str = new StreamReader(st);
        

        string? a;
        int count = 0;
        int countAll = 0;
        
        while( ( a = str.ReadLine() ) != null )
        {   
            countAll++;
            if(a.Contains("ERROR"))
            {   
                count++;
                using StreamWriter stw = new StreamWriter(outputPath,true);

                string s = $"{countAll}" + a;
                stw.WriteLine(s);
              
            }
        }
        Console.WriteLine(count.ToString(),countAll.ToString());
    }


    public static void ProcessBinaryFile(
        string inputPath,
        string outputPath,
        int bufferSize)
    {

        if (bufferSize <= 0)throw new ArgumentOutOfRangeException(nameof(bufferSize));
        using Stream ReadStream = new FileStream(inputPath,FileMode.Open, FileAccess.Read);

        using Stream WriteStream = new FileStream(outputPath,FileMode.Create ,  FileAccess.Write);

        byte []buffor = new byte[bufferSize];
        int count = 0;
        int b;
        int read = 0 ;

        while ((b = ReadStream.Read(buffer,read,bufferSize - read )) != -1)
        {
            read += b;

            buffor[count] = (byte)b;
            count++;

            if (count == bufferSize)
            {
                WriteStream.Write(buffor, 0, bufferSize);
                count = 0;
            }
        }
        if(count > 0)
        {
            WriteStream.Write(buffor, 0, count);
        }
    }   
    public static void st()
    {
        using FileStream stream = new FileStream(
            "data.txt",
            FileMode.Open,
            FileAccess.Read
        );
        
        int b;

        while ((b = stream.ReadByte()) != -1)
        {
            Console.WriteLine(b);
        }
    }

    public static void  Main(string[] args)
    {
        
    }
}

