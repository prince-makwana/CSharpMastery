namespace CSharpMastery.AsyncTasks;

public static class Demo
{
    public static async Task Run()
    {
        int result = await ComputeAsync();
        Console.WriteLine(result);
    }
    private static async Task<int> ComputeAsync()
    {
        await Task.Delay(10);
        return 42;
    }
}