namespace CSharpMastery.AccessLevels;

public static class Demo
{
    public static void Run()
    {
        var box = new Box(7);
        Console.WriteLine(box.Value);
    }
    private sealed class Box(int value)
    {
        public int Value { get; } = value;
    }
}