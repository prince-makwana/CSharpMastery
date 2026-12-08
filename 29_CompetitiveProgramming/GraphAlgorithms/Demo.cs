namespace CSharpMastery.GraphAlgorithms;

public static class Demo
{
    public static void Run()
    {
        List<(int To, int Weight)>[] graph =
        [
            [(1, 2), (2, 5)],
            [(2, 1)],
            []
        ];
        Console.WriteLine($"BFS: {string.Join(", ", BreadthFirst(graph, 0))}");
        Console.WriteLine($"DFS: {string.Join(", ", DepthFirst(graph, 0))}");
        Console.WriteLine($"Shortest path to 2: {Dijkstra(graph, 0)[2]}");
        Console.WriteLine($"Topological order: {string.Join(", ", TopologicalOrder(graph))}");
    }

    public static List<int> BreadthFirst(List<(int To, int Weight)>[] graph, int start)
    {
        var order = new List<int>();
        var queue = new Queue<int>();
        var seen = new bool[graph.Length];
        seen[start] = true;
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            order.Add(node);
            foreach (var edge in graph[node])
                if (!seen[edge.To]) { seen[edge.To] = true; queue.Enqueue(edge.To); }
        }
        return order;
    }

    public static List<int> DepthFirst(List<(int To, int Weight)>[] graph, int start)
    {
        var order = new List<int>();
        var seen = new bool[graph.Length];
        void Visit(int node)
        {
            seen[node] = true;
            order.Add(node);
            foreach (var edge in graph[node])
                if (!seen[edge.To]) Visit(edge.To);
        }
        Visit(start);
        return order;
    }

    public static long[] Dijkstra(List<(int To, int Weight)>[] graph, int start)
    {
        long[] distances = Enumerable.Repeat(long.MaxValue, graph.Length).ToArray();
        var queue = new PriorityQueue<int, long>();
        distances[start] = 0;
        queue.Enqueue(start, 0);
        while (queue.TryDequeue(out int node, out long cost))
        {
            if (cost != distances[node]) continue;
            foreach (var edge in graph[node])
            {
                if (edge.Weight < 0) throw new ArgumentOutOfRangeException(nameof(graph));
                long candidate = checked(cost + edge.Weight);
                if (candidate >= distances[edge.To]) continue;
                distances[edge.To] = candidate;
                queue.Enqueue(edge.To, candidate);
            }
        }
        return distances;
    }

    public static List<int> TopologicalOrder(List<(int To, int Weight)>[] graph)
    {
        int[] indegree = new int[graph.Length];
        foreach (var edges in graph)
            foreach (var edge in edges) indegree[edge.To]++;
        var queue = new Queue<int>(Enumerable.Range(0, graph.Length).Where(node => indegree[node] == 0));
        var order = new List<int>();
        while (queue.Count > 0)
        {
            int node = queue.Dequeue();
            order.Add(node);
            foreach (var edge in graph[node])
                if (--indegree[edge.To] == 0) queue.Enqueue(edge.To);
        }
        if (order.Count != graph.Length) throw new InvalidOperationException("Graph contains a cycle.");
        return order;
    }
}