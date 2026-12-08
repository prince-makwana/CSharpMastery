namespace CSharpMastery.Enumerable;

public static class Demo
{
    public static void Run()
    {
        IEnumerable<int> values = new List<int> { 1, 2, 3 };
        foreach (int value in values)
            Console.WriteLine(value);
    }

}