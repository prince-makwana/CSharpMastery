using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Collections_Sets
{
    /// <summary>
    /// Project 16: Collections - Sets
    /// 
    /// Demonstrates HashSet<T> and SortedSet<T> with:
    /// - Basic operations (Add, Remove, Contains)
    /// - Set mathematics (Union, Intersection, Difference)
    /// - Performance comparisons
    /// - Real-world examples
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 16: Collections - Sets ===\n");

            // Uncomment to run individual demonstrations:
            // RunHashSetBasicsDemo();
            // RunHashSetOperationsDemo();
            // RunSetMathematicsDemo();
            // RunSortedSetBasicsDemo();
            // RunSortedSetRangeDemo();
            // RunDeduplicationDemo();
            // RunHashSetVsSortedSetPerformanceDemo();
            // RunSetOperationsExampleDemo();
            // RunLeaderboardDemo();
            // RunUniqueWordCounterDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates HashSet<T> basic operations
        /// </summary>
        static void RunHashSetBasicsDemo()
        {
            Console.WriteLine("--- HashSet<T> Basics ---\n");

            var numbers = new HashSet<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Initial set: {{{string.Join(", ", numbers)}}}");
            Console.WriteLine($"Count: {numbers.Count}");

            // Add
            Console.WriteLine("\n--- Adding Elements ---");
            bool added = numbers.Add(6);
            Console.WriteLine($"Add(6): {added} → Set: {{{string.Join(", ", numbers)}}}");

            bool duplicate = numbers.Add(3);
            Console.WriteLine($"Add(3):  {duplicate} → Duplicate ignored, Count: {numbers.Count}");

            // Contains
            Console.WriteLine("\n--- Contains (O(1) average) ---");
            Console.WriteLine($"Contains(3): {numbers.Contains(3)}");
            Console.WriteLine($"Contains(10): {numbers.Contains(10)}");

            // Remove
            Console.WriteLine("\n--- Remove ---");
            bool removed = numbers.Remove(3);
            Console.WriteLine($"Remove(3): {removed} → Set: {{{string.Join(", ", numbers)}}}");

            // Iteration
            Console.WriteLine("\n--- Iteration ---");
            Console.Write("Elements: ");
            foreach (int num in numbers)
                Console.Write($"{num} ");
            Console.WriteLine();
        }

        /// <summary>
        /// Demonstrates set operations (Union, Intersection, Difference)
        /// </summary>
        static void RunSetMathematicsDemo()
        {
            Console.WriteLine("--- Set Mathematics Operations ---\n");

            var setA = new HashSet<int> { 1, 2, 3 };
            var setB = new HashSet<int> { 3, 4, 5 };

            Console.WriteLine($"SetA: {{{string.Join(", ", setA)}}}");
            Console.WriteLine($"SetB: {{{string.Join(", ", setB)}}}");

            // Union
            Console.WriteLine("\n--- Union (All elements from both) ---");
            var unionSet = new HashSet<int>(setA);
            unionSet.UnionWith(setB);
            Console.WriteLine($"Union: {{{string.Join(", ", unionSet)}}}");

            // Intersection
            Console.WriteLine("\n--- Intersection (Common elements) ---");
            var intersectSet = new HashSet<int>(setA);
            intersectSet.IntersectWith(setB);
            Console.WriteLine($"Intersection: {{{string.Join(", ", intersectSet)}}}");

            // Difference
            Console.WriteLine("\n--- Difference (Only in A) ---");
            var diffSet = new HashSet<int>(setA);
            diffSet.ExceptWith(setB);
            Console.WriteLine($"A - B: {{{string.Join(", ", diffSet)}}}");

            // Symmetric Difference
            Console.WriteLine("\n--- Symmetric Difference (In either but not both) ---");
            var symSet = new HashSet<int>(setA);
            symSet.SymmetricExceptWith(setB);
            Console.WriteLine($"SymmetricDifference: {{{string.Join(", ", symSet)}}}");

            // Subset and Superset
            Console.WriteLine("\n--- Subset / Superset ---");
            var small = new HashSet<int> { 1, 2 };
            var large = new HashSet<int> { 1, 2, 3 };
            Console.WriteLine($"IsSubsetOf: {small.IsSubsetOf(large)}");
            Console.WriteLine($"IsSupersetOf: {large.IsSupersetOf(small)}");
            Console.WriteLine($"Overlaps: {small.Overlaps(large)}");
        }

        /// <summary>
        /// Demonstrates HashSet vs SortedSet operations
        /// </summary>
        static void RunSortedSetBasicsDemo()
        {
            Console.WriteLine("--- SortedSet<T> Basics ---\n");

            var sorted = new SortedSet<int> { 5, 2, 8, 1, 9 };
            Console.WriteLine("Created SortedSet with: 5, 2, 8, 1, 9");
            Console.WriteLine($"Automatically sorted: {{{string.Join(", ", sorted)}}}");

            // Add (elements stay sorted)
            Console.WriteLine("\n--- Add (maintains sorted order) ---");
            sorted.Add(3);
            Console.WriteLine($"After Add(3): {{{string.Join(", ", sorted)}}}");

            // Min/Max
            Console.WriteLine("\n--- Min/Max (O(log n)) ---");
            Console.WriteLine($"Min: {sorted.Min}");
            Console.WriteLine($"Max: {sorted.Max}");

            // Contains
            Console.WriteLine("\n--- Contains (O(log n)) ---");
            Console.WriteLine($"Contains(5): {sorted.Contains(5)}");
            Console.WriteLine($"Contains(10): {sorted.Contains(10)}");

            // Remove
            Console.WriteLine("\n--- Remove ---");
            sorted.Remove(3);
            Console.WriteLine($"After Remove(3): {{{string.Join(", ", sorted)}}}");
        }

        /// <summary>
        /// Demonstrates SortedSet range queries
        /// </summary>
        static void RunSortedSetRangeDemo()
        {
            Console.WriteLine("--- SortedSet Range Queries ---\n");

            var sorted = new SortedSet<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine($"Original set: {{{string.Join(", ", sorted)}}}");

            // GetViewBetween
            Console.WriteLine("\n--- GetViewBetween (Range query, O(log n + k)) ---");
            var range = sorted.GetViewBetween(3, 7);
            Console.WriteLine($"Range [3, 7]: {{{string.Join(", ", range)}}}");

            // Reverse iteration
            Console.WriteLine("\n--- Reverse Iteration ---");
            Console.Write("Descending: ");
            foreach (var value in sorted.Reverse())
                Console.Write($"{value} ");
            Console.WriteLine();

            // ElementAt with LINQ
            Console.WriteLine("\n--- ElementAt (getting kth smallest) ---");
            Console.WriteLine($"3rd smallest: {sorted.ElementAt(2)}");  // 0-indexed
            Console.WriteLine($"5th smallest: {sorted.ElementAt(4)}");
        }

        /// <summary>
        /// Demonstrates deduplication with HashSet
        /// </summary>
        static void RunDeduplicationDemo()
        {
            Console.WriteLine("--- Deduplication with HashSet ---\n");

            var numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4, 5, 5 };
            Console.WriteLine($"Original list: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Count: {numbers.Count}");

            // Deduplicate
            var unique = new HashSet<int>(numbers);
            Console.WriteLine($"\nAfter HashSet dedup: {{{string.Join(", ", unique)}}}");
            Console.WriteLine($"Unique count: {unique.Count}");

            // Back to list if needed
            var dedupList = unique.ToList();
            Console.WriteLine($"As sorted list: [{string.Join(", ", dedupList.OrderBy(x => x))}]");

            // Count duplicates removed
            Console.WriteLine($"\nDuplicates removed: {numbers.Count - unique.Count}");
        }

        /// <summary>
        /// Demonstrates HashSet vs SortedSet performance
        /// </summary>
        static void RunHashSetVsSortedSetPerformanceDemo()
        {
            Console.WriteLine("--- HashSet vs SortedSet Performance ---\n");

            const int itemCount = 100000;
            var stopwatch = new Stopwatch();

            // HashSet Add performance
            stopwatch.Start();
            var hashSet = new HashSet<int>();
            for (int i = 0; i < itemCount; i++)
                hashSet.Add(i);
            stopwatch.Stop();
            Console.WriteLine($"HashSet<int>.Add({itemCount} items): {stopwatch.ElapsedMilliseconds}ms (O(1) avg)");

            // SortedSet Add performance
            stopwatch.Restart();
            var sortedSet = new SortedSet<int>();
            for (int i = 0; i < itemCount; i++)
                sortedSet.Add(i);
            stopwatch.Stop();
            Console.WriteLine($"SortedSet<int>.Add({itemCount} items): {stopwatch.ElapsedMilliseconds}ms (O(log n))");

            // HashSet Contains
            stopwatch.Restart();
            for (int i = 0; i < 10000; i++)
                hashSet.Contains(i);
            stopwatch.Stop();
            Console.WriteLine($"\nHashSet.Contains (10k random): {stopwatch.ElapsedMilliseconds}ms (O(1) avg)");

            // SortedSet Contains
            stopwatch.Restart();
            for (int i = 0; i < 10000; i++)
                sortedSet.Contains(i);
            stopwatch.Stop();
            Console.WriteLine($"SortedSet.Contains (10k random): {stopwatch.ElapsedMilliseconds}ms (O(log n))");

            // HashSet iteration
            stopwatch.Restart();
            int hashSum = 0;
            foreach (var value in hashSet)
                hashSum += value;
            stopwatch.Stop();
            Console.WriteLine($"\nHashSet iteration (unordered): {stopwatch.ElapsedMilliseconds}ms");

            // SortedSet iteration
            stopwatch.Restart();
            int sortedSum = 0;
            foreach (var value in sortedSet)
                sortedSum += value;
            stopwatch.Stop();
            Console.WriteLine($"SortedSet iteration (sorted): {stopwatch.ElapsedMilliseconds}ms");

            Console.WriteLine($"\n✓ Both produce correct results:");
            Console.WriteLine($"  HashSet sum: {hashSum}");
            Console.WriteLine($"  SortedSet sum: {sortedSum}");
        }

        /// <summary>
        /// Demonstrates finding common elements between sets
        /// </summary>
        static void RunSetOperationsExampleDemo()
        {
            Console.WriteLine("--- Set Operations Example ---\n");

            var list1 = new List<int> { 1, 2, 3, 4, 5 };
            var list2 = new List<int> { 4, 5, 6, 7, 8 };

            Console.WriteLine($"List 1: [{string.Join(", ", list1)}]");
            Console.WriteLine($"List 2: [{string.Join(", ", list2)}]");

            // Common elements
            var set1 = new HashSet<int>(list1);
            var set2 = new HashSet<int>(list2);
            var common = new HashSet<int>(set1);
            common.IntersectWith(set2);
            Console.WriteLine($"\nCommon elements: {{{string.Join(", ", common)}}}");

            // Only in list1
            var onlyList1 = new HashSet<int>(set1);
            onlyList1.ExceptWith(set2);
            Console.WriteLine($"Only in List1: {{{string.Join(", ", onlyList1)}}}");

            // Only in list2
            var onlyList2 = new HashSet<int>(set2);
            onlyList2.ExceptWith(set1);
            Console.WriteLine($"Only in List2: {{{string.Join(", ", onlyList2)}}}");

            // All unique
            var allUnique = new HashSet<int>(list1);
            allUnique.UnionWith(set2);
            Console.WriteLine($"All unique: {{{string.Join(", ", allUnique)}}}");
        }

        /// <summary>
        /// Demonstrates a leaderboard using SortedSet
        /// </summary>
        static void RunLeaderboardDemo()
        {
            Console.WriteLine("--- Leaderboard with SortedSet ---\n");

            var leaderboard = new SortedSet<int>(new ReverseComparer<int>())
            {
                100, 95, 88, 92, 87, 99, 85
            };

            Console.WriteLine("Leaderboard (Highest to Lowest):");
            int rank = 1;
            foreach (var score in leaderboard)
            {
                Console.WriteLine($"#{rank}: {score}");
                rank++;
            }

            // Add new score
            Console.WriteLine("\nAdding score 91...");
            leaderboard.Add(91);
            Console.WriteLine("Updated Leaderboard:");
            rank = 1;
            foreach (var score in leaderboard)
            {
                Console.WriteLine($"#{rank}: {score}");
                rank++;
            }

            // Best and worst
            Console.WriteLine($"\nHighest score: {leaderboard.First()}");
            Console.WriteLine($"Lowest score: {leaderboard.Last()}");
        }

        /// <summary>
        /// Demonstrates unique word counting
        /// </summary>
        static void RunUniqueWordCounterDemo()
        {
            Console.WriteLine("--- Unique Word Counter ---\n");

            string text = "the quick brown fox jumps over the lazy dog the quick fox";
            Console.WriteLine($"Text: \"{text}\"");

            var words = text.ToLower()
                .Split(new[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"\nTotal words: {words.Length}");

            var uniqueWords = new HashSet<string>(words);
            Console.WriteLine($"Unique words: {uniqueWords.Count}");

            Console.WriteLine("\nUnique words (sorted):");
            foreach (var word in uniqueWords.OrderBy(w => w))
            {
                int frequency = System.Linq.Enumerable.Count(words, w => w == word);
                Console.WriteLine($"  {word}: {frequency} time(s)");
            }
        }

        /// <summary>
        /// Demonstrates HashSet operations
        /// </summary>
        static void RunHashSetOperationsDemo()
        {
            Console.WriteLine("--- HashSet Advanced Operations ---\n");

            var setA = new HashSet<string> { "Apple", "Banana", "Cherry" };
            var setB = new HashSet<string> { "Cherry", "Date", "Elderberry" };

            Console.WriteLine($"SetA: {{{string.Join(", ", setA)}}}");
            Console.WriteLine($"SetB: {{{string.Join(", ", setB)}}}");

            // IsSubsetOf
            Console.WriteLine("\n--- Subset/Superset/Equal Tests ---");
            var small = new HashSet<int> { 1, 2 };
            var large = new HashSet<int> { 1, 2, 3 };
            Console.WriteLine($"{{1,2}} ⊆ {{1,2,3}}: {small.IsSubsetOf(large)}");
            Console.WriteLine($"{{1,2,3}} ⊇ {{1,2}}: {large.IsSupersetOf(small)}");
            Console.WriteLine($"{{1,2}} ⊂ {{1,2,3}} (proper): {small.IsProperSubsetOf(large)}");

            // Overlaps
            Console.WriteLine("\n--- Overlap Test ---");
            Console.WriteLine($"SetA.Overlaps(SetB): {setA.Overlaps(setB)}");

            // SetEquals
            Console.WriteLine("\n--- Set Equality ---");
            var copy = new HashSet<string>(setA);
            Console.WriteLine($"SetA.SetEquals(copy of SetA): {setA.SetEquals(copy)}");
        }
    }

    /// <summary>
    /// Custom comparer for reverse sorting in SortedSet
    /// </summary>
    public class ReverseComparer<T> : IComparer<T> where T : IComparable<T>
    {
        public int Compare(T x, T y)
        {
            return y.CompareTo(x);  // Reverse order (highest first)
        }
    }
}
