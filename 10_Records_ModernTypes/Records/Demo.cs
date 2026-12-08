namespace CSharpMastery.Records;

public static class Demo
{
    public static void Run()
    {
        var first = new User("Ada", 1);
        var next = first with { Id = 2 };
        Console.WriteLine($"{first} equals {next}: {first == next}");
    }
    private sealed record User(string Name, int Id);
}