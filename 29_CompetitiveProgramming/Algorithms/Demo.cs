namespace CSharpMastery.Algorithms;

public static class Demo
{
    public static void Run()
    {
        int[] values = [8, 2, 5];
        Array.Sort(values);
        int position = Array.BinarySearch(values, 5);
        Console.WriteLine($"Found at {position}");
    }

}