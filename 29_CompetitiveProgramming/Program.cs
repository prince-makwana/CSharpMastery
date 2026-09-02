using System;
using System.Collections.Generic;
using System.Numerics;
using CompetitiveAlgorithms;

namespace CompetitiveProgramming
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"GCD of 48 and 18: {Algorithms.Gcd(48,18)}");
            Console.WriteLine($"Binary Search for 7 in [1,3,5,7,9]: {Algorithms.BinarySearch(new int[]{1,3,5,7,9},7)}");
            var uf = new UnionFind(5);
            uf.Union(0,1);
            uf.Union(2,3);
            Console.WriteLine($"UnionFind find 0: {uf.Find(0)}, find 1: {uf.Find(1)}");
            var seg = new SegmentTree(new int[]{1,2,3,4,5});
            Console.WriteLine($"Segment tree sum[1,3]: {seg.Query(1,3)}");
            var bit = new FenwickTree(5);
            bit.Update(1,5);
            bit.Update(2,3);
            bit.Update(3,7);
            Console.WriteLine($"Fenwick prefix sum up to 3: {bit.Query(3)}");
            Console.WriteLine($"Fast exponentiation 2^10: {Algorithms.FastPower(2,10)}");
            var primes = Algorithms.Sieve(30);
            Console.WriteLine($"Primes up to 30: {string.Join(", ", primes)}");
            Console.WriteLine($"MillerRabin 17 is prime? {Algorithms.IsProbablePrime(17)}");
            var kmp = Algorithms.KmpSearch("ababcababa", "ababa");
            Console.WriteLine($"KMP matches at: {string.Join(", ", kmp)}");
            var lis = Algorithms.LongestIncreasingSubsequence(new int[]{10,9,2,5,3,7,101,18});
            Console.WriteLine($"LIS length: {lis.Count}");
            Console.WriteLine($"Subset sum 5 exists? {Algorithms.SubsetSumBitmask(new int[]{1,2,3},5)}");
            var heap = new MinHeap();
            heap.Push(5);
            heap.Push(2);
            heap.Push(8);
            Console.WriteLine($"Heap pop smallest: {heap.Pop()}");
        }
    }

    // Supporting data structures retained from original implementation
    class UnionFind
    {
        private int[] parent;
        private int[] rank;
        public UnionFind(int size)
        {
            parent = new int[size];
            rank = new int[size];
            for (int i = 0; i < size; i++) parent[i] = i;
        }
        public int Find(int x)
        {
            if (parent[x] != x) parent[x] = Find(parent[x]);
            return parent[x];
        }
        public void Union(int x, int y)
        {
            int rx = Find(x), ry = Find(y);
            if (rx == ry) return;
            if (rank[rx] < rank[ry]) parent[rx] = ry;
            else if (rank[rx] > rank[ry]) parent[ry] = rx;
            else { parent[ry] = rx; rank[rx]++; }
        }
    }

    class SegmentTree
    {
        private int[] tree;
        private int n;
        public SegmentTree(int[] data)
        {
            n = data.Length;
            tree = new int[2 * n];
            for (int i = 0; i < n; i++) tree[n + i] = data[i];
            for (int i = n - 1; i > 0; --i) tree[i] = tree[i << 1] + tree[i << 1 | 1];
        }
        public int Query(int l, int r)
        {
            l += n; r += n; int sum = 0;
            while (l <= r)
            {
                if ((l & 1) == 1) sum += tree[l++];
                if ((r & 1) == 0) sum += tree[r--];
                l >>= 1; r >>= 1;
            }
            return sum;
        }
        public void Update(int idx, int val)
        {
            idx += n; tree[idx] = val;
            while (idx > 1)
            {
                idx >>= 1;
                tree[idx] = tree[idx << 1] + tree[idx << 1 | 1];
            }
        }
    }

    class FenwickTree
    {
        private int[] bit;
        private int n;
        public FenwickTree(int size)
        {
            n = size;
            bit = new int[n + 1];
        }
        public void Update(int i, int delta)
        {
            for (int x = i; x <= n; x += x & -x) bit[x] += delta;
        }
        public int Query(int i)
        {
            int sum = 0;
            for (int x = i; x > 0; x -= x & -x) sum += bit[x];
            return sum;
        }
    }

    class MinHeap
    {
        private List<int> data = new List<int>();
        public void Push(int v)
        {
            data.Add(v);
            int i = data.Count - 1;
            while (i > 0 && data[(i - 1) / 2] > data[i])
            {
                (data[i], data[(i - 1) / 2]) = (data[(i - 1) / 2], data[i]);
                i = (i - 1) / 2;
            }
        }
        public int Pop()
        {
            if (data.Count == 0) throw new InvalidOperationException("empty");
            int root = data[0];
            int last = data[data.Count - 1];
            data[0] = last;
            data.RemoveAt(data.Count - 1);
            int i = 0;
            while (true)
            {
                int left = 2 * i + 1, right = 2 * i + 2, smallest = i;
                if (left < data.Count && data[left] < data[smallest]) smallest = left;
                if (right < data.Count && data[right] < data[smallest]) smallest = right;
                if (smallest == i) break;
                (data[i], data[smallest]) = (data[smallest], data[i]);
                i = smallest;
            }
            return root;
        }
    }
}
