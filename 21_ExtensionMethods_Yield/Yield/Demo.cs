namespace CSharpMastery.Yield;

public static class Demo
{
    public static void Run()
    {
        foreach (int value in Squares(3))
            Console.WriteLine(value);
    }
    private static IEnumerable<int> Squares(int count)
    {
        for (int number = 1; number <= count; number++)
            yield return number * number;
    }
}