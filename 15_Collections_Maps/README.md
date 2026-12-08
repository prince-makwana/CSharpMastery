# 15_Collections_Maps

Run with `dotnet run --project 15_Collections_Maps\15_Collections_Maps.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Dictionaries
- Dictionary<TKey,TValue> maps unique keys to values with fast average lookup.
- Use TryGetValue for missing keys instead of the indexer, which throws KeyNotFoundException.
- Example (the runnable demo):
```csharp
var counts = new Dictionary<string, int> { ["apple"] = 2 }; if (counts.TryGetValue("apple", out int count)) Console.WriteLine(count);
```

## SortedMaps
- SortedDictionary<TKey,TValue> iterates keys in comparer order.
- Choose it when ordered enumeration matters; do not depend on Dictionary insertion or key order as an ordering guarantee.
- Example (the runnable demo):
```csharp
var prices = new SortedDictionary<string, decimal> { ["pear"] = 2m, ["apple"] = 1m }; foreach (var pair in prices) Console.WriteLine($"{pair.Key}: {pair.Value}");
```

