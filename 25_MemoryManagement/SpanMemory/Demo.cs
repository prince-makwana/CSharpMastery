namespace CSharpMastery.SpanMemory;

public static class Demo
{
    public static void Run()
    {
        int[] data = [1, 2, 3, 4];
        Span<int> middle = data.AsSpan(1, 2);
        middle[0] = 9;
        Console.WriteLine(string.Join(", ", data));
    }

}