namespace CSharpMastery.Delegates;

public static class Demo
{
    public static void Run()
    {
        Transformer twice = value => value * 2;
        Console.WriteLine(twice(7));
    }
    private delegate int Transformer(int value);
}