namespace CSharpMastery.Constraints;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(Max(4, 9));
    }

    private static T Max<T>(T left, T right) where T : IComparable<T>
        => left.CompareTo(right) >= 0 ? left : right;
}