namespace CSharpMastery.SlidingWindow;

public static class Demo
{
    public static void Run() => Console.WriteLine($"Minimum length: {MinimumLength(7, [2, 3, 1, 2, 4, 3])}");

    public static int MinimumLength(int target, int[] values)
    {
        if (target <= 0 || values.Any(value => value <= 0)) throw new ArgumentOutOfRangeException(nameof(target));
        int start = 0;
        int best = int.MaxValue;
        long sum = 0;
        for (int end = 0; end < values.Length; end++)
        {
            sum += values[end];
            while (sum >= target)
            {
                best = Math.Min(best, end - start + 1);
                sum -= values[start++];
            }
        }
        return best == int.MaxValue ? 0 : best;
    }
}