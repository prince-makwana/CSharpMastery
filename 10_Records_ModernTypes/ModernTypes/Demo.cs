namespace CSharpMastery.ModernTypes;

public static class Demo
{
    public static void Run()
    {
        string? optional = null;
        Console.WriteLine(optional?.Length ?? 0);
        var item = new Item { Name = "Book" };
        Console.WriteLine(item.Name);
    }
    private sealed class Item
    {
        public required string Name { get; init; }
    }
}