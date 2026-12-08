namespace CSharpMastery.ListAlgorithms;

public static class Demo
{
    public static void Run()
    {
        var values = new List<int> { 5, 1, 3 };
        values.Sort();
        Console.WriteLine(
            $"Index: {values.BinarySearch(3)}, matches: {string.Join(",", values.FindAll(number => number > 2))}");
    }

}