namespace CSharpMastery.Disposal;

public static class Demo
{
    public static void Run()
    {
        using var stream = new MemoryStream();
        stream.WriteByte(42);
        Console.WriteLine(stream.Length);
    }

}