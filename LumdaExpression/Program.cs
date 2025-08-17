using System;

//public class Program
//{
//    static Func<int, int> Squer = SquereMethod;
//    static int SquereMethod(int x)
//    {
//        return (x * x);
//    }

//    static void Main(string[] args)
//    {

//        var result = Squer(5);
//        Console.WriteLine($"this squer of 5 is {result}");

//        Console.WriteLine();
//    }
//}

//// othr way using Lumda Experission
/// <summary>
/// we usesit wjene we want use funaction we not use it in future and have single body
/// </summary>
//public class Program
//{
//    static Func<int, int> Squer = x=> x * x;


//    static void Main(string[] args)
//    {

//        var result = Squer(5);
//        Console.WriteLine($"this squer of 5 is {result}");

//        Console.WriteLine();
//    }
//}
///// other exam
///


//[[[[[[
//static void Main(string[] args)
//{
//    Action ParameterLessAction = ParameterLessMethod;

//    Action<int> ActionWithIntParameter = ActionWithIntParameterMethod;
//    Action<string, int> ActionWithMultipleParameter = ActionWithMultipleParameterMethod;

//    ParameterLessAction();
//    ActionWithIntParameter(20);
//    ActionWithMultipleParameter("Hello ", 88);

//    Console.ReadKey();
//}

//private static void ParameterLessMethod()
//{
//    Console.WriteLine("\nParameterLessMethod");
//}
//private static void ActionWithIntParameterMethod(int x)
//{
//    Console.WriteLine("\n ActionWithIntParameterMethod = " + x);
//}
//private static void ActionWithMultipleParameterMethod(string Text, int x)
//{
//    Console.WriteLine("\n ActionWithMultipleParameterMethod = " + Text + " and " + x);
//}

//]]]]]]]]]


//public class Program
//{
//    static void Main(string[] args)
//    {

//       Action ParameterLessAction = () =>
//       {
//           Console.WriteLine("this is paramterless action");
//       };

//        Action<int> ActionWithIntParameter = (x) => {
//            Console.WriteLine("Action with int paratmetr : " + x);
//        };
//        Action<string ,int> ActionWithMultipltParatmetrs = (str, num)=>
//        { 
//            Console.WriteLine($"Action with strig and int parametr : {str} --  {num}");
//        };


//        ParameterLessAction();
//        ActionWithIntParameter(20);
//        ActionWithMultipltParatmetrs("Hello", 10);

//        Console.WriteLine();
//    }
//}



/// opeartion exam
/// 

//public class Program
//{
//    delegate int Operation (int num1 , int num2);
//    static void ExecuteOperation(int num1 , int num2 ,Operation operation)
//    {
//        var result = operation(num1 , num2);
//        Console.WriteLine($"Result Opertion  = {result}");
//    }
//    static void Main(string[] args)
//    {
//        ExecuteOperation(2, 6, (x ,y)=> x + y);
//        ExecuteOperation(20, 6, (x ,y)=> x - y);
//        ExecuteOperation(4, 3, (x, y) => x * y);

//        Console.WriteLine();
//    }
//}


// other way
public class Program
{
   
    static void ExecuteOperation(int num1, int num2, Func<int,int,int> operation)
    {
        var result = operation(num1, num2);
        Console.WriteLine($"Result Opertion  = {result}");
    }
    static void Main(string[] args)
    {
        // this is true way
        //ExecuteOperation(2, 6, (x, y) => x + y);
        //ExecuteOperation(20, 6, (x, y) => x - y);
        //ExecuteOperation(4, 3, (x, y) => x * y);

        Func<int,int,int> Add =(x,y)=> x + y;   
        Func<int,int,int> Sub =(x,y)=> x - y;
        ExecuteOperation(2, 6,Add);
        ExecuteOperation(20, 6, Sub);
        Console.WriteLine();
    }
}

