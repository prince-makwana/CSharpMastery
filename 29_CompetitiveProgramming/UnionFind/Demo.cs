namespace CSharpMastery.UnionFind;

public static class Demo
{
    public static void Run()
    {
        var sets = new DisjointSet(4);
        sets.Union(0, 1);
        sets.Union(1, 2);
        Console.WriteLine($"0 and 2 connected: {sets.Find(0) == sets.Find(2)}");
    }

    public sealed class DisjointSet
    {
        private readonly int[] parent;
        private readonly int[] size;

        public DisjointSet(int count)
        {
            parent = Enumerable.Range(0, count).ToArray();
            size = Enumerable.Repeat(1, count).ToArray();
        }

        public int Find(int item)
        {
            if (parent[item] != item)
                parent[item] = Find(parent[item]);
            return parent[item];
        }

        public bool Union(int left, int right)
        {
            int first = Find(left);
            int second = Find(right);
            if (first == second) return false;
            if (size[first] < size[second]) (first, second) = (second, first);
            parent[second] = first;
            size[first] += size[second];
            return true;
        }
    }
}