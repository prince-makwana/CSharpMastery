namespace CSharpMastery.SegmentTree;

public static class Demo
{
    public static void Run()
    {
        var sums = new RangeSums([2, 4, 6, 8]);
        sums.Set(1, 5);
        Console.WriteLine($"Sum [1, 3) = {sums.Sum(1, 3)}");
    }

    public sealed class RangeSums
    {
        private readonly long[] tree;
        private readonly int length;

        public RangeSums(int[] values)
        {
            length = values.Length;
            tree = new long[2 * length];
            for (int index = 0; index < length; index++) tree[length + index] = values[index];
            for (int index = length - 1; index > 0; index--) tree[index] = tree[2 * index] + tree[2 * index + 1];
        }

        public void Set(int index, int value)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            if (index >= length) throw new ArgumentOutOfRangeException(nameof(index));
            index += length;
            tree[index] = value;
            while (index > 1)
            {
                index /= 2;
                tree[index] = tree[2 * index] + tree[2 * index + 1];
            }
        }

        public long Sum(int start, int end)
        {
            if (start < 0 || end < start || end > length) throw new ArgumentOutOfRangeException(nameof(end));
            long result = 0;
            for (start += length, end += length; start < end; start /= 2, end /= 2)
            {
                if ((start & 1) != 0) result += tree[start++];
                if ((end & 1) != 0) result += tree[--end];
            }
            return result;
        }
    }
}