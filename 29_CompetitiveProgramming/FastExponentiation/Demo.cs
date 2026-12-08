using System.Numerics;

namespace CSharpMastery.FastExponentiation;

public static class Demo
{
    public static void Run() => Console.WriteLine($"2^10 mod 1000 = {PowerMod(2, 10, 1000)}");

    public static long PowerMod(long value, long exponent, long modulus)
    {
        if (exponent < 0 || modulus <= 0) throw new ArgumentOutOfRangeException(nameof(exponent));
        BigInteger result = 1;
        BigInteger factor = ((BigInteger)value % modulus + modulus) % modulus;
        while (exponent > 0)
        {
            if ((exponent & 1) != 0) result = result * factor % modulus;
            factor = factor * factor % modulus;
            exponent >>= 1;
        }
        return (long)(result % modulus);
    }
}