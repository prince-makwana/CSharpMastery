# 29_CompetitiveProgramming

Run with `dotnet run --project 29_CompetitiveProgramming\29_CompetitiveProgramming.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## FastInput
- `IntegerScanner` reads signed 32-bit, whitespace-delimited integers from a buffered byte stream without allocating one string per token.
- `ReadInt` throws `EndOfStreamException` when there is no next token, `FormatException` for non-integer input, and `OverflowException` for out-of-range values. Input must be ASCII digits, optional `-`, and whitespace.
- Example (the runnable demo):
```csharp
using var input = new MemoryStream(System.Text.Encoding.ASCII.GetBytes("3 10 20 30"));
var scanner = new IntegerScanner(input);
int count = scanner.ReadInt();
long sum = 0;
for (int index = 0; index < count; index++) sum += scanner.ReadInt();
Console.WriteLine(sum);
```

## Algorithms
- Learn complexity before optimizing: binary search takes logarithmic time on sorted data.
- Sort before Array.BinarySearch; a negative result encodes the insertion position as its bitwise complement.
- Example (the runnable demo):
```csharp
int[] values = [8, 2, 5];
Array.Sort(values);
int position = Array.BinarySearch(values, 5);
Console.WriteLine($"Found at {position}");
```

## GreatestCommonDivisor
- The Euclidean algorithm repeatedly replaces `(a, b)` with `(b, a % b)` until `b` is zero; its time is O(log min(|a|, |b|)) for nonzero inputs.
- `Calculate(-54, 24)` returns 6; `Calculate(0, 0)` returns 0 by convention. Inputs are widened before taking absolute values to support `int.MinValue`.

## UnionFind
- `DisjointSet.Find` returns a set representative; `Union` joins two sets and returns false if they were already connected.
- Path compression and union by size give amortized O(alpha(n)) operations. The demo joins 0-1-2 and checks that 0 and 2 are connected.

## SegmentTree
- `RangeSums` stores range sums in a tree: `Set(index, value)` and `Sum(start, end)` each take O(log n); construction takes O(n).
- Indices are zero-based, and the range `[start, end)` includes `start` but excludes `end`. After setting index 1 to 5, the sum of indices 1 and 2 is 11.

## FenwickTree
- `PrefixSums.Add(index, delta)` adjusts one zero-based element; `Sum(count)` sums the first `count` elements, with an exclusive endpoint.
- Both operations take O(log n), with O(n) storage. Adding 3 at index 0 and 5 at index 2 gives `Sum(3) == 8`.

## FastExponentiation
- Exponentiation by squaring uses the bits of a nonnegative exponent to calculate `value^exponent mod modulus` in O(log exponent) multiplications.
- `PowerMod(2, 10, 1000)` returns 24. `BigInteger` intermediate products prevent `long` multiplication overflow; the modulus must be positive.

## PrimeSieve
- The Sieve of Eratosthenes marks multiples from `prime * prime` and yields primes through an inclusive limit in O(n log log n) time and O(n) space.
- `PrimesUpTo(10)` produces 2, 3, 5, 7; limits below 2 yield no primes.

## MillerRabin
- Modular exponentiation and seven fixed witnesses test primality deterministically for all unsigned 64-bit inputs; `BigInteger` avoids overflow when squaring.
- `IsPrime(1_000_000_007)` is true; 0, 1, and composites return false. This is a primality test, not a prime generator.

## KmpSearch
- KMP builds a prefix table, then scans text without backing up the text index: O(text length + pattern length) time and O(pattern length) extra space.
- Z-search computes longest common prefixes in a combined sequence with a sentinel not present in the text; it also runs in O(text length + pattern length) time and space.
- Both `FindAll("ababa", "aba")` and `FindAllWithZ("ababa", "aba")` return positions 0 and 2, including overlapping matches; an empty pattern is rejected.

## LongestIncreasingSubsequence
- `Length` uses binary search on the smallest possible tail for each subsequence length. Time is O(n log n), space O(n).
- `Length([3, 1, 5, 2, 6, 4])` returns 3; equal elements do not extend a strictly increasing subsequence. It returns the length, not the subsequence itself.

## BitmaskDp
- `HasSubsetSum` stores each subset's sum using the sum of the mask with its lowest set bit removed, taking O(2^n) time and space.
- `HasSubsetSum([3, 5, 6], 9)` is true (3 + 6). The demo limits inputs to 20 elements; the empty subset sums to zero.

## HeapPriorityQueue
- `PriorityQueue<TElement, TPriority>` is a built-in heap: enqueue and dequeue take O(log n), and the default comparer dequeues the *lowest* priority first.
- The demo supplies a reversed comparer to dequeue `"high"` before `"low"`; equal priorities have no guaranteed stable order.

## GraphAlgorithms
- `BreadthFirst` visits vertices by increasing edge count, while `DepthFirst` follows each reachable branch; both take O(V + E).
- `Dijkstra` computes minimum costs for nonnegative edge weights in O((V + E) log V) using a priority queue; unreachable vertices remain `long.MaxValue`.
- `TopologicalOrder` returns a valid ordering for a directed acyclic graph (DAG) in O(V + E) and throws for cycles. The example graph has a shortest cost of 3 from vertex 0 to 2.

## FlowAlgorithms
- `MaxFlow` implements Edmonds-Karp: repeated BFS finds an augmenting path in the residual network until no path remains. Complexity is O(V E^2).
- Capacity is a nonnegative square adjacency matrix, with distinct source and sink. The four-vertex demo carries a maximum flow of 5.

## SlidingWindow
- For *positive* values, extend the right edge of a window and move the left edge forward while its sum reaches the target; each index moves at most once, so time is O(n).
- `MinimumLength(7, [2, 3, 1, 2, 4, 3])` returns 2 (4 + 3); it returns 0 if no window qualifies. Zero or negative values invalidate this particular shrinking rule.

