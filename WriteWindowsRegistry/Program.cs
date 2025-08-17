using Microsoft.Win32;

namespace WriteWindowsRegistry
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\MYSOFTWARE";
            string ValueName = "MyName";
            string ValueData = "Abdullah Bawazeer";
            try
            {
                Registry.SetValue(KeyPath, ValueName, ValueData, RegistryValueKind.String);
                Console.WriteLine($"Value {ValueName} successfully written to the Registry.");

            }
            catch(Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            Console.WriteLine("Hello, World!");
        }
    }
}
