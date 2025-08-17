



public class Program
{
    static Predicate<int> IsEventPredicate = IsEven;

    static bool IsEven (int x)
    {
        return (x% 2  == 0);
    }
    static void Main(string[] args)
    {
        var result = IsEventPredicate(5);
        Console.WriteLine($"Is Number 5 even ? " + result);
        Console.ReadKey();
    }
}

