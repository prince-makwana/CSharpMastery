namespace CSharpMastery.CPTricks;

public static class Demo
{
    public static void Run()
    {
        int[] values = [1, 2, 3];
        long total = 0;
        Parallel.ForEach(values, value => Interlocked.Add(ref total, value * value));
        Console.WriteLine(total);
    }

}