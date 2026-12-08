namespace CSharpMastery.Queues;

public static class Demo
{
    public static void Run()
    {
        var work = new Queue<string>();
        work.Enqueue("first");
        work.Enqueue("second");
        while (work.TryDequeue(out string? item))
            Console.WriteLine(item);
    }

}