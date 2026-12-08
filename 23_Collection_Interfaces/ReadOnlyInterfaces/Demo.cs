namespace CSharpMastery.ReadOnlyInterfaces;

public static class Demo
{
    public static void Run()
    {
        var source = new List<int> { 1 };
        IReadOnlyList<int> view = source;
        source.Add(2);
        Console.WriteLine(view.Count);
    }

}