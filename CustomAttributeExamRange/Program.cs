
using System.Numerics;
using System.Reflection;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class RangeAttribute : Attribute
{
    public int Min { get; set; }
    public int Max { get; set; }
    public string ErrorMassage { get; set; }

    public RangeAttribute(int min, int max)
    {
        this.Min = min;
        this.Max = max;
    }
}
public class Program
{
    public class Person
    {
        [Range(18,99,ErrorMassage ="Age must be bettween 18 and 99")]
        public int Age { get; set; }
        [Range(3, 9, ErrorMassage = "Experiance must be bettween 3 and 9")]
        public int Experiance { get; set; }
        public string Name { get; set; }
    }
    static void Main(string[] args)
    {
        Person person = new Person() { Age = 10 ,Name="Abdullah Bawazeer" ,Experiance = 98};
     
        if(ValidatePerson(person))
        {
            Console.WriteLine("Person is Valid");
        }
        else
        {
            Console.WriteLine("Validation Faild!");
        }
        Console.ReadKey();
        
    }
    public static bool ValidatePerson(Person person)
    {
        Type type = typeof(Person);
        foreach (var property in type.GetProperties())
        {
            if(Attribute.IsDefined(property,typeof(RangeAttribute)))
            {
                var RangeAttribute = (RangeAttribute)Attribute.GetCustomAttribute(property, typeof(RangeAttribute));
                int value = (int) property.GetValue(person);
                if(value < RangeAttribute.Min || value > RangeAttribute.Max)
                {
                    Console.WriteLine($"Validation Faild for Property '{property.Name} :{RangeAttribute.ErrorMassage}");
                    return false;
                }

            }
        }
        return true;
    }
}

