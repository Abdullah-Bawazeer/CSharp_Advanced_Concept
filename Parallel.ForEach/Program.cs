using System;
using System.Net;
using System.Threading.Tasks;
    internal class Program
    {
        static List<string> urls = new List<string>()
        {
            "Url1",
            "Url2",
            "Url3"
        };
        static void Main(string[] args)
        {
            Parallel.ForEach(urls, url =>
            {
                DownloadFile(url);
            });
                Console.WriteLine("Hello, World!");
        }

        private static void DownloadFile(string url)
        {
            Console.WriteLine(url);
        }
}




//class Program
//{
//    static List<string> urls = new List<string>
//    {
//        "https://www.cnn.com",
//        "https://www.amazon.com",
//        "https://www.programmingadvices.com"
//    };


//    static void Main()
//    {

//        // Use Parallel.ForEach to download the web pages concurrently
//        Parallel.ForEach(urls, url =>
//        {
//            DownloadContent(url);

//        });


//        Console.WriteLine("Done!");
//        Console.ReadKey();
//    }


//    static void DownloadContent(string url)
//    {
//        string content;


//        using (WebClient client = new WebClient())
//        {
//            // Simulate some work by adding a delay
//            Thread.Sleep(100);


//            // Download the content of the web page
//            content = client.DownloadString(url);
//        }


//        Console.WriteLine($"{url}: {content.Length} characters downloaded");
//    }
//}
