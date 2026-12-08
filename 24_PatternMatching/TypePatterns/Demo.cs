namespace CSharpMastery.TypePatterns;

public static class Demo
{
    public static void Run()
    {
        object input = "hello";
        string result = input switch
        {
            string text => $"Length {text.Length}",
            int number => $"Number {number}",
            _ => "Unknown"
        };
        Console.WriteLine(result);
    }
}