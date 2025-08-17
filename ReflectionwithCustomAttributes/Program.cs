
using System;
using System.Reflection;

public class Program
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class ,AllowMultiple =true)]
    public class MyCustomAttribute :Attribute
    {
        public string Description {  get; set; }

        public MyCustomAttribute(string description)
        {
            Description = description;
        }
    }

    [MyCustom("This is my class Attrbiute")]
    public class MyClass
    {
        [MyCustom("This Is my Methd Attribute")]
        public void Method()
        {
            // Method implementation
        }
    }


    static void Main(string[] args)
    {
        Type TypeClass = typeof(MyClass);
        object[] ClassAttributes = TypeClass.GetCustomAttributes(typeof(MyClass), true);
        foreach (MyCustomAttribute Attribute in ClassAttributes)
        {
            Console.WriteLine($"Class Attribute: {Attribute.Description}");
        }

        // Get method-level attributes
        MethodInfo methodInfo = TypeClass.GetMethod("MyMethod");
        object[] methodAttributes = methodInfo.GetCustomAttributes(typeof(MyCustomAttribute), false);
        foreach (MyCustomAttribute attribute in methodAttributes)
        {
            Console.WriteLine($"Method Attribute: {attribute.Description}");
        }
    }
}

