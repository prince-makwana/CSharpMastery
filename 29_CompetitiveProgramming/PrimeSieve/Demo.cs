namespace CSharpMastery.PrimeSieve;

public static class Demo
{
    public static void Run() => Console.WriteLine(string.Join(", ", PrimesUpTo(30)));

    public static IEnumerable<int> PrimesUpTo(int limit)
    {
        if (limit < 2) yield break;
        bool[] composite = new bool[checked(limit + 1)];
        for (int prime = 2; prime <= limit / prime; prime++)
        {
            if (composite[prime]) continue;
            for (int multiple = prime * prime; multiple <= limit; multiple += prime)
                composite[multiple] = true;
        }
        for (int number = 2; number <= limit; number++)
            if (!composite[number]) yield return number;
    }
}