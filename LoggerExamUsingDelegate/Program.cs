
//public class Logger
//{
//    public delegate void LoggAction(string message);

//    private LoggAction _loggAction;

//    public Logger(LoggAction action)
//    {
//        _loggAction = action;
//    }

//    public void Log(string message)
//    {
//        _loggAction(message);
//    }
//}


//public class Program
//{
//    public static void PrintMassageOnScreen(string message)
//    {
//        Console.WriteLine(message);
//    }

//    public static void PrintMassageOnDabase(string message)
//    {
//        Console.WriteLine(message);
//    }

//    static void Main(string[] args)
//    {
//        Logger onScreen = new Logger(PrintMassageOnScreen);
//        Logger onDatabase = new Logger(PrintMassageOnDabase);

//        onScreen.Log("Print Massage On Screen\n");
//        onDatabase.Log("Print Massage On Database");
//    }
//}


//////// Second Exam Calculatore






//public class Program
//{
//    public delegate int Operation (int num1 , int num2);

//    public static  void Calcuate(int num1 , int num2 ,Operation op)
//    {
//        Console.WriteLine(op(num1 , num2));
//    }

//    public static int Addition(int num1 , int num2)
//    {
//       return (num1 + num2);
//    }

//    public static int Subtraction(int num1, int num2)
//    {
//        return (num1  - num2);
//    }
//    public static int Multiplication(int num1, int num2)
//    {
//        return (num1  * num2);
//    }
//    public static int Division(int num1, int num2)
//    {
//        return (num1  / num2);
//    }

//    public static void PrintMassageOnDabase(string message)
//    {
//        Console.WriteLine(message);
//    }

//    static void Main(string[] args)
//    {
//        Calcuate(10, 5, Addition);
//        Calcuate(10, 5, Subtraction);
//        Calcuate(10, 5, Multiplication);
//        Calcuate(10, 5, Division);
//    }
//}


////// third Exam Calculatore
using System;


public delegate void MyDelegate(string message);


class Program
{
    static void Main()
    {
        MyDelegate myDelegate = Method1;
        myDelegate += Method2;


        myDelegate("Hello, world!");


        myDelegate -= Method1;
        myDelegate("Another message.");
    }


    static void Method1(string message)
    {
        Console.WriteLine("Method1: " + message);
    }


    static void Method2(string message)
    {
        Console.WriteLine("Method2: " + message);
    }
}