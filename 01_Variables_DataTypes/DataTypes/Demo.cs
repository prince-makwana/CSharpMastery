namespace CSharpMastery.DataTypes;

public static class Demo
{
    public static void Run()
    {
        decimal price = 19.95m;
        int? discount = null;
        Console.WriteLine($"Total: {price - (discount ?? 0)}");
    }

}