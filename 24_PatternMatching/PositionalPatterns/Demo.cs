namespace CSharpMastery.PositionalPatterns;

public static class Demo
{
    public static void Run()
    {
        var point = new Point(5, 10);
        string quadrant = point switch
        {
            (> 0, > 0) => "Quadrant I",
            (< 0, > 0) => "Quadrant II",
            (< 0, < 0) => "Quadrant III",
            (> 0, < 0) => "Quadrant IV",
            _ => "On an axis"
        };
        Console.WriteLine(quadrant);
    }

    private sealed record Point(int X, int Y);
}