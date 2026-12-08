namespace CSharpMastery.LogicalPatterns;

public static class Demo
{
    public static void Run()
    {
        int score = 82;
        bool passing = score is >= 60 and <= 100;
        bool outsideRange = score is < 0 or > 100;
        bool notPerfect = score is not 100;
        Console.WriteLine($"Passing: {passing}, invalid: {outsideRange}, not perfect: {notPerfect}");
    }
}