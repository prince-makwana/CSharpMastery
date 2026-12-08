namespace CSharpMastery.NullableReferences;

public static class Demo
{
    public static void Run()
    {
        string? optional = FindName(0);
        string label = optional ?? "Unknown";
        Console.WriteLine($"{label}: {optional?.Length ?? 0} characters");
    }

    private static string? FindName(int identifier) => identifier > 0 ? "Ada" : null;
}