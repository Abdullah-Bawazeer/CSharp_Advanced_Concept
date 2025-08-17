using System;
using System.Net;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Download3WebPagesUsingMultiThreading
{
    public class Program
    {
        static async Task DownloadAndPrintAsync(string url ,Action<string> OnDownloadComplated)
        {
            try
            {
                string content;
                using (WebClient client = new WebClient())
                {
                     await  Task.Delay(100);
                    content = await client.DownloadStringTaskAsync(url);
                    OnDownloadComplated?.Invoke(content);
                }
                //Console.WriteLine($"{url} : {content.Length} characters downloaded");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading {url}: {ex.Message}");
            }
        }

        static async Task Main(string[] args)
        {
            Console.WriteLine("\t Starting Tasks...... ");

            Task t1 = DownloadAndPrintAsync("https://www.cnn.com" ,(x)=>
            Console.WriteLine($"https://www.cnn.com : {x.Length} characters downloaded"));
            Console.WriteLine("\t  Task1 started...... ");

            Task t2 = DownloadAndPrintAsync("https://www.amazon.com", (x) =>
            Console.WriteLine($"https://www.amazon.com : {x.Length} characters downloaded"));
            Console.WriteLine("\t  Task2 started...... ");
            Task t3 = DownloadAndPrintAsync("https://www.ProgrammingAdvices.com", (x) =>
            Console.WriteLine($"https://www.ProgrammingAdvices.com : {x.Length} characters downloaded"));
            Console.WriteLine("\t  Task2 started...... ");

            await Task.WhenAll(t1, t2, t3);
           
            Console.WriteLine(" \n Done all tasks finshed Executed ...");


            Console.ReadKey();
        }
    }
}
