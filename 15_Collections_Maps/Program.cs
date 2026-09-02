using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Collections_Maps
{
    /// <summary>
    /// Project 15: Collections - Maps (Dictionaries)
    /// 
    /// Demonstrates:
    /// - Dictionary<K, V> hash-based (like C++ std::unordered_map)
    /// - SortedDictionary<K, V> tree-based (like C++ std::map)
    /// - Big-O: Dictionary O(1) avg get/set, SortedDictionary O(log n)
    /// - Real-world: caching, grouping, counting, LRU cache
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 15: Collections - Maps (Dictionaries) ===\n");

            // Uncomment to run individual demonstrations:
            // RunDictionaryBasicsDemo();
            // RunDictionaryAddAndRetrieveDemo();
            // RunDictionaryContainsAndRemoveDemo();
            // RunSortedDictionaryDemo();
            // RunCaseSensitivityDemo();
            // RunCustomKeyDemo();
            // RunWordCountDemo();
            // RunLRUCacheDemo();
            // RunDictionaryVsSortedPerformanceDemo();
            // RunDictionaryVsListDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates Dictionary<K, V> basic operations
        /// Time Complexity: Add O(1) avg, Remove O(1) avg, ContainsKey O(1) avg
        /// </summary>
        static void RunDictionaryBasicsDemo()
        {
            Console.WriteLine("--- Dictionary<K, V> Basics ---\n");

            var dict = new Dictionary<string, int>();

            Console.WriteLine("Adding key-value pairs (O(1) average):");
            dict["apple"] = 5;
            dict["banana"] = 3;
            dict["orange"] = 7;
            Console.WriteLine($"  Added 3 items");
            Console.WriteLine($"  Dictionary keys: [{string.Join(", ", dict.Keys)}]");
            Console.WriteLine($"  Dictionary values: [{string.Join(", ", dict.Values)}]");

            Console.WriteLine($"\nCount: {dict.Count}");

            Console.WriteLine("\nAccessing by key:");
            Console.WriteLine($"  dict[\"apple\"] = {dict["apple"]} (O(1) average)");

            Console.WriteLine("\nClearing:");
            dict.Clear();
            Console.WriteLine($"  After Clear(): Count = {dict.Count}");
        }

        /// <summary>
        /// Demonstrates adding and retrieving from Dictionary
        /// </summary>
        static void RunDictionaryAddAndRetrieveDemo()
        {
            Console.WriteLine("--- Add and Retrieve ---\n");

            var scores = new Dictionary<string, int>
            {
                { "Alice", 95 },
                { "Bob", 87 },
                { "Charlie", 92 }
            };

            Console.WriteLine("Dictionary initialized with 3 items:");
            foreach (var kvp in scores)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

            Console.WriteLine("\nAdding new entry:");
            scores["Diana"] = 89;
            Console.WriteLine($"  scores[\"Diana\"] = 89");

            Console.WriteLine("\nUpdating existing entry:");
            scores["Alice"] = 96;
            Console.WriteLine($"  scores[\"Alice\"] = 96 (was 95)");

            Console.WriteLine("\nTryGetValue (safe retrieval):");
            if (scores.TryGetValue("Bob", out int bobScore))
                Console.WriteLine($"  Found Bob's score: {bobScore}");

            if (!scores.TryGetValue("Eve", out _))
                Console.WriteLine($"  Eve not found (no KeyNotFoundException)");
        }

        /// <summary>
        /// Demonstrates ContainsKey and Remove
        /// Time Complexity: O(1) average for both
        /// </summary>
        static void RunDictionaryContainsAndRemoveDemo()
        {
            Console.WriteLine("--- Contains and Remove ---\n");

            var dict = new Dictionary<string, string>
            {
                { "USA", "Washington" },
                { "France", "Paris" },
                { "Japan", "Tokyo" },
                { "Brazil", "Brasília" }
            };

            Console.WriteLine("Dictionary contents:");
            Console.WriteLine($"  Countries: {dict.Count}");

            Console.WriteLine("\nContainsKey (O(1) average):");
            Console.WriteLine($"  ContainsKey(\"USA\"): {dict.ContainsKey("USA")} ✓");
            Console.WriteLine($"  ContainsKey(\"India\"): {dict.ContainsKey("India")} ✗");

            Console.WriteLine("\nContainsValue (O(n) - must search all values):");
            Console.WriteLine($"  ContainsValue(\"Paris\"): {dict.ContainsValue("Paris")} ✓");

            Console.WriteLine("\nRemoving entries (O(1) average):");
            bool removed = dict.Remove("France");
            Console.WriteLine($"  Remove(\"France\"): {removed}");
            Console.WriteLine($"  Remaining: {dict.Count} entries");

            Console.WriteLine("\nTryRemove equivalent (manual check):");
            if (dict.TryGetValue("Japan", out var capital))
            {
                dict.Remove("Japan");
                Console.WriteLine($"  Removed Japan ({capital})");
            }
        }

        /// <summary>
        /// Demonstrates SortedDictionary<K, V> - tree-based, keeps keys sorted
        /// Time Complexity: Add O(log n), Remove O(log n), Contains O(log n)
        /// </summary>
        static void RunSortedDictionaryDemo()
        {
            Console.WriteLine("--- SortedDictionary<K, V> (Tree-based) ---\n");

            var sorted = new SortedDictionary<string, int>();

            Console.WriteLine("Adding items (will be sorted by key):");
            sorted["Cherry"] = 3;
            sorted["Apple"] = 1;
            sorted["Banana"] = 2;
            sorted["Date"] = 4;

            Console.WriteLine("Iterating (automatic sort by key):");
            foreach (var kvp in sorted)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

            Console.WriteLine($"\nKeys in order: [{string.Join(", ", sorted.Keys)}]");
            Console.WriteLine($"Values in key order: [{string.Join(", ", sorted.Values)}]");

            Console.WriteLine("\nTime Complexity:");
            Console.WriteLine("  Add: O(log n)");
            Console.WriteLine("  Remove: O(log n)");
            Console.WriteLine("  Iteration yields sorted order");
        }

        /// <summary>
        /// Demonstrates case sensitivity in dictionaries
        /// </summary>
        static void RunCaseSensitivityDemo()
        {
            Console.WriteLine("--- Case Sensitivity ---\n");

            var dict = new Dictionary<string, string>();

            Console.WriteLine("Default Dictionary (case-sensitive):");
            dict["Hello"] = "world";
            dict["hello"] = "WORLD";  // Different key
            Console.WriteLine($"  \"Hello\": {dict["Hello"]}");
            Console.WriteLine($"  \"hello\": {dict["hello"]}");
            Console.WriteLine($"  Count: {dict.Count}");

            Console.WriteLine("\nCase-insensitive Dictionary:");
            var caseInsensitive = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            caseInsensitive["Hello"] = "world";
            caseInsensitive["hello"] = "WORLD";  // Same key (case-insensitive)
            Console.WriteLine($"  \"Hello\": {caseInsensitive["Hello"]}");
            Console.WriteLine($"  Count: {caseInsensitive.Count} (only 1 entry)");
        }

        /// <summary>
        /// Demonstrates custom key types with Dictionary
        /// </summary>
        static void RunCustomKeyDemo()
        {
            Console.WriteLine("--- Custom Key Types ---\n");

            var cache = new Dictionary<int, Person>();

            var alice = new Person { Id = 1, Name = "Alice", Age = 30 };
            var bob = new Person { Id = 2, Name = "Bob", Age = 25 };

            cache[alice.Id] = alice;
            cache[bob.Id] = bob;

            Console.WriteLine("Retrieving by custom key:");
            if (cache.TryGetValue(1, out var person))
                Console.WriteLine($"  ID 1: {person.Name}, Age {person.Age}");

            Console.WriteLine("\nUsing Tuple as key:");
            var tupleDict = new Dictionary<(int, string), string>();
            tupleDict[(1, "Alice")] = "Engineer";
            tupleDict[(2, "Bob")] = "Designer";

            Console.WriteLine("Tuple keys:");
            foreach (var kvp in tupleDict)
                Console.WriteLine($"  ({kvp.Key.Item1}, {kvp.Key.Item2}): {kvp.Value}");
        }

        /// <summary>
        /// Real-world example: Word frequency counter
        /// </summary>
        static void RunWordCountDemo()
        {
            Console.WriteLine("--- Word Frequency Counter ---\n");

            string text = "the quick brown fox jumps over the lazy dog the fox jumps";
            var words = text.Split(' ');

            var wordCount = new Dictionary<string, int>();

            Console.WriteLine("Counting words:");
            foreach (var word in words)
            {
                if (wordCount.ContainsKey(word))
                    wordCount[word]++;
                else
                    wordCount[word] = 1;
            }

            Console.WriteLine("\nWord frequencies:");
            var sorted = wordCount.OrderByDescending(kvp => kvp.Value);
            foreach (var kvp in sorted)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");

            Console.WriteLine($"\nTotal unique words: {wordCount.Count}");
        }

        /// <summary>
        /// Real-world example: LRU (Least Recently Used) Cache
        /// Uses Dictionary for O(1) lookup + LinkedList for ordering
        /// </summary>
        static void RunLRUCacheDemo()
        {
            Console.WriteLine("--- LRU Cache ---\n");

            var cache = new LRUCache<string, int>(3);

            Console.WriteLine("Adding items to LRU Cache (capacity = 3):");
            cache.Set("A", 1);
            cache.Set("B", 2);
            cache.Set("C", 3);
            Console.WriteLine("  Added A, B, C");

            Console.WriteLine("\nAccessing A (moves to end):");
            int val = cache.Get("A");
            Console.WriteLine($"  A = {val}");

            Console.WriteLine("\nAdding D (evicts least recently used):");
            cache.Set("D", 4);
            Console.WriteLine("  B was evicted (least recently used)");

            Console.WriteLine("\nCache contents (most to least recent):");
            Console.WriteLine($"  C (least recent), A, D (most recent)");

            Console.WriteLine("\nTrying to get B (was evicted):");
            int result = cache.Get("B");
            Console.WriteLine($"  B = {(result == -1 ? "NOT FOUND" : result.ToString())}");
        }

        /// <summary>
        /// Performance comparison: Dictionary vs SortedDictionary
        /// Dictionary: O(1) avg, SortedDictionary: O(log n)
        /// </summary>
        static void RunDictionaryVsSortedPerformanceDemo()
        {
            Console.WriteLine("--- Dictionary vs SortedDictionary Performance ---\n");

            int n = 100000;
            var sw = Stopwatch.StartNew();

            // Dictionary insertion
            var dict = new Dictionary<int, int>();
            sw.Restart();
            for (int i = 0; i < n; i++)
                dict[i] = i * 2;
            sw.Stop();
            Console.WriteLine($"Dictionary Add {n} items: {sw.ElapsedMilliseconds}ms (O(1) avg)");

            // SortedDictionary insertion
            var sorted = new SortedDictionary<int, int>();
            sw.Restart();
            for (int i = 0; i < n; i++)
                sorted[i] = i * 2;
            sw.Stop();
            Console.WriteLine($"SortedDictionary Add {n} items: {sw.ElapsedMilliseconds}ms (O(log n))");

            // Dictionary lookup
            sw.Restart();
            int sum = 0;
            for (int i = 0; i < n; i++)
                sum += dict[i];
            sw.Stop();
            Console.WriteLine($"\nDictionary lookup {n} times: {sw.ElapsedMilliseconds}ms (O(1) avg)");

            // SortedDictionary lookup
            sw.Restart();
            sum = 0;
            for (int i = 0; i < n; i++)
                sum += sorted[i];
            sw.Stop();
            Console.WriteLine($"SortedDictionary lookup {n} times: {sw.ElapsedMilliseconds}ms (O(log n))");

            // Dictionary iteration
            sw.Restart();
            sum = 0;
            foreach (var kvp in dict)
                sum += kvp.Value;
            sw.Stop();
            Console.WriteLine($"\nDictionary iterate: {sw.ElapsedMilliseconds}ms (unordered)");

            // SortedDictionary iteration
            sw.Restart();
            sum = 0;
            foreach (var kvp in sorted)
                sum += kvp.Value;
            sw.Stop();
            Console.WriteLine($"SortedDictionary iterate: {sw.ElapsedMilliseconds}ms (sorted order)");
        }

        /// <summary>
        /// Comparison: Dictionary vs List for lookups
        /// </summary>
        static void RunDictionaryVsListDemo()
        {
            Console.WriteLine("--- Dictionary vs List Performance ---\n");

            int n = 10000;
            var sw = Stopwatch.StartNew();

            // Create list with tuples
            var list = new List<(int id, string value)>();
            for (int i = 0; i < n; i++)
                list.Add((i, $"Value{i}"));

            // List lookup by id (O(n))
            sw.Restart();
            int found = 0;
            for (int query = 0; query < 100; query++)
            {
                var result = list.FirstOrDefault(x => x.id == query * 10);
                if (result.value != null) found++;
            }
            sw.Stop();
            Console.WriteLine($"List.FirstOrDefault() 100 lookups: {sw.ElapsedMilliseconds}ms (O(n) per lookup)");

            // Create dictionary
            var dict = new Dictionary<int, string>();
            for (int i = 0; i < n; i++)
                dict[i] = $"Value{i}";

            // Dictionary lookup (O(1) avg)
            sw.Restart();
            found = 0;
            for (int query = 0; query < 100; query++)
            {
                if (dict.TryGetValue(query * 10, out _))
                    found++;
            }
            sw.Stop();
            Console.WriteLine($"Dictionary lookup 100 times: {sw.ElapsedMilliseconds}ms (O(1) avg)");

            Console.WriteLine($"\n✓ Dictionary is much faster for key-based lookups!");
        }
    }

    // ============ Helper Types ============

    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
    }

    /// <summary>
    /// LRU Cache implementation using Dictionary + LinkedList
    /// Time Complexity: Get O(1), Set O(1)
    /// </summary>
    public class LRUCache<TKey, TValue>
    {
        private readonly int capacity;
        private readonly Dictionary<TKey, LinkedListNode<(TKey, TValue)>> cache;
        private readonly LinkedList<(TKey, TValue)> order;

        public LRUCache(int maxCapacity)
        {
            capacity = maxCapacity;
            cache = new Dictionary<TKey, LinkedListNode<(TKey, TValue)>>(capacity);
            order = new LinkedList<(TKey, TValue)>();
        }

        public TValue Get(TKey key)
        {
            if (cache.TryGetValue(key, out var node))
            {
                order.Remove(node);
                var newNode = order.AddLast((key, node.Value.Item2));
                cache[key] = newNode;
                return node.Value.Item2;
            }
            return default;
        }

        public void Set(TKey key, TValue value)
        {
            if (cache.TryGetValue(key, out var node))
            {
                order.Remove(node);
                cache.Remove(key);
            }
            else if (cache.Count >= capacity)
            {
                var lru = order.First;
                order.RemoveFirst();
                cache.Remove(lru.Value.Item1);
            }

            var newNode = order.AddLast((key, value));
            cache[key] = newNode;
        }
    }
}
