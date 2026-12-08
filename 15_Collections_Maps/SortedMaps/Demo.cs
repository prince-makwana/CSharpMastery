namespace CSharpMastery.SortedMaps;

public static class Demo
{
    public static void Run()
    {
        var prices = new SortedDictionary<string, decimal> { ["pear"] = 2m, ["apple"] = 1m };
        foreach (var pair in prices)
            Console.WriteLine($"{pair.Key}: {pair.Value}");
    }

}