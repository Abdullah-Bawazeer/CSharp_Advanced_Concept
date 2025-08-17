using System;
using System.Threading.Tasks;



public class Program
{
   
    static async Task Main(string[] args)
    {
        Task t1 = Task.Run(() => DownloadFile("DownLoad File1"));
        Task t2 = Task.Run(() => DownloadFile("DownLoad File2"));


        await Task.WhenAll(t1, t2);
        Console.WriteLine("Task1 and Task2 Complated");
        Console.ReadKey();
    }

    private static void DownloadFile(string FileName)
    {
        Console.WriteLine($"{FileName} : started");
        Thread.Sleep(5000);
        Console.WriteLine($"{FileName} : complated");
    }
}

