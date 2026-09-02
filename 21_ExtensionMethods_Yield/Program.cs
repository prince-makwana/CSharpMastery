using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace CSharpMastery.ExtensionMethods_Yield
{
    /// <summary>
    /// Project 21: Extension Methods & Yield
    /// 
    /// Demonstrates:
    /// - Extension methods for readable, fluent APIs
    /// - Lazy evaluation using yield return
    /// - Custom iterators and IEnumerable<T> patterns
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 21: Extension Methods & Yield ===\n");

            // Uncomment to run individual demonstrations:
            // RunStringExtensionDemo();
            // RunNumberExtensionDemo();
            // RunCollectionExtensionDemo();
            // RunYieldBasicsDemo();
            // RunInfiniteSequenceDemo();
            // RunRangeGeneratorDemo();
            // RunLazyEvaluationDemo();
            // RunFibonacciDemo();
            // RunPaginationDemo();
            // RunMethodChainingDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        static void RunStringExtensionDemo()
        {
            Console.WriteLine("--- String Extension Methods ---\n");
            string text = "hello";
            Console.WriteLine($"\"{text}\".Reverse(): {text.Reverse()}");
            Console.WriteLine($"\"{text}\".Repeat(3): {text.Repeat(3)}");
            Console.WriteLine($"\"racecar\".IsPalindrome(): {"racecar".IsPalindrome()}");
        }

        static void RunNumberExtensionDemo()
        {
            Console.WriteLine("--- Number Extension Methods ---\n");
            Console.WriteLine($"5.IsEven(): {5.IsEven()}");
            Console.WriteLine($"4.IsEven(): {4.IsEven()}");
            Console.WriteLine($"7.IsPrime(): {7.IsPrime()}");
            Console.WriteLine($"5.Factorial(): {5.Factorial()}");
        }

        static void RunCollectionExtensionDemo()
        {
            Console.WriteLine("--- Collection Extension Methods ---\n");
            var list = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine($"Sum: {list.Sum()}");
            Console.WriteLine($"Average: {list.Average():F2}");
            Console.WriteLine($"Second: {list.GetSecond()}");
        }

        static void RunYieldBasicsDemo()
        {
            Console.WriteLine("--- Yield Return (Generator Pattern) ---\n");
            Console.WriteLine("EvenNumbers(10):");
            foreach (int num in GeneratorMethods.EvenNumbers(10))
                Console.WriteLine($"  {num}");
        }

        static void RunInfiniteSequenceDemo()
        {
            Console.WriteLine("--- Infinite Sequence (yield) ---\n");
            Console.WriteLine("First 10 natural numbers:");
            var firstTen = GeneratorMethods.NaturalNumbers().Take(10);
            foreach (int num in firstTen)
                Console.WriteLine($"  {num}");
        }

        static void RunRangeGeneratorDemo()
        {
            Console.WriteLine("--- Range Generator ---\n");
            Console.WriteLine("Range(10, 5):");
            foreach (int num in GeneratorMethods.Range(10, 5))
                Console.WriteLine($"  {num}");
        }

        static void RunLazyEvaluationDemo()
        {
            Console.WriteLine("--- Lazy Evaluation (Deferred Execution) ---\n");
            Console.WriteLine("Creating generator (no work yet):");
            var query = GeneratorMethods.EvenNumbers(10);
            Console.WriteLine("Enumerating:");
            foreach (int num in query)
                Console.WriteLine($"  {num}");
        }

        static void RunFibonacciDemo()
        {
            Console.WriteLine("--- Fibonacci Sequence ---\n");
            Console.WriteLine("First 10 Fibonacci:");
            var fibs = GeneratorMethods.Fibonacci().Take(10);
            foreach (long fib in fibs)
                Console.WriteLine($"  {fib}");
        }

        static void RunPaginationDemo()
        {
            Console.WriteLine("--- Pagination with Yield ---\n");
            var data = Enumerable.Range(1, 13).ToList();
            int pageNum = 1;
            foreach (var page in data.Paginate(5))
            {
                Console.WriteLine($"Page {pageNum}: [{string.Join(", ", page)}]");
                pageNum++;
            }
        }

        static void RunMethodChainingDemo()
        {
            Console.WriteLine("--- Method Chaining (Fluent API) ---\n");
            var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var result = numbers
                .CustomWhere(x => x > 2)
                .CustomSelect(x => x * 10)
                .CustomWhere(x => x < 80);
            Console.WriteLine($"Chained result: [{string.Join(", ", result)}]");
        }
    }

    /// <summary>
    /// String extension methods
    /// </summary>
    public static class StringExtensions
    {
        public static string Reverse(this string str)
        {
            var chars = str.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);
        }

        public static string Repeat(this string str, int times)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < times; i++)
                sb.Append(str);
            return sb.ToString();
        }

        public static bool IsPalindrome(this string str)
        {
            var clean = Regex.Replace(str, @"[^a-zA-Z0-9]", "").ToLower();
            return clean == new string(clean.Reverse().ToArray());
        }
    }

    /// <summary>
    /// Numeric extension methods
    /// </summary>
    public static class NumericExtensions
    {
        public static bool IsEven(this int num) => num % 2 == 0;

        public static bool IsPrime(this int num)
        {
            if (num < 2) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;
            for (int i = 3; i * i <= num; i += 2)
                if (num % i == 0) return false;
            return true;
        }

        public static long Factorial(this int num)
        {
            if (num < 0) throw new ArgumentException("Must be >= 0");
            long result = 1;
            for (int i = 2; i <= num; i++)
                result *= i;
            return result;
        }
    }

    /// <summary>
    /// Collection extension methods
    /// </summary>
    public static class CollectionExtensions
    {
        public static T GetSecond<T>(this IList<T> list)
        {
            if (list.Count < 2)
                throw new InvalidOperationException("List must have at least 2 elements");
            return list[1];
        }

        public static int Sum(this IEnumerable<int> source)
        {
            int sum = 0;
            foreach (var item in source)
                sum += item;
            return sum;
        }

        public static double Average(this IEnumerable<int> source)
        {
            int sum = 0;
            int count = 0;
            foreach (var item in source)
            {
                sum += item;
                count++;
            }
            return count == 0 ? 0 : (double)sum / count;
        }

        public static IEnumerable<T> CustomWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            foreach (var item in source)
                if (predicate(item))
                    yield return item;
        }

        public static IEnumerable<TResult> CustomSelect<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
        {
            foreach (var item in source)
                yield return selector(item);
        }

        public static IEnumerable<List<T>> Paginate<T>(this IEnumerable<T> source, int pageSize)
        {
            var page = new List<T>(pageSize);
            foreach (var item in source)
            {
                page.Add(item);
                if (page.Count == pageSize)
                {
                    yield return page;
                    page = new List<T>(pageSize);
                }
            }
            if (page.Count > 0)
                yield return page;
        }
    }

    /// <summary>
    /// Generator methods using yield return
    /// </summary>
    public static class GeneratorMethods
    {
        public static IEnumerable<int> EvenNumbers(int max)
        {
            for (int i = 0; i <= max; i += 2)
                yield return i;
        }

        public static IEnumerable<int> NaturalNumbers()
        {
            int i = 1;
            while (true)
                yield return i++;
        }

        public static IEnumerable<int> Range(int start, int count)
        {
            for (int i = 0; i < count; i++)
                yield return start + i;
        }

        public static IEnumerable<long> Fibonacci()
        {
            long a = 0, b = 1;
            while (true)
            {
                yield return a;
                (a, b) = (b, a + b);
            }
        }
    }
}
