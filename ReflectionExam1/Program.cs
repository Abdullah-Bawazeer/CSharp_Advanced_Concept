
using System.Reflection;

public class Program
{
    static void Main(string[] args)
    {
        // Get the assembly containing the System.String type
        Assembly mscorlib = typeof(string).Assembly;


        // Get the System.String type
        Type stringType = mscorlib.GetType("System.String");

        if (stringType != null)
        {
            Console.WriteLine("Method of the System.String Class :\n");
            var stringMethod = stringType.GetMethods(BindingFlags.Public | BindingFlags.Instance).OrderBy(x=>x.Name);
            foreach (var method in stringMethod)
            {
                Console.WriteLine($"{method.ReturnType} {method.Name}  ({GetParameterList(method.GetParameters())})");
                //Console.WriteLine($"{method.ReturnType} {method.Name}  ({method.GetParameters})");
            }

        }

        Console.ReadKey();
    }

    static string GetParameterList(ParameterInfo[] parameters)
    {
        return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType} {parameter.Name}"));
    }
}

