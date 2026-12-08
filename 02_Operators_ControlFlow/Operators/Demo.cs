namespace CSharpMastery.Operators;

public static class Demo
{
    public static void Run()
    {
        int total = 7;
        Console.WriteLine(
            $"Quotient: {total / 2}, remainder: {total % 2}, eligible: {total > 5 && total < 10}");
    }

}