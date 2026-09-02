using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Delegates
{
    /// <summary>
    /// Project 19: Delegates
    /// 
    /// Demonstrates delegates with:
    /// - Single-cast and multi-cast delegates
    /// - Func<T>, Action<T>, Predicate<T>
    /// - Callback patterns
    /// - Higher-order functions
    /// - Real-world applications (Observer, Strategy)
    /// - Performance comparisons
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        // Custom delegate type
        public delegate void LogDelegate(string message);
        public delegate int CalculateDelegate(int a, int b);
        public delegate bool ValidateDelegate(string input);

        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 19: Delegates ===\n");

            // Uncomment to run individual demonstrations:
            // RunSingleCastDelegateDemo();
            // RunMultiCastDelegateDemo();
            // RunActionDemo();
            // RunFuncDemo();
            // RunPredicateDemo();
            // RunHigherOrderFunctionsDemo();
            // RunCallbackPatternDemo();
            // RunObserverPatternDemo();
            // RunStrategyPatternDemo();
            // RunDelegatePerformanceDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates single-cast delegates with method references and lambdas
        /// </summary>
        static void RunSingleCastDelegateDemo()
        {
            Console.WriteLine("--- Single-Cast Delegates ---\n");

            // Define and use delegates
            CalculateDelegate add = (a, b) => a + b;
            CalculateDelegate multiply = (a, b) => a * b;

            Console.WriteLine("Using delegates with lambdas:");
            Console.WriteLine($"add(3, 5) = {add(3, 5)}");
            Console.WriteLine($"multiply(3, 5) = {multiply(3, 5)}");

            // Method references
            Console.WriteLine("\nUsing delegates with method references:");
            CalculateDelegate subtract = Subtract;
            Console.WriteLine($"subtract(10, 3) = {subtract(10, 3)}");

            // Reassign
            Console.WriteLine("\nReassigning delegate:");
            add = multiply;
            Console.WriteLine($"add now does multiply: add(3, 5) = {add(3, 5)}");
        }

        /// <summary>
        /// Demonstrates multi-cast delegates with += and -=
        /// </summary>
        static void RunMultiCastDelegateDemo()
        {
            Console.WriteLine("--- Multi-Cast Delegates (Chaining) ---\n");

            LogDelegate logger = null;  // Start empty

            Console.WriteLine("Adding subscribers...");
            logger += LogToConsole;
            logger += LogToDebug;
            logger += LogToFile;

            Console.WriteLine($"Subscribers: 3\n");

            Console.WriteLine("Invoking all subscribers:");
            logger?.Invoke("Application started");

            Console.WriteLine("\nRemoving a subscriber (LogToDebug)...");
            logger -= LogToDebug;

            Console.WriteLine("Invoking remaining subscribers:");
            logger?.Invoke("Application still running");

            Console.WriteLine("\nClearing all subscribers...");
            logger = null;

            Console.WriteLine("Attempting to invoke (safe with ?.):");
            logger?.Invoke("Should not appear");
        }

        /// <summary>
        /// Demonstrates Action<T> (void delegates)
        /// </summary>
        static void RunActionDemo()
        {
            Console.WriteLine("--- Action<T> - Void Methods ---\n");

            // Action with one parameter
            Action<string> greet = name => Console.WriteLine($"Hello, {name}!");
            Action<int> countdown = n => Console.WriteLine($"Countdown from {n}...");

            greet("Alice");
            countdown(3);

            // Action with two parameters
            Action<int, int> printSum = (a, b) => Console.WriteLine($"{a} + {b} = {a + b}");
            printSum(5, 3);

            // Action with no parameters
            Action printTime = () => Console.WriteLine($"Current time: {DateTime.Now:HH:mm:ss}");
            printTime();

            // Collection of actions
            Console.WriteLine("\nExecuting multiple actions:");
            var actions = new List<Action>
            {
                () => Console.WriteLine("  ▶ Action 1"),
                () => Console.WriteLine("  ▶ Action 2"),
                () => Console.WriteLine("  ▶ Action 3")
            };

            foreach (var action in actions)
                action?.Invoke();
        }

        /// <summary>
        /// Demonstrates Func<T, TResult> (delegates with return values)
        /// </summary>
        static void RunFuncDemo()
        {
            Console.WriteLine("--- Func<T, TResult> - With Return Values ---\n");

            // Single parameter
            Func<int, int> square = x => x * x;
            Func<string, int> wordCount = s => s.Split(' ').Length;

            Console.WriteLine($"square(5) = {square(5)}");
            Console.WriteLine($"wordCount(\"Hello World C#\") = {wordCount("Hello World C#")}");

            // Multiple parameters
            Func<int, int, int> add = (a, b) => a + b;
            Func<double, double, double> power = Math.Pow;

            Console.WriteLine($"add(7, 3) = {add(7, 3)}");
            Console.WriteLine($"power(2, 3) = {power(2, 3)}");

            // Chaining functions
            Console.WriteLine("\nFunction composition:");
            Func<int, int> addFive = x => x + 5;
            Func<int, int> multiplyByTwo = x => x * 2;
            Func<int, int> composed = x => multiplyByTwo(addFive(x));

            Console.WriteLine($"composed(3) = (3 + 5) * 2 = {composed(3)}");

            // Func with multiple parameters
            Console.WriteLine("\nFunc with multiple parameters:");
            Func<int, int, bool> areIntsEqual = (a, b) => a.Equals(b);
            Console.WriteLine($"areIntsEqual(5, 5) = {areIntsEqual(5, 5)}");
            Console.WriteLine($"areIntsEqual(5, 3) = {areIntsEqual(5, 3)}");
        }

        /// <summary>
        /// Demonstrates Predicate<T> (boolean-returning delegates)
        /// </summary>
        static void RunPredicateDemo()
        {
            Console.WriteLine("--- Predicate<T> - Boolean Results ---\n");

            Predicate<int> isEven = x => x % 2 == 0;
            Predicate<string> isLong = s => s.Length > 5;
            Predicate<int> isPositive = x => x > 0;

            Console.WriteLine($"isEven(4) = {isEven(4)}");
            Console.WriteLine($"isEven(7) = {isEven(7)}");

            Console.WriteLine($"\nisLong(\"Hello\") = {isLong("Hello")}");
            Console.WriteLine($"isLong(\"HelloWorld\") = {isLong("HelloWorld")}");

            Console.WriteLine($"\nisPositive(-5) = {isPositive(-5)}");
            Console.WriteLine($"isPositive(10) = {isPositive(10)}");

            // Using predicates with collections
            Console.WriteLine("\nFiltering with predicates:");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evens = numbers.Where(n => isEven(n)).ToList();
            Console.WriteLine($"Even numbers: [{string.Join(", ", evens)}]");

            var positives = numbers.Where(n => isPositive(n)).ToList();
            Console.WriteLine($"Positive numbers: [{string.Join(", ", positives)}]");
        }

        /// <summary>
        /// Demonstrates higher-order functions (functions that work with functions)
        /// </summary>
        static void RunHigherOrderFunctionsDemo()
        {
            Console.WriteLine("--- Higher-Order Functions ---\n");

            Console.WriteLine("Filter implementation:");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evens = Filter(numbers, x => x % 2 == 0);
            Console.WriteLine($"Even numbers: [{string.Join(", ", evens)}]");

            var biggerThan5 = Filter(numbers, x => x > 5);
            Console.WriteLine($"Numbers > 5: [{string.Join(", ", biggerThan5)}]");

            Console.WriteLine("\nMap implementation:");
            var squared = Map(numbers, x => x * x);
            Console.WriteLine($"Squared: [{string.Join(", ", squared)}]");

            var doubled = Map(numbers, x => x * 2);
            Console.WriteLine($"Doubled: [{string.Join(", ", doubled)}]");

            Console.WriteLine("\nReduce implementation:");
            int sum = Reduce(numbers, (acc, x) => acc + x, 0);
            int product = Reduce(numbers, (acc, x) => acc * x, 1);
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Product: {product}");

            Console.WriteLine("\nMulti-parameter Func:");
            Func<int, int, int> addFunc = (a, b) => a + b;
            Console.WriteLine($"addFunc(7, 3) = {addFunc(7, 3)}");
        }

        /// <summary>
        /// Demonstrates callback pattern
        /// </summary>
        static void RunCallbackPatternDemo()
        {
            Console.WriteLine("--- Callback Pattern ---\n");

            var processor = new DataProcessor();

            Console.WriteLine("Setting up callbacks...");
            processor.OnProcessComplete += (count) =>
                Console.WriteLine($"✓ Callback 1: Processed {count} items");

            processor.OnProcessComplete += (count) =>
                Console.WriteLine($"✓ Callback 2: Total operations completed: {count}");

            Console.WriteLine("\nProcessing data...");
            processor.ProcessData(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
        }

        /// <summary>
        /// Demonstrates observer pattern using delegates
        /// </summary>
        static void RunObserverPatternDemo()
        {
            Console.WriteLine("--- Observer Pattern ---\n");

            var subject = new Subject("Stock Price Monitor");

            // Create observers
            var observer1 = new Observer("Trader A");
            var observer2 = new Observer("Trader B");

            Console.WriteLine("Subscribing observers...");
            subject.Subscribe(observer1.Update);
            subject.Subscribe(observer2.Update);

            Console.WriteLine("\nNotifying observers of price change:");
            subject.Notify("AAPL dropped 5%");

            Console.WriteLine("\nUnsubscribing Trader A...");
            subject.Unsubscribe(observer1.Update);

            Console.WriteLine("Notifying again:");
            subject.Notify("AAPL recovered 3%");
        }

        /// <summary>
        /// Demonstrates strategy pattern using delegates
        /// </summary>
        static void RunStrategyPatternDemo()
        {
            Console.WriteLine("--- Strategy Pattern with Delegates ---\n");

            var data = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };

            Console.WriteLine($"Original data: [{string.Join(", ", data)}]\n");

            // Different sorting strategies
            Console.WriteLine("Sorting Ascending:");
            Sort(data, (a, b) => a.CompareTo(b));
            Console.WriteLine($"  [{string.Join(", ", data)}]");

            data = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };
            Console.WriteLine("\nSorting Descending:");
            Sort(data, (a, b) => b.CompareTo(a));
            Console.WriteLine($"  [{string.Join(", ", data)}]");

            data = new List<int> { 3, 1, 4, 1, 5, 9, 2, 6 };
            Console.WriteLine("\nSorting by Absolute Value:");
            Sort(data, (a, b) => Math.Abs(a).CompareTo(Math.Abs(b)));
            Console.WriteLine($"  [{string.Join(", ", data)}]");
        }

        /// <summary>
        /// Compares delegate invocation performance with direct calls
        /// </summary>
        static void RunDelegatePerformanceDemo()
        {
            Console.WriteLine("--- Delegate Performance vs Direct Call ---\n");

            const long iterations = 10_000_000;
            var sw = Stopwatch.StartNew();

            // Direct method call
            for (long i = 0; i < iterations; i++)
                Add(1, 2);

            sw.Stop();
            var directTime = sw.ElapsedMilliseconds;
            Console.WriteLine($"Direct call (10M times): {directTime}ms");

            // Delegate invocation
            Func<int, int, int> add = Add;
            sw.Restart();
            for (long i = 0; i < iterations; i++)
                add(1, 2);

            sw.Stop();
            var delegateTime = sw.ElapsedMilliseconds;
            Console.WriteLine($"Delegate call (10M times): {delegateTime}ms");

            // Calculate overhead
            double overhead = (delegateTime - directTime) / (double)directTime * 100;
            Console.WriteLine($"\nDelegate overhead: {overhead:F2}%");
            Console.WriteLine("✓ Negligible performance difference - use delegates freely!");
        }

        // Helper methods
        private static int Add(int a, int b) => a + b;
        private static int Subtract(int a, int b) => a - b;

        private static void LogToConsole(string msg) => Console.WriteLine($"[Console] {msg}");
        private static void LogToDebug(string msg) => Console.WriteLine($"[Debug] {msg}");
        private static void LogToFile(string msg) => Console.WriteLine($"[File] {msg}");

        // Higher-order function implementations
        private static List<T> Filter<T>(T[] items, Predicate<T> predicate)
        {
            var result = new List<T>();
            foreach (var item in items)
                if (predicate(item))
                    result.Add(item);
            return result;
        }

        private static List<TResult> Map<T, TResult>(T[] items, Func<T, TResult> transformer)
        {
            var result = new List<TResult>();
            foreach (var item in items)
                result.Add(transformer(item));
            return result;
        }

        private static TAccumulate Reduce<T, TAccumulate>(
            T[] items,
            Func<TAccumulate, T, TAccumulate> accumulator,
            TAccumulate initial)
        {
            TAccumulate result = initial;
            foreach (var item in items)
                result = accumulator(result, item);
            return result;
        }

        private static void Sort<T>(List<T> items, Comparison<T> comparison)
        {
            items.Sort(comparison);
        }
    }

    /// <summary>
    /// Data processor demonstrating callback pattern
    /// </summary>
    public class DataProcessor
    {
        public delegate void ProcessCompleteDelegate(int itemsProcessed);
        public ProcessCompleteDelegate OnProcessComplete;

        public void ProcessData(int[] data)
        {
            Console.WriteLine("  Processing data...");
            System.Threading.Thread.Sleep(100);  // Simulate work

            // Notify subscribers
            OnProcessComplete?.Invoke(data.Length);
        }
    }

    /// <summary>
    /// Subject for observer pattern
    /// </summary>
    public class Subject
    {
        private string name;
        private List<Action<string>> observers = new();

        public Subject(string name) => this.name = name;

        public void Subscribe(Action<string> observer)
        {
            observers.Add(observer);
            Console.WriteLine($"  {name}: Observer subscribed (total: {observers.Count})");
        }

        public void Unsubscribe(Action<string> observer)
        {
            observers.Remove(observer);
            Console.WriteLine($"  {name}: Observer unsubscribed (remaining: {observers.Count})");
        }

        public void Notify(string message)
        {
            Console.WriteLine($"  {name}: Notifying {observers.Count} observer(s)...");
            foreach (var observer in observers)
                observer?.Invoke(message);
        }
    }

    /// <summary>
    /// Observer for observer pattern
    /// </summary>
    public class Observer
    {
        private string name;

        public Observer(string name) => this.name = name;

        public void Update(string message)
        {
            Console.WriteLine($"  {name} received: \"{message}\"");
        }
    }
}
