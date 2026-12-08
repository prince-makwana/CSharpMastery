namespace CSharpMastery.ExtensionMethods;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine("one two three".WordCount());
    }

    public static int WordCount(this string text)
        => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}