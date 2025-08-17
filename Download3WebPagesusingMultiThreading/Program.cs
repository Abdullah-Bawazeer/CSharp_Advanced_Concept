using System;
using System.Net;
using System.Threading;

namespace Download3WebPagesUsingMultiThreading
{
    internal class Program
    {
        static void DownloadAndPrint(string url)
        {
            try
            {
                string content;
                using (WebClient client = new WebClient())
                {
                    Thread.Sleep(100);
                    content = client.DownloadString(url);
                }
                Console.WriteLine($"{url} : {content.Length} characters downloaded");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading {url}: {ex.Message}");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("\tThreads starting");

            Thread t1 = new Thread(() => DownloadAndPrint("https://www.cnn.com"));
            Thread t2 = new Thread(() => DownloadAndPrint("https://www.amazon.com"));
            Thread t3 = new Thread(() => DownloadAndPrint("https://www.ProgrammingAdvices.com"));

            t1.Start();
            Console.WriteLine("Thread 1 started...");

            t2.Start();
            Console.WriteLine("Thread 2 started...");

            t3.Start();
            Console.WriteLine("Thread 3 started...");

            t1.Join();
            t2.Join();
            t3.Join();

            Console.WriteLine("Done executing all three threads");

            Console.ReadKey();
        }
    }
}
