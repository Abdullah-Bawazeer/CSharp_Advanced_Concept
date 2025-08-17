using System;
using System.Threading.Tasks;


class Program
{
    static void Main()
    {
        // Define the number of iterations
        int numberOfIterations = 10;


        //// Use Parallel.For to execute the loop in parallel
        //Parallel.For(0, numberOfIterations, i =>
        //{
        //    Console.WriteLine($"Executing iteration {i} on thread {Task.CurrentId}");
        //    // Simulate some work
        //    Task.Delay(1000).Wait();
        //});


        //Console.WriteLine("All iterations completed.");



        Parallel.For(1,100, i =>
        {
            Console.WriteLine($"Executing iteration {i} on thread {Task.CurrentId}");
            // Simulate some work
            Task.Delay(1000).Wait();
        });
         Console.WriteLine("All iterations completed.");
        Console.ReadKey();
    }
}

//Not using lamda

//public class Program
//{
//    static void Main(string[] args)
//    {
//        int numberOfIteretion = 10;
//        Parallel.For(0, numberOfIteretion, ProcessIteraion);

//        Console.WriteLine("All Iteretion complated!");
//        Console.ReadKey();
//    }

//    static void ProcessIteraion(int i)
//    {
//        Console.WriteLine($"Exectuate Iteretion {i} on threed {Task.CurrentId}");
//       Task.Delay(1000).Wait();
//    }
//}