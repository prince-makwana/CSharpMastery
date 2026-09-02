using System;
using System.Collections.Generic;
using System.Numerics;

namespace CompetitiveAlgorithms
{
    public static class Algorithms
    {
        public static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return Math.Abs(a);
        }

        public static int BinarySearch(int[] arr, int target)
        {
            int l = 0, r = arr.Length - 1;
            while (l <= r)
            {
                int m = l + (r - l) / 2;
                if (arr[m] == target) return m;
                if (arr[m] < target) l = m + 1; else r = m - 1;
            }
            return -1;
        }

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

        public static List<int> Sieve(int limit)
        {
            bool[] isPrime = new bool[limit + 1];
            for (int i = 2; i <= limit; i++) isPrime[i] = true;
            for (int p = 2; p * p <= limit; p++)
                if (isPrime[p])
                    for (int i = p * p; i <= limit; i += p)
                        isPrime[i] = false;
            var primes = new List<int>();
            for (int i = 2; i <= limit; i++) if (isPrime[i]) primes.Add(i);
            return primes;
        }

        public static bool IsProbablePrime(long n, int k = 5)
        {
            if (n < 2) return false;
            long[] small = { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37 };
            foreach (var p in small)
                if (n % p == 0) return n == p;
            long d = n - 1; int s = 0;
            while ((d & 1) == 0) { d >>= 1; s++; }
            var rnd = new Random();
            for (int i = 0; i < k; i++)
            {
                long a = 2 + (long)(rnd.NextDouble() * (n - 3));
                long x = ModPow(a, d, n);
                if (x == 1 || x == n - 1) continue;
                bool cont = false;
                for (int r = 1; r < s; r++)
                {
                    x = ModMul(x, x, n);
                    if (x == n - 1) { cont = true; break; }
                }
                if (cont) continue;
                return false;
            }
            return true;
        }

        private static long ModMul(long a, long b, long mod) => (long)(new BigInteger(a) * b % mod);
        private static long ModPow(long b, long e, long mod) => (long)BigInteger.ModPow(b, e, mod);

        public static List<int> KmpSearch(string text, string pat)
        {
            var lps = BuildLps(pat);
            var res = new List<int>();
            int i = 0, j = 0;
            while (i < text.Length)
            {
                if (text[i] == pat[j])
                {
                    i++; j++;
                    if (j == pat.Length)
                    {
                        res.Add(i - j);
                        j = lps[j - 1];
                    }
                }
                else
                {
                    if (j != 0) j = lps[j - 1]; else i++;
                }
            }
            return res;
        }

        private static int[] BuildLps(string p)
        {
            int[] lps = new int[p.Length];
            int len = 0, i = 1;
            while (i < p.Length)
            {
                if (p[i] == p[len]) lps[i++] = ++len;
                else if (len != 0) len = lps[len - 1];
                else lps[i++] = 0;
            }
            return lps;
        }

        public static List<int> LongestIncreasingSubsequence(int[] a)
        {
            var tails = new List<int>();
            foreach (var x in a)
            {
                int idx = tails.BinarySearch(x);
                if (idx < 0) idx = ~idx;
                if (idx == tails.Count) tails.Add(x); else tails[idx] = x;
            }
            return tails;
        }

        public static bool SubsetSumBitmask(int[] arr, int target)
        {
            int n = arr.Length;
            int total = 1 << n;
            for (int mask = 0; mask < total; mask++)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                    if ((mask & (1 << i)) != 0) sum += arr[i];
                if (sum == target) return true;
            }
            return false;
        }
    }
}
