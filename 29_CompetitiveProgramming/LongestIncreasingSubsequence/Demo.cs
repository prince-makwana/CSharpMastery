namespace CSharpMastery.LongestIncreasingSubsequence;

public static class Demo
{
    public static void Run() => Console.WriteLine($"LIS length: {Length([3, 1, 5, 2, 6, 4])}");

    public static int Length(int[] values)
    {
        var tails = new List<int>();
        foreach (int value in values)
        {
            int low = 0;
            int high = tails.Count;
            while (low < high)
            {
                int middle = low + (high - low) / 2;
                if (tails[middle] < value) low = middle + 1;
                else high = middle;
            }
            if (low == tails.Count) tails.Add(value);
            else tails[low] = value;
        }
        return tails.Count;
    }
}