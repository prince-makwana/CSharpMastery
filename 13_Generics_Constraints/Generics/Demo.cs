namespace CSharpMastery.Generics;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(Echo(42));
        Console.WriteLine(Echo("text"));
    }
    private static T Echo<T>(T value) => value;
}