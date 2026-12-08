namespace CSharpMastery.FenwickTree;

public static class Demo
{
    public static void Run()
    {
        var sums = new PrefixSums(4);
        sums.Add(0, 3);
        sums.Add(2, 5);
        Console.WriteLine($"Sum [0, 3) = {sums.Sum(3)}");
    }

    public sealed class PrefixSums
    {
        private readonly long[] tree;

        public PrefixSums(int length) => tree = new long[checked(length + 1)];

        public void Add(int index, int delta)
        {
            if (index < 0 || index >= tree.Length - 1) throw new ArgumentOutOfRangeException(nameof(index));
            for (index++; index < tree.Length; index += index & -index) tree[index] += delta;
        }

        public long Sum(int count)
        {
            if (count < 0 || count >= tree.Length) throw new ArgumentOutOfRangeException(nameof(count));
            long result = 0;
            for (; count > 0; count -= count & -count) result += tree[count];
            return result;
        }
    }
}