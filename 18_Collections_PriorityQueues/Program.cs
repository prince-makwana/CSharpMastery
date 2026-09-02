using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Collections_PriorityQueues
{
    /// <summary>
    /// Project 18: Collections - Priority Queues
    /// 
    /// Demonstrates PriorityQueue<TElement, TPriority> with:
    /// - Min-heap and Max-heap implementations
    /// - Basic operations (Enqueue, Dequeue, Peek)
    /// - Custom priorities and comparers
    /// - Real-world applications (task scheduling, Dijkstra's algorithm)
    /// - Performance comparisons
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 18: Collections - Priority Queues ===\n");

            // Uncomment to run individual demonstrations:
            // RunMinHeapBasicsDemo();
            // RunMaxHeapDemo();
            // RunCustomPriorityDemo();
            // RunTaskSchedulerDemo();
            // RunDijkstraAlgorithmDemo();
            // RunPriorityQueueVsListDemo();
            // RunPeekVsDequeueDemo();
            // RunEmergencyDispatchDemo();
            // RunMedianFinderDemo();
            // RunHuffmanCodingDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates min-heap (default) behavior
        /// </summary>
        static void RunMinHeapBasicsDemo()
        {
            Console.WriteLine("--- Min-Heap (Default) Behavior ---\n");

            var minHeap = new PriorityQueue<string, int>();

            Console.WriteLine("Enqueueing with priorities:");
            minHeap.Enqueue("Task A (Priority 3)", 3);  // O(log n)
            Console.WriteLine("  Added: Task A, Priority 3");

            minHeap.Enqueue("Task B (Priority 1)", 1);  // Highest priority
            Console.WriteLine("  Added: Task B, Priority 1");

            minHeap.Enqueue("Task C (Priority 2)", 2);
            Console.WriteLine("  Added: Task C, Priority 2");

            Console.WriteLine($"\nHeap size: {minHeap.Count}");

            Console.WriteLine("\n--- Dequeuing (min-heap order) ---");
            while (minHeap.Count > 0)
            {
                string task = minHeap.Dequeue();  // O(log n)
                Console.WriteLine($"  ▶ {task}");
            }
        }

        /// <summary>
        /// Demonstrates max-heap using custom comparer
        /// </summary>
        static void RunMaxHeapDemo()
        {
            Console.WriteLine("--- Max-Heap (Custom Comparer) ---\n");

            // Create max-heap by reversing comparison
            var maxHeap = new PriorityQueue<string, int>(
                Comparer<int>.Create((a, b) => b.CompareTo(a))
            );

            Console.WriteLine("Enqueueing with priorities:");
            maxHeap.Enqueue("Low Priority (1)", 1);
            maxHeap.Enqueue("High Priority (5)", 5);
            maxHeap.Enqueue("Medium Priority (3)", 3);

            Console.WriteLine("\n--- Dequeuing (max-heap order, highest first) ---");
            while (maxHeap.Count > 0)
            {
                string task = maxHeap.Dequeue();
                Console.WriteLine($"  ▶ {task}");
            }
        }

        /// <summary>
        /// Demonstrates custom priority types
        /// </summary>
        static void RunCustomPriorityDemo()
        {
            Console.WriteLine("--- Custom Priority Objects ---\n");

            var pq = new PriorityQueue<string, TaskPriority>();

            // Tasks with custom priority (level + sequence)
            pq.Enqueue("Task A", new TaskPriority { Level = 2, Sequence = 1 });
            pq.Enqueue("Task B", new TaskPriority { Level = 1, Sequence = 1 });  // Most urgent
            pq.Enqueue("Task C", new TaskPriority { Level = 1, Sequence = 2 });
            pq.Enqueue("Task D", new TaskPriority { Level = 3, Sequence = 1 });

            Console.WriteLine("Tasks with Level.Sequence priority (1.1 most urgent):\n");
            while (pq.Count > 0)
            {
                string task = pq.Dequeue();
                Console.WriteLine($"  ▶ {task}");
            }
        }

        /// <summary>
        /// Demonstrates task scheduling with PriorityQueue
        /// </summary>
        static void RunTaskSchedulerDemo()
        {
            Console.WriteLine("--- Task Scheduler (Priority Queue) ---\n");

            var scheduler = new TaskScheduler();

            Console.WriteLine("Submitting tasks:");
            scheduler.ScheduleTask(1, "Email Notification", 4);
            scheduler.ScheduleTask(2, "Database Backup", 1);
            scheduler.ScheduleTask(3, "User Login", 2);
            scheduler.ScheduleTask(4, "Report Generation", 5);
            scheduler.ScheduleTask(5, "Security Scan", 1);

            Console.WriteLine($"\nPending tasks: {scheduler.PendingCount}");
            Console.WriteLine("\n--- Processing in priority order ---");
            while (scheduler.PendingCount > 0)
            {
                var task = scheduler.GetNextTask();
                Console.WriteLine($"  ▶ [{task.Priority}] {task.Name}");
            }
        }

        /// <summary>
        /// Demonstrates Dijkstra's algorithm using PriorityQueue
        /// </summary>
        static void RunDijkstraAlgorithmDemo()
        {
            Console.WriteLine("--- Dijkstra's Shortest Path Algorithm ---\n");

            var graph = new Graph();

            // Add edges: (from, to, weight)
            graph.AddEdge(0, 1, 4);
            graph.AddEdge(0, 2, 1);
            graph.AddEdge(2, 1, 2);
            graph.AddEdge(1, 3, 1);
            graph.AddEdge(2, 3, 5);

            Console.WriteLine("Graph edges:");
            Console.WriteLine("  0 → 1 (weight 4)");
            Console.WriteLine("  0 → 2 (weight 1)");
            Console.WriteLine("  2 → 1 (weight 2)");
            Console.WriteLine("  1 → 3 (weight 1)");
            Console.WriteLine("  2 → 3 (weight 5)");

            var distances = graph.Dijkstra(0);

            Console.WriteLine("\nShortest distances from node 0:");
            for (int i = 0; i < distances.Count; i++)
            {
                Console.WriteLine($"  To node {i}: {distances[i]}");
            }
        }

        /// <summary>
        /// Compares PriorityQueue vs sorted List performance
        /// </summary>
        static void RunPriorityQueueVsListDemo()
        {
            Console.WriteLine("--- PriorityQueue vs Sorted List Performance ---\n");

            const int itemCount = 10000;
            var stopwatch = new Stopwatch();

            // PriorityQueue: Enqueue
            stopwatch.Start();
            var pq = new PriorityQueue<int, int>();
            for (int i = itemCount; i > 0; i--)
                pq.Enqueue(i, i);  // O(log n) each
            stopwatch.Stop();
            Console.WriteLine($"PriorityQueue.Enqueue({itemCount} items): {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"  Complexity: O(n log n)");

            // Sorted List: Add + Sort
            stopwatch.Restart();
            var list = new List<int>();
            for (int i = itemCount; i > 0; i--)
                list.Add(i);  // O(1) each
            list.Sort();  // O(n log n) once
            stopwatch.Stop();
            Console.WriteLine($"List.Add + Sort({itemCount} items): {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"  Complexity: O(n log n) after sort");

            // PriorityQueue: Dequeue all
            stopwatch.Restart();
            while (pq.Count > 0)
                pq.Dequeue();  // O(log n) each
            stopwatch.Stop();
            Console.WriteLine($"\nPriorityQueue.Dequeue({itemCount} items): {stopwatch.ElapsedMilliseconds}ms");

            // Sorted List: Access in order
            stopwatch.Restart();
            for (int i = 0; i < list.Count; i++)
            {
                int _ = list[i];  // O(1) each
            }
            stopwatch.Stop();
            Console.WriteLine($"List iteration (already sorted): {stopwatch.ElapsedMilliseconds}ms");

            Console.WriteLine("\n✓ PriorityQueue better for dynamic priorities");
            Console.WriteLine("  List better if you sort once and access many times");
        }

        /// <summary>
        /// Demonstrates Peek vs Dequeue behavior
        /// </summary>
        static void RunPeekVsDequeueDemo()
        {
            Console.WriteLine("--- Peek vs Dequeue Behavior ---\n");

            var pq = new PriorityQueue<string, int>();
            pq.Enqueue("Task A", 1);
            pq.Enqueue("Task B", 2);
            pq.Enqueue("Task C", 3);

            Console.WriteLine("Original queue size: 3");

            // Peek (doesn't remove)
            Console.WriteLine("\n--- Peek (O(1), no removal) ---");
            string top1 = pq.Peek();
            Console.WriteLine($"Peek(): {top1}");
            Console.WriteLine($"Queue size after Peek: {pq.Count}  (unchanged)");

            // Multiple peeks
            Console.WriteLine("\n--- Multiple Peeks ---");
            for (int i = 0; i < 3; i++)
            {
                var result = pq.Peek();
                Console.WriteLine($"  Peek #{i + 1}: {result}");
            }

            // Dequeue (removes)
            Console.WriteLine("\n--- Dequeue (O(log n), removes element) ---");
            string removed = pq.Dequeue();
            Console.WriteLine($"Dequeue(): {removed}");
            Console.WriteLine($"Queue size after Dequeue: {pq.Count}  (decreased)");
        }

        /// <summary>
        /// Demonstrates emergency dispatch system
        /// </summary>
        static void RunEmergencyDispatchDemo()
        {
            Console.WriteLine("--- Emergency Dispatch System ---\n");

            var dispatcher = new EmergencyDispatcher();

            Console.WriteLine("Receiving emergency calls:");
            dispatcher.ReportIncident(1, "Minor Traffic", Severity.Low);
            dispatcher.ReportIncident(2, "Car Accident", Severity.Critical);
            dispatcher.ReportIncident(3, "Building Fire", Severity.Critical);
            dispatcher.ReportIncident(4, "Flat Tire", Severity.Low);
            dispatcher.ReportIncident(5, "Medical Emergency", Severity.High);

            Console.WriteLine($"\nPending incidents: {dispatcher.PendingCount}");
            Console.WriteLine("\n--- Dispatch Order (by severity) ---");
            while (dispatcher.PendingCount > 0)
            {
                var incident = dispatcher.GetNextIncident();
                Console.WriteLine($"  ▶ [{incident.Severity}] Incident {incident.Id}: {incident.Description}");
            }
        }

        /// <summary>
        /// Demonstrates finding median using two heaps
        /// </summary>
        static void RunMedianFinderDemo()
        {
            Console.WriteLine("--- Median Finder (Two Heaps) ---\n");

            var finder = new MedianFinder();
            int[] numbers = { 5, 15, 1, 3, 8, 7, 9, 10, 20, 12 };

            Console.WriteLine($"Processing numbers: [{string.Join(", ", numbers)}]\n");

            foreach (int num in numbers)
            {
                finder.AddNumber(num);
                double median = finder.GetMedian();
                Console.WriteLine($"  Added {num,2} → Median: {median:F1}");
            }
        }

        /// <summary>
        /// Demonstrates Huffman coding concept with PriorityQueue
        /// </summary>
        static void RunHuffmanCodingDemo()
        {
            Console.WriteLine("--- Huffman Coding Setup (Priority Queue) ---\n");

            string text = "hello world";
            Console.WriteLine($"Text: \"{text}\"");

            // Count character frequencies
            var freq = new Dictionary<char, int>();
            foreach (char c in text)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            // Build priority queue (min-heap by frequency)
            var pq = new PriorityQueue<char, int>();
            foreach (var kvp in freq)
            {
                pq.Enqueue(kvp.Key, kvp.Value);
                Console.WriteLine($"  '{kvp.Key}': frequency {kvp.Value}");
            }

            Console.WriteLine("\nBuilding Huffman tree (dequeue in frequency order):");
            while (pq.Count > 0)
            {
                char c = pq.Dequeue();
                Console.WriteLine($"  ▶ Process '{c}'");
            }

            Console.WriteLine("\n(In practice, combine nodes to build tree for compression)");
        }
    }

    /// <summary>
    /// Custom task priority with level and sequence
    /// </summary>
    public class TaskPriority : IComparable<TaskPriority>
    {
        public int Level { get; set; }      // 1 = Critical, 2 = High, 3 = Normal
        public int Sequence { get; set; }   // Tie-breaker for same level

        public int CompareTo(TaskPriority other)
        {
            int levelCmp = this.Level.CompareTo(other.Level);
            if (levelCmp != 0) return levelCmp;
            return this.Sequence.CompareTo(other.Sequence);
        }

        public override string ToString() => $"{Level}.{Sequence}";
    }

    /// <summary>
    /// Task with ID, name, and priority
    /// </summary>
    public class Task
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
    }

    /// <summary>
    /// Task scheduler using PriorityQueue
    /// </summary>
    public class TaskScheduler
    {
        private PriorityQueue<Task, int> queue = new();

        public void ScheduleTask(int id, string name, int priority)
        {
            var task = new Task { Id = id, Name = name, Priority = priority };
            queue.Enqueue(task, priority);  // Lower value = higher priority
        }

        public Task GetNextTask()
        {
            return queue.TryDequeue(out var task, out _) ? task : null;
        }

        public int PendingCount => queue.Count;
    }

    /// <summary>
    /// Graph for Dijkstra's algorithm demonstration
    /// </summary>
    public class Graph
    {
        private Dictionary<int, List<(int neighbor, int weight)>> adj = new();

        public void AddEdge(int u, int v, int weight)
        {
            if (!adj.ContainsKey(u)) adj[u] = new();
            adj[u].Add((v, weight));
        }

        public Dictionary<int, int> Dijkstra(int start)
        {
            var distances = new Dictionary<int, int>();
            var visited = new HashSet<int>();
            var pq = new PriorityQueue<int, int>();

            // Initialize
            foreach (var u in adj.Keys)
                distances[u] = int.MaxValue;
            if (adj.ContainsKey(start))
                distances[start] = 0;

            pq.Enqueue(start, 0);

            while (pq.Count > 0)
            {
                int u = pq.Dequeue();

                if (visited.Contains(u)) continue;
                visited.Add(u);

                if (adj.ContainsKey(u))
                {
                    foreach (var (v, weight) in adj[u])
                    {
                        int newDist = distances[u] + weight;
                        if (newDist < distances[v])
                        {
                            distances[v] = newDist;
                            pq.Enqueue(v, newDist);
                        }
                    }
                }
            }

            return distances;
        }
    }

    /// <summary>
    /// Severity level for emergency incidents
    /// </summary>
    public enum Severity
    {
        Low = 3,
        High = 2,
        Critical = 1  // Lowest value = highest priority
    }

    /// <summary>
    /// Emergency incident
    /// </summary>
    public class Incident
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public Severity Severity { get; set; }
    }

    /// <summary>
    /// Emergency dispatch system
    /// </summary>
    public class EmergencyDispatcher
    {
        private PriorityQueue<Incident, int> incidents = new();

        public void ReportIncident(int id, string description, Severity severity)
        {
            var incident = new Incident { Id = id, Description = description, Severity = severity };
            incidents.Enqueue(incident, (int)severity);
        }

        public Incident GetNextIncident()
        {
            return incidents.TryDequeue(out var incident, out _) ? incident : null;
        }

        public int PendingCount => incidents.Count;
    }

    /// <summary>
    /// Median finder using two heaps (min-heap and max-heap)
    /// </summary>
    public class MedianFinder
    {
        // Max-heap for smaller half (using negation)
        private PriorityQueue<int, int> smallerHalf = new(
            Comparer<int>.Create((a, b) => b.CompareTo(a))
        );

        // Min-heap for larger half
        private PriorityQueue<int, int> largerHalf = new();

        public void AddNumber(int num)
        {
            // Add to smaller half
            if (smallerHalf.Count == 0 || num < smallerHalf.Peek())
                smallerHalf.Enqueue(num, num);
            else
                largerHalf.Enqueue(num, num);

            // Balance heaps
            if (smallerHalf.Count > largerHalf.Count + 1)
            {
                int val = smallerHalf.Dequeue();
                largerHalf.Enqueue(val, val);
            }
            else if (largerHalf.Count > smallerHalf.Count)
            {
                int val = largerHalf.Dequeue();
                smallerHalf.Enqueue(val, val);
            }
        }

        public double GetMedian()
        {
            if (smallerHalf.Count > largerHalf.Count)
                return smallerHalf.Peek();
            return (smallerHalf.Peek() + largerHalf.Peek()) / 2.0;
        }
    }
}
