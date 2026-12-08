namespace CSharpMastery.Conversions;

public static class Demo
{
    public static void Run()
    {
        int count = 42;
        long wider = count;
        double fractional = 3.75;
        int truncated = (int)fractional;
        bool parsed = int.TryParse("123", out int number);
        Console.WriteLine($"Widened: {wider}, truncated: {truncated}, parsed: {parsed} ({number})");
    }
}