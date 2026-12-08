namespace CSharpMastery.Assemblies;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"Demo assembly: {typeof(Demo).Assembly.GetName().Name}");
    }

}