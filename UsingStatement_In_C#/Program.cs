
//using AbdullahBawazeer = System.Console;
//namespace UsingStatement_In_C_
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            AbdullahBawazeer.WriteLine("Hello, World!");
//        }
//    }
//}


//C# using static directive

//using System;
//using static System.Math;
//namespace UsingStatement_In_C_
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            var result = Sqrt(5);
//            Console.WriteLine("Squre root of 5 = " + result);
//            Console.ReadKey();
//        }
//    }
//}

// deffrence between using //using static System.Math;

using System;
namespace UsingStatement_In_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var result = Math.Sqrt(5);
            Console.WriteLine("Squre root of 5 = " + result);
            Console.ReadKey();
        }
    }
}

