namespace CSharpMastery.FlowAlgorithms;

public static class Demo
{
    public static void Run()
    {
        int[,] capacity =
        {
            { 0, 3, 2, 0 },
            { 0, 0, 1, 2 },
            { 0, 0, 0, 3 },
            { 0, 0, 0, 0 }
        };
        Console.WriteLine($"Max flow: {MaxFlow(capacity, 0, 3)}");
    }

    public static long MaxFlow(int[,] capacity, int source, int sink)
    {
        int count = capacity.GetLength(0);
        if (count != capacity.GetLength(1) || source < 0 || sink < 0 || source >= count || sink >= count || source == sink)
            throw new ArgumentException("Provide a square capacity matrix and distinct valid endpoints.");

        long[,] residual = new long[count, count];
        for (int from = 0; from < count; from++)
            for (int to = 0; to < count; to++)
            {
                if (capacity[from, to] < 0) throw new ArgumentOutOfRangeException(nameof(capacity));
                residual[from, to] = capacity[from, to];
            }

        long total = 0;
        int[] parent = new int[count];
        while (true)
        {
            Array.Fill(parent, -1);
            var queue = new Queue<int>();
            parent[source] = source;
            queue.Enqueue(source);
            while (queue.Count > 0 && parent[sink] == -1)
            {
                int from = queue.Dequeue();
                for (int to = 0; to < count; to++)
                    if (parent[to] == -1 && residual[from, to] > 0)
                    {
                        parent[to] = from;
                        queue.Enqueue(to);
                    }
            }
            if (parent[sink] == -1) return total;

            long pushed = long.MaxValue;
            for (int node = sink; node != source; node = parent[node])
                pushed = Math.Min(pushed, residual[parent[node], node]);
            for (int node = sink; node != source; node = parent[node])
            {
                residual[parent[node], node] -= pushed;
                residual[node, parent[node]] += pushed;
            }
            total += pushed;
        }
    }
}