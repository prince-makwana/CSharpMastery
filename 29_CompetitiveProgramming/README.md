# Competitive Programming Module

This module provides a collection of classic competitive‑programming algorithms and data structures implemented in C#. Each topic includes:

- A concise **theoretical overview** with time‑complexity analysis.
- A **runnable demo** in `Program.cs` demonstrating typical usage patterns.
- **Interview tips** covering common pitfalls and optimisation tricks.

## Topics Covered (planned)

| # | Topic | Key Concepts |
|---|-------|--------------|
| 1 | Greatest Common Divisor (GCD) | Euclidean algorithm, recursion vs iteration |
| 2 | Binary Search | Lower/upper bound, generic implementation |
| 3 | Union‑Find (Disjoint Set Union) | Path compression, union by rank |
| 4 | Segment Tree | Range queries, lazy propagation |
| 5 | Fenwick Tree (Binary Indexed Tree) | Prefix sums, point updates |
| 6 | Fast Exponentiation | Modular power, O(log n) exponentiation |
| 7 | Sieve of Eratosthenes | Prime generation, O(n log log n) |
| 8 | Miller‑Rabin Primality Test | Probabilistic primality, big integers |
| 9 | KMP / Z‑algorithm | Pattern matching, O(n + m) |
|10 | Longest Increasing Subsequence (LIS) | Patience sorting, O(n log n) |
|11 | DP on Bit‑Masks | Subset DP, travelling‑salesman style |
|12 | Heap / Priority Queue | Custom comparer, min‑max heap |
|13 | Graph Algorithms | Dijkstra, BFS, DFS, topological sort |
|14 | Flow Algorithms | Edmonds‑Karp, Dinic (optional) |
|15 | Sliding Window Techniques | Two‑pointer, variable‑size windows |

# Detailed Explanations and Sample Code

Below each algorithm is described in plain language together with simple C# code that can be run from `Program.cs`.

---

### 1️⃣ Greatest Common Divisor (GCD)
**What it does:** Finds the biggest number that divides two numbers without leaving a remainder. Think of it as the biggest “shared building block” of both numbers.

**How it works (layman):** Repeatedly replace the larger number with the remainder when you divide it by the smaller one. When the remainder becomes zero, the smaller number is the GCD.

```csharp
static int Gcd(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return Math.Abs(a);
}
```
*Interview tip:* Mention the Euclidean algorithm and its O(log min(a,b)) time.

---

### 2️⃣ Binary Search
**What it does:** Quickly finds an item in a **sorted** list by repeatedly cutting the search interval in half.

**How it works:** Look at the middle element. If it’s the target you’re done. If the target is smaller, ignore the right half; if larger, ignore the left half. Keep doing this until you find it or run out of elements.

```csharp
static int BinarySearch(int[] arr, int target)
{
    int left = 0, right = arr.Length - 1;
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        if (arr[mid] == target) return mid;
        if (arr[mid] < target) left = mid + 1;
        else right = mid - 1;
    }
    return -1; // not found
}
```
*Interview tip:* Emphasize O(log n) time and O(1) space.

---

### 3️⃣ Union‑Find (Disjoint Set Union)
**What it does:** Keeps track of which items belong to the same group, allowing you to merge groups and check if two items are in the same group.

**How it works:** Each item points to a “parent”. The root of a tree is the representative of the group. *Path compression* flattens the tree during look‑ups, and *union by rank* keeps trees shallow.

```csharp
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
        if (parent[x] != x) parent[x] = Find(parent[x]); // path compression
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
```
*Interview tip:* Discuss amortized almost‑O(1) operations.

---

### 4️⃣ Segment Tree
**What it does:** Answers range queries (e.g., sum, min, max) and updates single elements in **log n** time.

**How it works:** Build a binary tree where each leaf stores an array value and each internal node stores the combined result of its children. Queries walk up and down the tree, touching only O(log n) nodes.

