namespace CSharpMastery.Stacks;

public static class Demo
{
    public static void Run()
    {
        var history = new Stack<string>();
        history.Push("first");
        history.Push("second");
        if (history.TryPop(out string? latest))
            Console.WriteLine(latest);
    }

}