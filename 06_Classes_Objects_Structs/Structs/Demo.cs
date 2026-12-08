namespace CSharpMastery.Structs;

public static class Demo
{
    public static void Run()
    {
        var first = new Point(1, 2);
        var second = first with { X = 9 };
        Console.WriteLine($"{first} / {second}");
    }
    private readonly record struct Point(int X, int Y);
}