```csharp
class SegmentTree
{
    private int[] tree; private int n;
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
        while (idx > 1) { idx >>= 1; tree[idx] = tree[idx << 1] + tree[idx << 1 | 1]; }
    }
}
```
*Interview tip:* Mention lazy propagation for range updates.

---

### 5️⃣ Fenwick Tree (Binary Indexed Tree)
**What it does:** Another way to get prefix sums and point updates in O(log n).

**How it works:** Each index stores the sum of a specific range of elements. By moving “up” using the lowest‑set bit, you can accumulate sums quickly.

```csharp
class FenwickTree
{
    private readonly int[] bit; private readonly int n;
    public FenwickTree(int size) { n = size; bit = new int[n + 1]; }
    public void Update(int idx, int delta)
    {
        for (int i = idx; i <= n; i += i & -i) bit[i] += delta;
    }
    public int Query(int idx)
    {
        int sum = 0;
        for (int i = idx; i > 0; i -= i & -i) sum += bit[i];
        return sum;
    }
}
```
*Interview tip:* Explain 1‑based indexing and O(log n) both ops.

---

### 6️⃣ Fast Exponentiation (Binary Power)
**What it does:** Computes `base^exp` much faster than multiplying repeatedly.

**How it works:** Write the exponent in binary. For each bit, square the base; if the bit is 1, multiply the result by that base.

```csharp
static long FastPower(long b, long e)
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
```
*Interview tip:* O(log e) time, useful for modular arithmetic.

---

### 7️⃣ Sieve of Eratosthenes
**What it does:** Generates all prime numbers up to a given limit.

**How it works:** Start with a list of all numbers. Repeatedly mark the multiples of each prime starting from 2. The numbers that stay unmarked are primes.

```csharp
static List<int> Sieve(int n)
{
    bool[] isPrime = new bool[n + 1];
    for (int i = 2; i <= n; i++) isPrime[i] = true;
    for (int p = 2; p * p <= n; p++)
        if (isPrime[p])
            for (int i = p * p; i <= n; i += p) isPrime[i] = false;
    var primes = new List<int>();
    for (int i = 2; i <= n; i++) if (isPrime[i]) primes.Add(i);
    return primes;
}
```
*Interview tip:* O(n log log n) time, O(n) space.

---

### 8️⃣ Miller‑Rabin Primality Test
**What it does:** Quickly tells if a large number is *probably* prime.

**How it works (layman):** It writes `n‑1` as `d × 2^s`. Then it picks random bases and checks a mathematical condition that all primes satisfy. If any base fails, `n` is composite. Repeating reduces error probability.

```csharp
static bool IsProbablePrime(long n, int k = 5)
{
    if (n < 2) return false;
    long[] small = {2,3,5,7,11,13,17,19,23,29,31,37};
    foreach (var p in small) if (n % p == 0) return n == p;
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
        return false; // definitely composite
    }
    return true; // probably prime
}
static long ModMul(long a, long b, long mod) => (BigInteger.Multiply(a,b) % mod).LongValue();
static long ModPow(long b, long e, long mod) => (long)BigInteger.ModPow(b, e, mod);
```
*Interview tip:* Mention error probability (1/4^k) and suitability for 64‑bit numbers.

---

### 9️⃣ KMP / Z‑algorithm (Pattern Matching)
**What it does:** Finds all occurrences of a pattern in a text in linear time.

**How it works:** Pre‑process the pattern to know how far you can jump when a mismatch occurs, so you never re‑examine a character.

```csharp
static List<int> KmpSearch(string text, string pat)
{
    var lps = BuildLps(pat);
    var res = new List<int>();
    int i = 0, j = 0;
    while (i < text.Length)
    {
        if (text[i] == pat[j])
        {
            i++; j++;
            if (j == pat.Length) { res.Add(i - j); j = lps[j - 1]; }
        }
        else
        {
            if (j != 0) j = lps[j - 1]; else i++;
        }
    }
    return res;
}
static int[] BuildLps(string p)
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
```
*Interview tip:* Explain O(n+m) time and space.

---

### 🔟 Longest Increasing Subsequence (LIS)
**What it does:** Finds the longest strictly increasing subsequence in an array.

