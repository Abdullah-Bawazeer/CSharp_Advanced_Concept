using System;
//delegate int SquereDelegate(int x);

//public class Program
//{
//    public static int SquereMethod(int x)
//    {
//        return (x * x);
//    }

//    static void Main(string[] args)
//    {
//        //SquereDelegate squer = new SquereDelegate(SquereMethod);
//        SquereDelegate squer = SquereMethod;
//        var result = squer(5);
//        Console.WriteLine($"this squer of 5 is {result}");

//        Console.WriteLine();
//    }
//}


// func delegeate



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



///////////////////////////////////// fourth
///

public class Program
{
    public class DataProcessor
    {
        //public delegate int Op(int x);
        //public List<int> ProcessNumbers(List<int> Numbers, Op Operation)
        //{
        //    List<int> Result = new List<int>();
        //    foreach (int num in Numbers)
        //    {
        //        Result.Add(Operation(num));
        //    }
        //    return Result;
        //}
        // like way in above
        public List<int> ProcessNumbers(List<int> Numbers, Func<int, int> Operation)
        {
            List<int> Result = new List<int>();
            foreach (int num in Numbers)
            {
                Result.Add(Operation(num));
            }
            return Result;
        }

    }

    // دوال العمليات المحددة
    public static int Square(int num)
    {
        return num * num;
    }

    public static int Double(int num)
    {
        return num * 2;
    }

    public static int AddTen(int num)
    {
        return num + 10;
    }

    static void Main(string[] args)
    {
        DataProcessor processor = new DataProcessor();
        List<int> myNumbers = new List<int> { 1, 2, 3, 4, 5 };

        Console.WriteLine("Original Numbers: " + string.Join(", ", myNumbers));
        // تطبيق عملية التربيع باستخدام Func
        List<int> squaredNumbers = processor.ProcessNumbers(myNumbers, Square);
        Console.WriteLine("Squared Numbers: " + string.Join(", ", squaredNumbers));
        // Output: Squared Numbers: 1, 4, 9, 16, 25

        // تطبيق عملية المضاعفة باستخدام Func (باستخدام Lambda Expression)
        // Lambda Expression هي طريقة مختصرة لتعريف دالة مجهولة الهوية يمكن تحويلها إلى Func
        List<int> doubledNumbers = processor.ProcessNumbers(myNumbers, x => x * 2);
        Console.WriteLine("Doubled Numbers: " + string.Join(", ", doubledNumbers));
        // Output: Doubled Numbers: 2, 4, 6, 8, 10

        // تطبيق عملية إضافة 10 باستخدام Func
        List<int> addedTenNumbers = processor.ProcessNumbers(myNumbers, AddTen);
        Console.WriteLine("Numbers + 10: " + string.Join(", ", addedTenNumbers));
        // Output: Numbers + 10: 11, 12, 13, 14, 15
        Console.WriteLine();
    }


}