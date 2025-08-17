using System;

//public class Program
//{
//    static void Main(string[] args)
//    {
//        // Declare a nullable int using Nullable<T>
//        Nullable<int> nullableInt1 = null;

//        int? nullableInt2= null;

//        if(nullableInt1.HasValue)
//        {
//            Console.WriteLine("nullableInt1 has a value: " + nullableInt1.Value);
//        }
//        else
//        {
//            Console.WriteLine("nullableInt1 is null.");
//        }

//        if (nullableInt2.HasValue)
//        {
//            Console.WriteLine("nullableInt2 has a value: " + nullableInt2.Value);
//        }
//        else
//        {
//            Console.WriteLine("nullableInt2 is null.");
//        }

//        // Using the null-coalescing operator
//        int result = nullableInt1 ?? 0;
//        Console.WriteLine("Using null-coalescing operator: " + result);
//        string stringResult = nullableInt2?.ToString();
//        Console.WriteLine("String representation: " + (stringResult ?? "null"));
//        Console.ReadKey();
//    }
//}


/// Exam 2
/// 

public class Program
{
    static void Procedure1(string Name, Nullable<int> age)
    {
        Console.WriteLine($"Name is  : {Name}");
        if (age.HasValue)
        {

            Console.WriteLine($"Age is  : {age}");
        }
        else
            Console.WriteLine("age is null");
    }
    static void Procedure2(string Name, int? age)
    {
        Console.WriteLine($"Name is  : {Name}");
        if (age.HasValue)
        {

            Console.WriteLine($"Age is  : {age}");
        }
        else
            Console.WriteLine("age is null");
    }
    static void Main(string[] args)
    {
        Procedure1("Abdullah Bawazeer", 23);
        Procedure1("Abdullah Bawazeer", null);

        Procedure2("Ali Bawazeer", 35);
        Procedure2("Ali Bawazeer", null);
        Console.ReadKey();
    }
}

