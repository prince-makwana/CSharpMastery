using GreatestCommonDivisor = CSharpMastery.GreatestCommonDivisor;
using UnionFind = CSharpMastery.UnionFind;
using SegmentTree = CSharpMastery.SegmentTree;
using FenwickTree = CSharpMastery.FenwickTree;
using FastExponentiation = CSharpMastery.FastExponentiation;
using PrimeSieve = CSharpMastery.PrimeSieve;
using MillerRabin = CSharpMastery.MillerRabin;
using KmpSearch = CSharpMastery.KmpSearch;
using LongestIncreasingSubsequence = CSharpMastery.LongestIncreasingSubsequence;
using BitmaskDp = CSharpMastery.BitmaskDp;
using GraphAlgorithms = CSharpMastery.GraphAlgorithms;
using FlowAlgorithms = CSharpMastery.FlowAlgorithms;
using SlidingWindow = CSharpMastery.SlidingWindow;
using FastInput = CSharpMastery.FastInput;

Check(6L, GreatestCommonDivisor.Demo.Calculate(-54, 24));
Check(2_147_483_648L, GreatestCommonDivisor.Demo.Calculate(int.MinValue, 0));

var sets = new UnionFind.Demo.DisjointSet(4);
Check(true, sets.Union(0, 1));
Check(false, sets.Union(1, 0));
Check(false, sets.Find(0) == sets.Find(3));

var segments = new SegmentTree.Demo.RangeSums([2, 4, 6]);
Check(10L, segments.Sum(1, 3));
segments.Set(1, 5);
Check(11L, segments.Sum(1, 3));
Check(0L, segments.Sum(2, 2));

var fenwick = new FenwickTree.Demo.PrefixSums(3);
fenwick.Add(0, 3);
fenwick.Add(2, 5);
Check(3L, fenwick.Sum(1));
Check(8L, fenwick.Sum(3));

Check(24L, FastExponentiation.Demo.PowerMod(2, 10, 1000));
Check(0L, FastExponentiation.Demo.PowerMod(2, 0, 1));
Check("2,3,5,7", string.Join(",", PrimeSieve.Demo.PrimesUpTo(10)));
Check("", string.Join(",", PrimeSieve.Demo.PrimesUpTo(1)));
Check(true, MillerRabin.Demo.IsPrime(1_000_000_007));
Check(false, MillerRabin.Demo.IsPrime(341_550_071_728_321));
Check(false, MillerRabin.Demo.IsPrime(ulong.MaxValue));

Check("0,2", string.Join(",", KmpSearch.Demo.FindAll("ababa", "aba")));
Check("0,2", string.Join(",", KmpSearch.Demo.FindAllWithZ("ababa", "aba")));
Check("", string.Join(",", KmpSearch.Demo.FindAllWithZ("abc", "z")));
Check(3, LongestIncreasingSubsequence.Demo.Length([3, 1, 5, 2, 6, 4]));
Check(1, LongestIncreasingSubsequence.Demo.Length([2, 2, 2]));
Check(true, BitmaskDp.Demo.HasSubsetSum([3, 5, 6], 9));
Check(false, BitmaskDp.Demo.HasSubsetSum([3, 5, 6], 7));

List<(int To, int Weight)>[] graph = [[(1, 2), (2, 5)], [(2, 1)], []];
Check("0,1,2", string.Join(",", GraphAlgorithms.Demo.BreadthFirst(graph, 0)));
Check("0,1,2", string.Join(",", GraphAlgorithms.Demo.DepthFirst(graph, 0)));
Check(3L, GraphAlgorithms.Demo.Dijkstra(graph, 0)[2]);
Check("0,1,2", string.Join(",", GraphAlgorithms.Demo.TopologicalOrder(graph)));

int[,] capacity = { { 0, 3, 2, 0 }, { 0, 0, 1, 2 }, { 0, 0, 0, 3 }, { 0, 0, 0, 0 } };
Check(5L, FlowAlgorithms.Demo.MaxFlow(capacity, 0, 3));
Check(2, SlidingWindow.Demo.MinimumLength(7, [2, 3, 1, 2, 4, 3]));
Check(0, SlidingWindow.Demo.MinimumLength(10, [1, 2]));

using var input = new MemoryStream(System.Text.Encoding.ASCII.GetBytes(" -2147483648 2147483647\n"));
var scanner = new FastInput.Demo.IntegerScanner(input);
Check(int.MinValue, scanner.ReadInt());
Check(int.MaxValue, scanner.ReadInt());
try
{
    scanner.ReadInt();
    throw new Exception("Expected end of input.");
}
catch (EndOfStreamException) { }

Console.WriteLine("Algorithm checks passed.");

static void Check<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new Exception($"Expected {expected}, got {actual}.");
}