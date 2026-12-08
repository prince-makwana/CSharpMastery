namespace CSharpMastery.Lists;

public static class Demo
{
    public static void Run()
    {
        var items = new List<string> { "a", "b" };
        items.Add("c");
        items.Remove("a");
        Console.WriteLine(string.Join(", ", items));
    }

}