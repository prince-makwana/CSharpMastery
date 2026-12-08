namespace CSharpMastery.Dictionaries;

public static class Demo
{
    public static void Run()
    {
        var counts = new Dictionary<string, int> { ["apple"] = 2 };
        if (counts.TryGetValue("apple", out int count))
            Console.WriteLine(count);
    }

}