**How it works (patience sorting):** Maintain an array `tails` where `tails[i]` is the smallest possible tail of an increasing subsequence of length `i+1`. For each number, binary‑search its position in `tails` and replace.

```csharp
static List<int> LongestIncreasingSubsequence(int[] a)
{
    var tails = new List<int>();
    foreach (var x in a)
    {
        int i = tails.BinarySearch(x);
        if (i < 0) i = ~i;
        if (i == tails.Count) tails.Add(x); else tails[i] = x;
    }
    return tails; // length = tails.Count
}
```
*Interview tip:* O(n log n) time, O(n) space.

---

### 1️⃣1️⃣ DP on Bit‑Masks (Subset DP)
**What it does:** Solves problems where the state can be represented by a set of items (bits). Example: subset‑sum, travelling‑salesman.

**How it works (layman):** Iterate over all possible subsets (0 … 2ⁿ‑1). For each subset, compute a value based on previously computed smaller subsets.

```csharp
static bool SubsetSumBitmask(int[] arr, int target)
{
    int n = arr.Length;
    for (int mask = 0; mask < (1 << n); mask++)
    {
        int sum = 0;
        for (int i = 0; i < n; i++)
            if ((mask & (1 << i)) != 0) sum += arr[i];
        if (sum == target) return true;
    }
    return false;
}
```
*Interview tip:* Mention O(n 2ⁿ) time, useful for n ≤ 20.

---

### 1️⃣2️⃣ Heap / Priority Queue (Min‑Heap)
**What it does:** Keeps the smallest element at the top, allowing fast extraction of the minimum.

**How it works:** Store elements in an array that mimics a binary tree. When you insert, bubble the new element up; when you remove, replace the root with the last element and bubble it down.

```csharp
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
        data[0] = data[data.Count - 1];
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
```
*Interview tip:* O(log n) for both push and pop; can be used for Dijkstra, A*.

---

### 1️⃣3️⃣ Graph Algorithms (Brief Overview)
- **Dijkstra:** Shortest‑path from a source to all nodes with non‑negative edges using a min‑heap.
- **BFS / DFS:** Traversal techniques; BFS gives shortest‑path in unweighted graphs, DFS is useful for connectivity, topological order.
- **Topological Sort:** Ordering of DAG vertices such that every directed edge u→v appears before v.

*Interview tip:* Mention O(V + E) for BFS/DFS, O((V + E) log V) for Dijkstra with a heap.

---

### 1️⃣4️⃣ Flow Algorithms (Brief Overview)
- **Edmonds‑Karp:** Implements Ford‑Fulkerson using BFS to find shortest augmenting paths. Runs in O(V E²).
- **Dinic:** Uses level graph and blocking flow, O(V² E) worst‑case, faster in practice.

*Interview tip:* Explain max‑flow min‑cut theorem.

---

### 1️⃣5️⃣ Sliding Window Techniques
**What it does:** Efficiently solve problems on subarrays or substrings by moving a “window” over the data, expanding or shrinking it as needed.

**Typical pattern:** Maintain two pointers `left` and `right`. Expand `right` to include new elements, and shrink `left` to keep constraints satisfied.

```csharp
int MinSubArrayLen(int sum, int[] nums)
{
    int left = 0, total = 0, best = int.MaxValue;
    for (int right = 0; right < nums.Length; right++)
    {
        total += nums[right];
        while (total >= sum)
        {
            best = Math.Min(best, right - left + 1);
            total -= nums[left++];
        }
    }
    return best == int.MaxValue ? 0 : best;
}
```
*Interview tip:* Emphasize O(n) time, O(1) space.

---

Feel free to add more topics or extend the demos in `Program.cs`. Each snippet can be copied directly into the project and run to see the algorithm in action.

The module will follow the same structure as existing projects:
- `README.md` – documentation (this file).
- `Program.cs` – static demo methods.
- `<project>.csproj` – simple console app targeting .NET 10.

Feel free to adjust the topic list or add additional algorithms.
