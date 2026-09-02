using System;
using System.Collections.Generic;

namespace CompetitiveAlgorithms.SegmentTree
{
    public class SegmentTree
    {
        private readonly int[] tree;
        private readonly int n;
        public SegmentTree(int[] data)
        {
            n = data.Length;
            tree = new int[2 * n];
            for (int i = 0; i < n; i++)
                tree[n + i] = data[i];
            for (int i = n - 1; i > 0; --i)
                tree[i] = tree[i << 1] + tree[i << 1 | 1];
        }
        public int Query(int l, int r)
        {
            l += n; r += n;
            int sum = 0;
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
            idx += n;
            tree[idx] = val;
            while (idx > 1)
            {
                idx >>= 1;
                tree[idx] = tree[idx << 1] + tree[idx << 1 | 1];
            }
        }
    }
}
