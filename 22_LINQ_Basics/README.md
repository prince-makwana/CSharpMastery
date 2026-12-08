# 22_LINQ_Basics

Run with `dotnet run --project 22_LINQ_Basics\22_LINQ_Basics.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Queries
- Where filters, Select projects, and OrderBy sorts IEnumerable<T> values.
- Most LINQ operators defer execution until enumeration; ToList materializes a snapshot.
- Example (the runnable demo):
```csharp
int[] values = [3, 1, 4, 2]; var query = values.Where(number => number % 2 == 0).OrderBy(number => number).Select(number => number * 10); Console.WriteLine(string.Join(", ", query));
```

## Grouping
- GroupBy collects values under keys; each group exposes Key and its elements.
- Count, Sum, and Any are terminal operators; avoid re-enumerating an expensive source unnecessarily.
- Example (the runnable demo):
```csharp
string[] words = ["ant", "ape", "bat"]; foreach (var group in words.GroupBy(word => word[0])) Console.WriteLine($"{group.Key}: {group.Count()}");
```

