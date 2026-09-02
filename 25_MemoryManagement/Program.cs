// 25_MemoryManagement examples
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // Show GC generation of current object
        var obj = new object();
        int gen = System.GC.GetGeneration(obj);
        Console.WriteLine($"Object is in generation {gen}");

        // Using declaration with IDisposable
        using var resource = new ManagedResource();
        resource.Use();

        // Explicit using block
        using (var another = new ManagedResource())
        {
            another.Use();
        }

        // Async disposable
        await using var asyncRes = new AsyncManagedResource();
        await asyncRes.UseAsync();
    }
}

class ManagedResource : IDisposable
{
    public void Use() => Console.WriteLine("ManagedResource in use");
    public void Dispose() => Console.WriteLine("ManagedResource disposed");
}

class AsyncManagedResource : IAsyncDisposable
{
    public async Task UseAsync()
    {
        Console.WriteLine("AsyncManagedResource in use");
        await Task.Delay(100);
    }
    public async ValueTask DisposeAsync()
    {
        Console.WriteLine("AsyncManagedResource disposed");
        await Task.Yield();
    }
}
