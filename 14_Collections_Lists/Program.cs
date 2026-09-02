using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Collections_Lists
{
    /// <summary>
    /// Project 14: Collections - Lists
    /// 
    /// Demonstrates:
    /// - List<T> dynamic array (like C++ std::vector)
    /// - LinkedList<T> doubly-linked list (like C++ std::list)
    /// - Big-O complexity: Add O(1) amortized, Insert O(n), Remove O(n)
    /// - Real-world scenarios: leaderboards, undo/redo, queuing
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 14: Collections - Lists ===\n");

            // Uncomment to run individual demonstrations:
            // RunListBasicsDemo();
            // RunListAddAndInsertDemo();
            // RunListRemoveDemo();
            // RunListBinarySearchDemo();
            // RunLinkedListBasicsDemo();
            // RunLinkedListIterationDemo();
            // RunListVsLinkedListPerformanceDemo();
            // RunLeaderboardDemo();
            // RunQueueUsingLinkedListDemo();
            // RunListVsArrayDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates List<T> basic operations
        /// Time Complexity: Add O(1) amortized, Remove O(n), Contains O(n)
        /// </summary>
        static void RunListBasicsDemo()
        {
            Console.WriteLine("--- List<T> Basics ---\n");

            var numbers = new List<int>();

            Console.WriteLine("Adding items (O(1) amortized):");
            for (int i = 1; i <= 5; i++)
            {
                numbers.Add(i);
                Console.WriteLine($"  Add({i}) -> Count: {numbers.Count}, Capacity: {numbers.Capacity}");
            }

            Console.WriteLine($"\nList contents: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Count: {numbers.Count}");
            Console.WriteLine($"Capacity: {numbers.Capacity}");

            Console.WriteLine($"\nContains(3): {numbers.Contains(3)} (O(n) search)");
            Console.WriteLine($"IndexOf(3): {numbers.IndexOf(3)} (O(n) search)");

            numbers.Clear();
            Console.WriteLine($"\nAfter Clear(): Count: {numbers.Count}");
        }

        /// <summary>
        /// Demonstrates List<T> Insert and Add
        /// Time Complexity: Add O(1) amortized, Insert O(n) (requires shifting)
        /// </summary>
        static void RunListAddAndInsertDemo()
        {
            Console.WriteLine("--- List Add vs Insert ---\n");

            var list = new List<string> { "A", "B", "D" };
            Console.WriteLine($"Original: [{string.Join(", ", list)}]");

            Console.WriteLine("\nAdd (O(1) amortized - append to end):");
            list.Add("E");
            Console.WriteLine($"  After Add('E'): [{string.Join(", ", list)}]");

            Console.WriteLine("\nInsert (O(n) - shifts elements):");
            list.Insert(2, "C");  // Insert "C" at index 2
            Console.WriteLine($"  After Insert(2, 'C'): [{string.Join(", ", list)}]");

            Console.WriteLine("\nRange operations:");
            var range = new List<string> { "X", "Y", "Z" };
            list.AddRange(range);
            Console.WriteLine($"  After AddRange: [{string.Join(", ", list)}]");
        }

        /// <summary>
        /// Demonstrates List<T> removal operations
        /// Time Complexity: RemoveAt O(n), Remove O(n), RemoveAll O(n)
        /// </summary>
        static void RunListRemoveDemo()
        {
            Console.WriteLine("--- List Remove Operations ---\n");

            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            Console.WriteLine($"Original: [{string.Join(", ", numbers)}]");

            Console.WriteLine("\nRemoveAt(2) - remove at index 2 (O(n)):");
            numbers.RemoveAt(2);
            Console.WriteLine($"  After RemoveAt(2): [{string.Join(", ", numbers)}]");

            Console.WriteLine("\nRemove(5) - remove first occurrence (O(n)):");
            bool found = numbers.Remove(5);
            Console.WriteLine($"  Found: {found}, List: [{string.Join(", ", numbers)}]");

            Console.WriteLine("\nRemoveAll(x => x > 6) - remove all matching (O(n)):");
            int removed = numbers.RemoveAll(x => x > 6);
            Console.WriteLine($"  Removed {removed} items: [{string.Join(", ", numbers)}]");
        }

        /// <summary>
        /// Demonstrates List<T> BinarySearch
        /// Time Complexity: O(log n) but requires sorted list
        /// </summary>
        static void RunListBinarySearchDemo()
        {
            Console.WriteLine("--- List BinarySearch (O(log n)) ---\n");

            var numbers = new List<int> { 10, 20, 30, 40, 50, 60, 70, 80, 90 };
            Console.WriteLine($"Sorted list: [{string.Join(", ", numbers)}]");

            Console.WriteLine("\nBinarySearch results:");
            Console.WriteLine($"  BinarySearch(50): {numbers.BinarySearch(50)} (found at index 4)");
            Console.WriteLine($"  BinarySearch(25): {numbers.BinarySearch(25)} (not found, ~insertion point: {~numbers.BinarySearch(25)})");
            Console.WriteLine($"  BinarySearch(100): {numbers.BinarySearch(100)} (not found, ~insertion point: {~numbers.BinarySearch(100)})");

            Console.WriteLine("\n✓ Negative result means: ~result = insertion index");
        }

        /// <summary>
        /// Demonstrates LinkedList<T> operations
        /// Time Complexity: AddFirst/AddLast O(1), Add at position O(n), Remove O(1)
        /// </summary>
        static void RunLinkedListBasicsDemo()
        {
            Console.WriteLine("--- LinkedList<T> Basics ---\n");

            var list = new LinkedList<int>();

            Console.WriteLine("Adding items:");
            list.AddLast(2);
            list.AddFirst(1);
            list.AddLast(3);
            Console.WriteLine($"  AddLast(2), AddFirst(1), AddLast(3)");
            Console.WriteLine($"  List: [{string.Join(", ", list)}]");

            Console.WriteLine("\nNode operations:");
            var node2 = list.Find(2);
            Console.WriteLine($"  Found node with value 2: {node2.Value}");

            var newNode = list.AddAfter(node2, 2);
            Console.WriteLine($"  AddAfter(node2, 2)");
            Console.WriteLine($"  List structure: 1 -> 2 -> 2 -> 3");

            Console.WriteLine("\nRemoving node:");
            list.Remove(node2);
            Console.WriteLine($"  Removed node 2: [{string.Join(", ", list)}]");
        }

        /// <summary>
        /// Demonstrates LinkedList<T> forward and backward traversal
        /// </summary>
        static void RunLinkedListIterationDemo()
        {
            Console.WriteLine("--- LinkedList<T> Traversal ---\n");

            var list = new LinkedList<string>();
            list.AddLast("A");
            list.AddLast("B");
            list.AddLast("C");
            list.AddLast("D");
            list.AddLast("E");

            Console.WriteLine("Forward traversal (First to Last):");
            var node = list.First;
            while (node != null)
            {
                Console.WriteLine($"  {node.Value}");
                node = node.Next;
            }

            Console.WriteLine("\nBackward traversal (Last to First):");
            node = list.Last;
            while (node != null)
            {
                Console.WriteLine($"  {node.Value}");
                node = node.Previous;
            }

            Console.WriteLine("\nUsing foreach (requires enumeration):");
            foreach (var item in list)
                Console.WriteLine($"  {item}");
        }

        /// <summary>
        /// Performance comparison: List<T> vs LinkedList<T>
        /// List<T>: Fast random access, slow insertion/removal in middle
        /// LinkedList<T>: Slow random access, fast insertion/removal at ends
        /// </summary>
        static void RunListVsLinkedListPerformanceDemo()
        {
            Console.WriteLine("--- List<T> vs LinkedList<T> Performance ---\n");

            int n = 10000;
            var sw = Stopwatch.StartNew();

            // List Add (O(1) amortized)
            var list = new List<int>();
            sw.Restart();
            for (int i = 0; i < n; i++)
                list.Add(i);
            sw.Stop();
            Console.WriteLine($"List<T>.Add() {n} items: {sw.ElapsedMilliseconds}ms (O(1) amortized)");

            // LinkedList Add (O(1))
            var linkedList = new LinkedList<int>();
            sw.Restart();
            for (int i = 0; i < n; i++)
                linkedList.AddLast(i);
            sw.Stop();
            Console.WriteLine($"LinkedList<T>.AddLast() {n} items: {sw.ElapsedMilliseconds}ms (O(1) per op)");

            // List Insert at beginning (O(n))
            sw.Restart();
            for (int i = 0; i < 1000; i++)
                list.Insert(0, i);
            sw.Stop();
            Console.WriteLine($"\nList<T>.Insert(0) 1000 times: {sw.ElapsedMilliseconds}ms (O(n) each)");

            // LinkedList AddFirst (O(1))
            sw.Restart();
            for (int i = 0; i < 1000; i++)
                linkedList.AddFirst(i);
            sw.Stop();
            Console.WriteLine($"LinkedList<T>.AddFirst() 1000 times: {sw.ElapsedMilliseconds}ms (O(1) each)");

            // List Random Access (O(1))
            sw.Restart();
            int sum = 0;
            for (int i = 0; i < n; i++)
                sum += list[i];
            sw.Stop();
            Console.WriteLine($"\nList<T>[i] access {n} times: {sw.ElapsedMilliseconds}ms (O(1) per access)");

            // LinkedList Random Access (O(n))
            sw.Restart();
            sum = 0;
            for (int i = 0; i < Math.Min(1000, n); i++)
            {
                var node = linkedList.First;
                for (int j = 0; j < i; j++)
                    node = node.Next;
                sum += node.Value;
            }
            sw.Stop();
            Console.WriteLine($"LinkedList<T> traverse for access ~1000 times: {sw.ElapsedMilliseconds}ms (O(n) per access)");
        }

        /// <summary>
        /// Real-world example: Leaderboard using List<T>
        /// </summary>
        static void RunLeaderboardDemo()
        {
            Console.WriteLine("--- Leaderboard (List<T>) ---\n");

            var leaderboard = new List<Player>();

            Console.WriteLine("Adding players:");
            leaderboard.Add(new Player { Name = "Alice", Score = 1500 });
            leaderboard.Add(new Player { Name = "Bob", Score = 2000 });
            leaderboard.Add(new Player { Name = "Charlie", Score = 1200 });

            leaderboard.Sort((a, b) => b.Score.CompareTo(a.Score));  // Sort descending
            Console.WriteLine("Sorted leaderboard:");
            for (int i = 0; i < leaderboard.Count; i++)
                Console.WriteLine($"  {i + 1}. {leaderboard[i].Name}: {leaderboard[i].Score}");

            Console.WriteLine("\nInserting new player in order:");
            var newPlayer = new Player { Name = "Diana", Score = 1800 };
            int insertIndex = leaderboard.FindIndex(p => p.Score < newPlayer.Score);
            leaderboard.Insert(insertIndex == -1 ? leaderboard.Count : insertIndex, newPlayer);

            Console.WriteLine("Updated leaderboard:");
            for (int i = 0; i < leaderboard.Count; i++)
                Console.WriteLine($"  {i + 1}. {leaderboard[i].Name}: {leaderboard[i].Score}");
        }

        /// <summary>
        /// Real-world example: Queue using LinkedList<T>
        /// Time Complexity: Enqueue O(1), Dequeue O(1)
        /// </summary>
        static void RunQueueUsingLinkedListDemo()
        {
            Console.WriteLine("--- Print Queue (LinkedList<T>) ---\n");

            var printQueue = new LinkedList<PrintJob>();

            Console.WriteLine("Adding print jobs:");
            printQueue.AddLast(new PrintJob { Document = "Report.pdf", Pages = 10, Priority = 1 });
            printQueue.AddLast(new PrintJob { Document = "Invoice.xlsx", Pages = 3, Priority = 2 });
            printQueue.AddLast(new PrintJob { Document = "Letter.docx", Pages = 1, Priority = 0 });

            Console.WriteLine($"Queue size: {printQueue.Count}");

            Console.WriteLine("\nProcessing queue:");
            while (printQueue.Count > 0)
            {
                var job = printQueue.First.Value;
                printQueue.RemoveFirst();
                Console.WriteLine($"  Printing: {job.Document} ({job.Pages} pages, Priority: {job.Priority})");
            }

            Console.WriteLine($"\nQueue empty: {printQueue.Count == 0}");
        }

        /// <summary>
        /// Comparison: List<T> vs simple array
        /// </summary>
        static void RunListVsArrayDemo()
        {
            Console.WriteLine("--- List<T> vs Array ---\n");

            Console.WriteLine("Array advantages:");
            Console.WriteLine("  - Fixed size, cannot grow");
            Console.WriteLine("  - Slightly better memory efficiency (no capacity overhead)");
            Console.WriteLine("  - Used for large immutable collections");

            Console.WriteLine("\nList<T> advantages:");
            Console.WriteLine("  - Grows dynamically (capacity doubles on resize)");
            Console.WriteLine("  - Built-in methods: Add, Remove, Sort, BinarySearch");
            Console.WriteLine("  - Same O(1) random access as arrays");
            Console.WriteLine("  - Better for variable-size collections");

            var array = new int[3] { 1, 2, 3 };
            var list = new List<int> { 1, 2, 3 };

            Console.WriteLine($"\nBoth have O(1) indexing:");
            Console.WriteLine($"  array[1] = {array[1]}");
            Console.WriteLine($"  list[1] = {list[1]}");
        }
    }

    // ============ Helper Types ============

    public class Player
    {
        public string Name { get; set; }
        public int Score { get; set; }
    }

    public class PrintJob
    {
        public string Document { get; set; }
        public int Pages { get; set; }
        public int Priority { get; set; }
    }
}
