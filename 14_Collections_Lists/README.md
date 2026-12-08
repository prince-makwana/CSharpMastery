# 14_Collections_Lists

Run with `dotnet run --project 14_Collections_Lists\14_Collections_Lists.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Lists
- List<T> is a resizable indexed sequence with Add, Remove, Count, and index access.
- Appending is usually cheap; inserting at the front shifts later elements. Use arrays when the size stays fixed.
- Example (the runnable demo):
```csharp
var items = new List<string> { "a", "b" }; items.Add("c"); items.Remove("a"); Console.WriteLine(string.Join(", ", items));
```

## ListAlgorithms
- Sort changes a list in place; Find and FindAll search with a predicate.
- BinarySearch needs an already sorted list; otherwise its result is not meaningful.
- Example (the runnable demo):
```csharp
var values = new List<int> { 5, 1, 3 }; values.Sort(); Console.WriteLine($"Index: {values.BinarySearch(3)}, matches: {string.Join(",", values.FindAll(number => number > 2))}");
```

