
public class Utilty
{
    public static T Swap<T>(ref T first , ref T Second)
    {
        T temp = first;
        first = Second;
        Second = temp;
        return temp;
    }
}

public class Program
{
    static void Main(string[] args)
    {
        int a = 5, b = 10;
        Console.WriteLine($"Before Swap a ={a} and b = {b}");

        Utilty.Swap(ref a, ref b);
        Console.WriteLine($"After swap: a = {a}, b = {b}");
        Console.WriteLine();

    }
}

