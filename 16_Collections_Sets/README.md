# 16_Collections_Sets

Run with `dotnet run --project 16_Collections_Sets\16_Collections_Sets.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## HashSets
- HashSet<T> keeps unique elements and provides fast average membership checks.
- Choose a suitable equality comparer; UnionWith, IntersectWith, and ExceptWith modify the set in place.
- Example (the runnable demo):
```csharp
var tags = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "C#", "c#", "SQL" }; Console.WriteLine($"Count: {tags.Count}, has c#: {tags.Contains("c#")}");
```

## SortedSets
- SortedSet<T> keeps unique elements ordered by an IComparer<T>.
- Min, Max, and GetViewBetween are useful for ranges; enumeration is ordered, unlike HashSet<T>.
- Example (the runnable demo):
```csharp
var numbers = new SortedSet<int> { 8, 2, 5, 2 }; Console.WriteLine(string.Join(", ", numbers.GetViewBetween(2, 5)));
```

