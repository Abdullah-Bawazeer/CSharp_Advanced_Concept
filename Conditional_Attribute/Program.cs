//using System;
//using System.Diagnostics;


//public class MyClass
//{
//    [Conditional("DEBUG")]
//    public void DebugMethod()
//    {
//        Console.WriteLine("Debug Method executed");
//    }

//    public void NormalMethod()
//    {
//        Console.WriteLine("Normal Method executed");
//    }
//}
//public class Program
//{
//    static void Main(string[] args)
//    {
//        MyClass myClass = new MyClass();
//        myClass.DebugMethod();
//        myClass.NormalMethod();
//        Console.ReadKey();
//    }
//}

//// other exam custemn conditional
///

#define TRACE_ENABLED   
//#define NAME //other way to define Symbols if we don't want write here 
// click on project choose property -- choose build and put the defind in bok conditional symbold
using System;
using System.Diagnostics;


public class TraceExam
{
    [Conditional("TRACE_ENABLED")]
    public static void LogTrace(string message)
    {
        Console.WriteLine($"[Trace] {message}");
    }
    [Conditional("NAME")]
    public static void PrintMyName(string Name)
    {
        Console.WriteLine($"My Name is  {Name}");
    }
    static void Main(string[] args)
    {
        LogTrace("this Trace message  will be only Included only If TRACE_ENABLED is Defined");
        PrintMyName("Abdullah Bawazeer");
        Console.WriteLine("Rest of The Programm");
        Console.ReadKey();
    }
}

