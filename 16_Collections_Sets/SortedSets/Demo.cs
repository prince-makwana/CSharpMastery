namespace CSharpMastery.SortedSets;

public static class Demo
{
    public static void Run()
    {
        var numbers = new SortedSet<int> { 8, 2, 5, 2 };
        Console.WriteLine(string.Join(", ", numbers.GetViewBetween(2, 5)));
    }

}