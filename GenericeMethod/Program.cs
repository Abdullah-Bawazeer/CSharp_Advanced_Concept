using System;
//public class Utilty
//{
//    public static T Swap<T>(ref T first, ref T Second)
//    {
//        T temp = first;
//        first = Second;
//        Second = temp;
//        return temp;
//    }
//}

//public class Program
//{
//    static void Main(string[] args)
//    {
//        int a = 5, b = 10;
//        Console.WriteLine($"Before Swap a ={a} and b = {b}");

//        Utilty.Swap(ref a, ref b);
//        Console.WriteLine($"After swap: a = {a}, b = {b}");
//        Console.WriteLine();
//        // Usage with strings
//        string x = "Hello", y = "World";
//        Console.WriteLine($"Before swap: x = {x}, y = {y}");
//        Utilty.Swap(ref x, ref y);
//        Console.WriteLine($"After swap: x = {x}, y = {y}");
//    }
//}




/////// other exam
///

public class GenericeClass<T>
{
    public T Content { get; set; }

    public GenericeClass(T content)
    {
        Content = content;
    }

    public T GetContent()
    {
        return Content;
    }
}

public class Program
{
    static void Main(string[] args)
    {
        GenericeClass<int> intClass = new GenericeClass<int>(40);
        Console.WriteLine($"the value of int class = {intClass.Content + 10}");

        GenericeClass<string> strClass = new GenericeClass<string>("40");
        Console.WriteLine($"the value of string class = {strClass.Content + 10}");
        Console.ReadKey();
    }
}

