
using Microsoft.Win32;
using System;


public class Program
{
    static void Main(string[] args)
    {
        string KeyPath = @"HKEY_CURRENT_USER\SOFTWARE\MYSOFTWARE";
        string valueName = "MyName";
        try
        {
            var value= Registry.GetValue(KeyPath, valueName, null) as string;
            if (value != null)
            {
                Console.WriteLine($"The value of {valueName} is: {value}");
            }
            else
            {
                Console.WriteLine($"Value {valueName} not found in the Registry.");
            }
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

