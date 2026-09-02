// 26_Reflection_Attributes examples
using System;
using System.Reflection;

// Define a custom attribute
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = false)]
public sealed class InfoAttribute : Attribute
{
    public string Description { get; }
    public InfoAttribute(string description) => Description = description;
}

[Info("Sample data class for reflection demo")]
public class SampleData
{
    public int Id { get; set; }
    public string Name { get; set; }
    private double _value;
    public SampleData(int id, string name, double value)
    {
        Id = id;
        Name = name;
        _value = value;
    }
    public void Display() => Console.WriteLine($"Id={Id}, Name={Name}, Value={_value}");
    private void Hidden() => Console.WriteLine("Hidden method");
}

class Program
{
    static void Main()
    {
        // Obtain Type information
        Type t = typeof(SampleData);
        Console.WriteLine($"Inspecting type: {t.FullName}\n");

        // List properties
        Console.WriteLine("Properties:");
        foreach (var prop in t.GetProperties())
            Console.WriteLine($" - {prop.Name} ({prop.PropertyType.Name})");

        // List fields (including private)
        Console.WriteLine("Fields:");
        foreach (var field in t.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            Console.WriteLine($" - {field.Name} ({field.FieldType.Name})");

        // List methods
        Console.WriteLine("Methods:");
        foreach (var method in t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            Console.WriteLine($" - {method.Name}");

        // Retrieve custom attribute
        var infoAttr = t.GetCustomAttribute<InfoAttribute>();
        if (infoAttr != null)
            Console.WriteLine($"\nCustom attribute Info: {infoAttr.Description}");

        // Create instance via reflection
        var ctor = t.GetConstructor(new[] { typeof(int), typeof(string), typeof(double) });
        var instance = (SampleData)ctor?.Invoke(new object[] { 1, "Demo", 3.14 });
        instance.Display();
    }
}
