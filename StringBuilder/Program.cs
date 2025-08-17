using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
public class Program
{
    static void Main(string[] args)
    {
        int Itereation = 200000;
        Stopwatch stopwatch1 = new Stopwatch();
        stopwatch1.Start();
        ConcatentaeString(Itereation);
        stopwatch1.Stop();
        Console.WriteLine($"string Concatenation using string + took {stopwatch1.ElapsedMilliseconds.ToString()} ms");

        Stopwatch stopwatch2 = new Stopwatch();
        stopwatch2.Start();
        ConcatentaeStringBuilder(Itereation);
        stopwatch2.Stop();
        Console.WriteLine($"string Concatenation using string Builder + took {stopwatch2.ElapsedMilliseconds.ToString()} ms");
       
        Console.ReadKey();
    }

    static void ConcatentaeString(int Itereation)
    {
        string result ="";
        for (int i = 0; i < Itereation; i++)
        {
            result += "a";

        }
       
    }

    static void ConcatentaeStringBuilder(int Itereation)
    {
        StringBuilder stringBuilder = new StringBuilder();
        for (int i = 0; i < Itereation; i++)
        {
            stringBuilder.Append("a");

        }
        string result = stringBuilder.ToString();
    }
}


//using System;
//using System.Text;

//public class Program
//{
//    public static void Main()
//    {
//        Console.WriteLine("--- StringBuilder Demonstrations ---");

//        // 1. CONSTRUCTORS
//        // Creating a StringBuilder with an initial value and capacity
//        StringBuilder sb = new StringBuilder("Initial Text.", 50);
//        Console.WriteLine($"\n1. Initial state: \"{sb}\" (Length: {sb.Length}, Capacity: {sb.Capacity})");

//        // 2. APPENDING METHODS
//        Console.WriteLine("\n--- Appending Methods ---");

//        // Append(): Adds a string to the end
//        sb.Append(" This is a new part.");
//        Console.WriteLine($"After Append: \"{sb}\"");

//        // AppendLine(): Adds a string followed by a new line
//        sb.AppendLine(" This is a new line.");
//        sb.AppendLine("Another new line.");
//        Console.WriteLine($"After AppendLine: \"{sb}\"");

//        // AppendFormat(): Adds a formatted string with placeholders
//        sb.AppendFormat("The number is {0} and the date is {1:d}.", 100, DateTime.Now);
//        Console.WriteLine($"After AppendFormat: \"{sb}\"");

//        // 3. MODIFYING METHODS
//        Console.WriteLine("\n--- Modifying Methods ---");

//        // Insert(): Inserts a string at a specific index
//        // We'll insert "Important " at the beginning (index 0)
//        sb.Insert(0, "Important ");
//        Console.WriteLine($"After Insert: \"{sb}\"");

//        // Replace(): Replaces all occurrences of a string with another
//        sb.Replace("Text", "Message");
//        Console.WriteLine($"After Replace: \"{sb}\"");

//        // Remove(): Removes a number of characters from a specific index
//        // Let's remove the first 11 characters ("Important ")
//        sb.Remove(0, 11);
//        Console.WriteLine($"After Remove: \"{sb}\"");

//        // 4. UTILITY METHODS
//        Console.WriteLine("\n--- Utility Methods ---");

//        // ToString(): Converts the StringBuilder to an immutable string
//        string finalString = sb.ToString();
//        Console.WriteLine($"Final string result: \"{finalString}\"");

//        // Clear(): Resets the StringBuilder to an empty state
//        sb.Clear();
//        Console.WriteLine($"After Clear: \"{sb}\" (Length: {sb.Length})");

//        Console.WriteLine("\nPress any key to exit...");
//        Console.ReadKey();
//    }
//}
