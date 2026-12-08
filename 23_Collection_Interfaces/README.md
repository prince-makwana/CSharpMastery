# 23_Collection_Interfaces

Run with `dotnet run --project 23_Collection_Interfaces\23_Collection_Interfaces.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Enumerable
- IEnumerable<T> allows forward iteration without promising indexing or modification.
- ICollection<T> adds Count and mutation operations; IList<T> additionally supports indexed access.
- Example (the runnable demo):
```csharp
IEnumerable<int> values = new List<int> { 1, 2, 3 }; foreach (int value in values) Console.WriteLine(value);
```

## ReadOnlyInterfaces
- IReadOnlyList<T> exposes Count and an indexer without offering mutation methods.
- Read-only interfaces do not make the underlying list immutable: an owner can still change it. Copy if a snapshot is required.
- Example (the runnable demo):
```csharp
var source = new List<int> { 1 }; IReadOnlyList<int> view = source; source.Add(2); Console.WriteLine(view.Count);
```

