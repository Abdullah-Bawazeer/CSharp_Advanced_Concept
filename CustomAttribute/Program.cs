
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class,AllowMultiple =true)]
public class MyCustomAttribute:Attribute
{
    public string Role {  get; set; }

    public MyCustomAttribute(string role)
    {
        Role = role;
    }
}

[MyCustom("This is a class attribute")]
class MyClass
{
    [MyCustom("This is a method attribute")]
    public void MyMethod()
    {
        // Method implementation
    }
}


public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}

