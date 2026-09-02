// 27_Async_Multithreading_CPTricks examples
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // 1. Async/await basic example
        var data = await FetchDataAsync();
        Console.WriteLine($"Fetched: {data}\n");

        // 2. Parallel tasks with Task.WhenAll
        var results = await RunParallelOperationsAsync();
        Console.WriteLine("Parallel results: " + string.Join(", ", results) + "\n");

        // 3. High‑performance Span<T> example
        Span<int> numbers = stackalloc int[5] { 1, 2, 3, 4, 5 };
        int sum = SumSpan(numbers);
        Console.WriteLine($"Sum via Span<int>: {sum}\n");

        // 4. ReadOnlySpan<T> and Memory<T>
        ReadOnlySpan<char> hello = "Hello, World!".AsSpan();
        Console.WriteLine($"ReadOnlySpan chars: {new string(hello)}\n");
        Memory<int> mem = new int[3];
        var spanFromMem = mem.Span;
        spanFromMem[0] = 10; spanFromMem[1] = 20; spanFromMem[2] = 30;
        Console.WriteLine($"Memory<int> values: {mem.Span[0]}, {mem.Span[1]}, {mem.Span[2]}\n");

        // 5. ref struct example (StackOnly)
        var pair = new IntPair(7, 9);
        Console.WriteLine($"IntPair via ref struct: ({pair.First}, {pair.Second})\n");

        // 6. in/out/ref parameters
        int value = 5;
        Increment(in value, out int incremented, ref value);
        Console.WriteLine($"Original: 5, Incremented (out): {incremented}, Modified (ref): {value}\n");
    }

    // Async method returning a simple string after delay
    static async Task<string> FetchDataAsync()
    {
        await Task.Delay(100);
        return "sample data";
    }

    // Run several independent async operations in parallel
    static async Task<int[]> RunParallelOperationsAsync()
    {
        var task1 = Task.Run(async () => { await Task.Delay(50); return 1; });
        var task2 = Task.Run(async () => { await Task.Delay(30); return 2; });
        var task3 = Task.Run(async () => { await Task.Delay(20); return 3; });
        await Task.WhenAll(task1, task2, task3);
        return new[] { task1.Result, task2.Result, task3.Result };
    }

    // Sum using Span<T>
    static int SumSpan(Span<int> span)
    {
        int total = 0;
        foreach (var i in span) total += i;
        return total;
    }

    // ref struct for stack‑only data
    ref struct IntPair
    {
        public int First { get; }
        public int Second { get; }
        public IntPair(int first, int second) => (First, Second) = (first, second);
    }

    // Demonstrate in, out, ref parameters
    static void Increment(in int input, out int output, ref int mutable)
    {
        output = input + 1; // cannot modify input because it's `in`
        mutable += 10;      // modifies the caller's variable
    }
}
