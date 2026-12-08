namespace CSharpMastery.HashSets;

public static class Demo
{
    public static void Run()
    {
        var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "C#", "c#", "SQL"
        };
        Console.WriteLine($"Count: {tags.Count}, has c#: {tags.Contains("c#")}");
    }

}