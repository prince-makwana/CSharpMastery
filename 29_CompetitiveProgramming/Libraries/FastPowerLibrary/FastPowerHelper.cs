using System;

namespace CompetitiveAlgorithms.FastPower
{
    public static class FastPowerHelper
    {
        public static long FastPower(long b, long e)
        {
            long res = 1;
            while (e > 0)
            {
                if ((e & 1) == 1) res *= b;
                b *= b;
                e >>= 1;
            }
            return res;
        }
    }
}
