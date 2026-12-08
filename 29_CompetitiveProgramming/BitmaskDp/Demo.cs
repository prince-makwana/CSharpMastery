namespace CSharpMastery.BitmaskDp;

public static class Demo
{
    public static void Run() => Console.WriteLine($"Subset sums to 9: {HasSubsetSum([3, 5, 6], 9)}");

    public static bool HasSubsetSum(int[] values, long target)
    {
        if (values.Length > 20) throw new ArgumentOutOfRangeException(nameof(values));
        long[] sums = new long[1 << values.Length];
        if (target == 0) return true;
        for (int mask = 1; mask < sums.Length; mask++)
        {
            int bit = System.Numerics.BitOperations.TrailingZeroCount((uint)mask);
            sums[mask] = sums[mask ^ (1 << bit)] + values[bit];
            if (sums[mask] == target) return true;
        }
        return false;
    }
}