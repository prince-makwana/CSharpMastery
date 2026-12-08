namespace CSharpMastery.Reflection;

public static class Demo
{
    public static void Run()
    {
        Type type = typeof(Sample);
        foreach (var property in type.GetProperties())
            Console.WriteLine(property.Name);
    }
    private sealed class Sample
    {
        public int Value { get; init; }
    }
}