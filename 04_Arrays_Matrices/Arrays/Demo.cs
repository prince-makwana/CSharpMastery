namespace CSharpMastery.Arrays;

public static class Demo
{
    public static void Run()
    {
        int[] scores = [8, 3, 5];
        Array.Sort(scores);
        Console.WriteLine($"Min: {scores[0]}, count: {scores.Length}");
    }

}