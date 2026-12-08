namespace CSharpMastery.PriorityQueues;

public static class Demo
{
    public static void Run()
    {
        var tasks = new PriorityQueue<string, int>();
        tasks.Enqueue("later", 10);
        tasks.Enqueue("urgent", 1);
        Console.WriteLine(tasks.Dequeue());
    }

}