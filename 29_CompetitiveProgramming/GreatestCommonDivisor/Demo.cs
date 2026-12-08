namespace CSharpMastery.GreatestCommonDivisor;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"GCD(-54, 24) = {Calculate(-54, 24)}");
    }

    public static long Calculate(int left, int right)
    {
        long first = Math.Abs((long)left);
        long second = Math.Abs((long)right);
        while (second != 0)
        {
            (first, second) = (second, first % second);
        }

        return first;
    }
}