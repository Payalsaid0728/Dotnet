using System;
using System.Reflection;

namespace ReflectionDemo;

class Program
{
    static void Main(string[] args)
    {
        // Create an object
        Employee emp = new Employee();

        // Get Type information using Reflection
        Type type = emp.GetType();

        // Display class name
        Console.WriteLine("Class Name: " + type.Name);

        // Display properties
        Console.WriteLine("\nProperties:");

        PropertyInfo[] properties = type.GetProperties();

        foreach (PropertyInfo property in properties)
        {
            Console.WriteLine(property.Name);
        }

        // Display methods
        Console.WriteLine("\nMethods:");

        MethodInfo[] methods = type.GetMethods();

        foreach (MethodInfo method in methods)
        {
            Console.WriteLine(method.Name);
        }

        // Invoke method dynamically
        Console.WriteLine("\nCalling Method Using Reflection:");

        MethodInfo? methodInfo =
            type.GetMethod("SayHello");

        methodInfo?.Invoke(emp, null);
    }
}