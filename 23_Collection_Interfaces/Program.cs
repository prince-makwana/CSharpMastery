using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpMastery.Collection_Interfaces
{
    /// <summary>
    /// Project 23: Collection Interfaces
    /// 
    /// Demonstrates:
    /// - IEnumerable<T>: Read-only iteration (minimal interface)
    /// - ICollection<T>: Add Count, Add, Remove, Contains
    /// - IList<T>: Add indexed access (O(1) or O(n) depending on implementation)
    /// - IQueryable<T>: Remote execution via expression trees
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 23: Collection Interfaces ===\n");

            // Uncomment to run individual demonstrations:
            // RunIEnumerableDemo();
            // RunICollectionDemo();
            // RunIListDemo();
            // RunCovarianceDemo();
            // RunInterfaceChoiceDemo();
            // RunIQueryableDemo();
            // RunPerformanceComparisonDemo();
            // RunGenericParameterDemo();
            // RunCustomEnumerableDemo();
            // RunInterfaceHierarchyDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        static void RunIEnumerableDemo()
        {
            Console.WriteLine("--- IEnumerable<T> (Read-Only Iteration) ---\n");
            IEnumerable<int> numbers = new[] { 1, 2, 3, 4, 5 };
            foreach (int num in numbers)
                Console.WriteLine($"  {num}");
        }

        static void RunICollectionDemo()
        {
            Console.WriteLine("--- ICollection<T> (Mutable with Count) ---\n");
            ICollection<string> items = new List<string> { "Apple", "Banana", "Cherry" };
            Console.WriteLine($"Count: {items.Count}");
            items.Add("Date");
            Console.WriteLine($"After Add: {items.Count}");
            Console.WriteLine($"Contains('Banana'): {items.Contains("Banana")}");
        }

        static void RunIListDemo()
        {
            Console.WriteLine("--- IList<T> (Random Access via Index) ---\n");
            IList<int> list = new List<int> { 10, 20, 30, 40, 50 };
            Console.WriteLine($"list[0]: {list[0]} (O(1) for List<T>)");
            Console.WriteLine($"list[2]: {list[2]}");
            list.Insert(2, 25);
            Console.WriteLine($"After Insert(2, 25): [{string.Join(", ", list)}]");
            list.RemoveAt(1);
            Console.WriteLine($"After RemoveAt(1): [{string.Join(", ", list)}]");
        }

        static void RunCovarianceDemo()
        {
            Console.WriteLine("--- Covariance (out keyword) ---\n");
            var dogs = new List<Dog> { new Dog { Name = "Buddy" } };
            IEnumerable<Animal> animals = dogs;
            foreach (var animal in animals)
                Console.WriteLine($"  {animal.Name} ({animal.GetType().Name})");
        }

        static void RunInterfaceChoiceDemo()
        {
            Console.WriteLine("--- Choosing the Right Interface ---\n");
            var processor = new DataProcessor();
            var list = new List<Person> { new Person { Name = "Alice" }, new Person { Name = "Bob" } };
            processor.Display(list);
            processor.Process(list);
            processor.FindMiddle(list);
        }

        static void RunIQueryableDemo()
        {
            Console.WriteLine("--- IEnumerable vs IQueryable ---\n");
            var people = new List<Person>
            {
                new Person { Name = "Alice", Age = 30 },
                new Person { Name = "Bob", Age = 28 },
                new Person { Name = "Charlie", Age = 35 }
            };
            IEnumerable<Person> enumerable = people.AsEnumerable();
            var result = enumerable
                .Where(p => p.Age > 28)
                .Select(p => p.Name);
            Console.WriteLine($"Results: [{string.Join(", ", result)}]");
        }

        static void RunPerformanceComparisonDemo()
        {
            Console.WriteLine("--- Performance: List Indexing ---\n");
            int n = 1000;
            IList<int> list = new List<int>(Enumerable.Range(0, n));
            int sum = 0;
            for (int i = 0; i < n; i++)
                sum += list[i];
            Console.WriteLine($"List<T> indexing {n} times: sum={sum}");
        }

        static void RunGenericParameterDemo()
        {
            Console.WriteLine("--- Generic Method with IList Parameter ---\n");
            var list = new List<int> { 1, 3, 2, 5, 4 };
            var sorted = Algorithms.BinarySearch(list, 3);
            Console.WriteLine($"List contains 3: {sorted}");
        }

        static void RunCustomEnumerableDemo()
        {
            Console.WriteLine("--- Custom IEnumerable Implementation ---\n");
            var counter = new CountingSequence(5);
            foreach (int num in counter)
                Console.WriteLine($"  {num}");
        }

        static void RunInterfaceHierarchyDemo()
        {
            Console.WriteLine("--- Interface Hierarchy ---\n");
            Console.WriteLine("IEnumerable<T>");
            Console.WriteLine("  ↓");
            Console.WriteLine("ICollection<T> (Count, Add, Remove, Contains)");
            Console.WriteLine("  ↓");
            Console.WriteLine("IList<T> ([] indexer, Insert, RemoveAt)");
            Console.WriteLine("\nIQueryable<T> : IEnumerable<T>");
            Console.WriteLine("  (Expression trees for translation)");
        }
    }

    public class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class Animal
    {
        public string Name { get; set; }
    }

    public class Dog : Animal { }

    public class DataProcessor
    {
        public void Display(IEnumerable<Person> people)
        {
            Console.WriteLine("  Displaying:");
            foreach (var p in people)
                Console.WriteLine($"    {p.Name}");
        }

        public void Process(ICollection<Person> people)
        {
            Console.WriteLine($"  Processing {people.Count} people");
        }

        public void FindMiddle(IList<Person> people)
        {
            if (people.Count > 0)
            {
                int mid = people.Count / 2;
                Console.WriteLine($"  Middle: {people[mid].Name}");
            }
        }
    }

    public static class Algorithms
    {
        public static bool BinarySearch(IList<int> list, int target)
        {
            int left = 0, right = list.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (list[mid] == target) return true;
                if (list[mid] < target) left = mid + 1;
                else right = mid - 1;
            }
            return false;
        }
    }

    public class CountingSequence : IEnumerable<int>
    {
        private int max;

        public CountingSequence(int max) => this.max = max;

        public IEnumerator<int> GetEnumerator()
        {
            for (int i = 0; i < max; i++)
                yield return i;
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            => GetEnumerator();
    }
}
