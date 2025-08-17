


public class Program
{
    static void Main(string[] args)
    {
        Type myType = typeof(string);
        Console.WriteLine("Type Inforamtion :");
        Console.WriteLine($"Name :{myType.Name} .");
        Console.WriteLine($"FullName: {myType.FullName} .");
        Console.WriteLine($"Is Class : {myType.IsClass} .");

        Console.ReadKey();
    }
}

