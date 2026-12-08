using System.Numerics;

namespace CSharpMastery.MillerRabin;

public static class Demo
{
    public static void Run() => Console.WriteLine($"1,000,000,007 is prime: {IsPrime(1_000_000_007)}");

    public static bool IsPrime(ulong value)
    {
        if (value < 2) return false;
        ulong oddPart = value - 1;
        int shifts = 0;
        while ((oddPart & 1) == 0)
        {
            oddPart >>= 1;
            shifts++;
        }

        ulong[] witnesses = [2, 325, 9375, 28178, 450775, 9780504, 1795265022];
        foreach (ulong witness in witnesses)
        {
            if (witness % value == 0) continue;
            BigInteger current = BigInteger.ModPow(witness, oddPart, value);
            if (current == 1 || current == value - 1) continue;
            bool passed = false;
            for (int index = 1; index < shifts; index++)
            {
                current = current * current % value;
                if (current == value - 1)
                {
                    passed = true;
                    break;
                }
            }
            if (!passed) return false;
        }
        return true;
    }
}