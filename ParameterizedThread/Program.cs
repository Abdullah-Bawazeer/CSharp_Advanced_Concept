
using System;

class Program
{
    static void Main()
    {
        // Note that your program is the main thread.


        // Create a new thread and start it
        Thread t1 = new Thread(()=>ThreadMethod1("Threed1"));
        t1.Start();

        Thread t2 = new Thread(()=>ThreadMethod2("threed2"));
        t2.Start();

        // if we want firts t1 and t2 execuate after that main threed we must use
        t1.Join();
        t2.Join();


        // Main thread continues its execution
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine("Main Thread: " + i);
            Thread.Sleep(1000); // Sleep for 1 second
        }
        Console.ReadKey();
    }


    static void ThreadMethod1(string threedName)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{threedName} Method1: " + i);
            Thread.Sleep(1000);
        }
    }

    static void ThreadMethod2(string ThreedName)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"{ThreedName} Method2: " + i);
            Thread.Sleep(1000);
        }
    }


}

