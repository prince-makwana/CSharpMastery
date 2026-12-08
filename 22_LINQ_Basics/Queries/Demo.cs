namespace CSharpMastery.Queries;

public static class Demo
{
    public static void Run()
    {
        int[] values = [3, 1, 4, 2];
        var query = values
            .Where(number => number % 2 == 0)
            .OrderBy(number => number)
            .Select(number => number * 10);
        Console.WriteLine(string.Join(", ", query));
    }

}