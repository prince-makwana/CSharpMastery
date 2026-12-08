namespace CSharpMastery.ConcurrentTasks;

public static class Demo
{
    public static async Task Run()
    {
        Task<int> first = LoadAsync(10, 10);
        Task<int> second = LoadAsync(20, 20);
        int[] results = await Task.WhenAll(first, second);
        Console.WriteLine($"Total: {results.Sum()}");
    }

    private static async Task<int> LoadAsync(int value, int delayMilliseconds)
    {
        await Task.Delay(delayMilliseconds);
        return value;
    }
}