namespace CSharpMastery.PropertyPatterns;

public static class Demo
{
    public static void Run()
    {
        Person? person = new("Ada", 36);
        string category = person switch
        {
            { Name: "Ada", Age: >= 18 } => "Adult Ada",
            { Age: >= 18 } => "Adult",
            null => "Missing",
            _ => "Minor"
        };
        Console.WriteLine(category);
    }

    private sealed record Person(string Name, int Age);
}