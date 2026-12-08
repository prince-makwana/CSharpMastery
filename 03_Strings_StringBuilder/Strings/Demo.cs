namespace CSharpMastery.Strings;

public static class Demo
{
    public static void Run()
    {
        string input = "  C#,.NET  ";
        string[] words = input.Trim().Split(",");
        Console.WriteLine(string.Join(" | ", words));
    }

}