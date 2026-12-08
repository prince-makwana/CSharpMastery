namespace CSharpMastery.Events;

public static class Demo
{
    public static void Run()
    {
        var counter = new Counter();
        counter.Changed += value => Console.WriteLine($"Count: {value}");
        counter.Increment();
    }
    private sealed class Counter
    {
        public event Action<int>? Changed;
        private int count;
        public void Increment() => Changed?.Invoke(++count);
    }
}