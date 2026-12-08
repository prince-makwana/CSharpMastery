namespace CSharpMastery.HeapPriorityQueue;

public static class Demo
{
    public static void Run()
    {
        var maxHeap = new PriorityQueue<string, int>(Comparer<int>.Create((left, right) => right.CompareTo(left)));
        maxHeap.Enqueue("low", 1);
        maxHeap.Enqueue("high", 10);
        Console.WriteLine($"Highest priority: {maxHeap.Dequeue()}");
    }
}