namespace CSharpMastery.Streams;

public static class Demo
{
    public static void Run()
    {
        using var stream = new MemoryStream();
        using (var writer = new StreamWriter(stream, leaveOpen: true))
        {
            writer.Write("stream text");
        }
        stream.Position = 0;
        using var reader = new StreamReader(stream);
        Console.WriteLine(reader.ReadToEnd());
    }

}