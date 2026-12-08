# 25_MemoryManagement

Run with `dotnet run --project 25_MemoryManagement\25_MemoryManagement.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Disposal
- The GC reclaims managed memory, but IDisposable releases resources promptly.
- using calls Dispose even if execution throws; do not rely on finalizers to close files or connections.
- Example (the runnable demo):
```csharp
using var stream = new MemoryStream(); stream.WriteByte(42); Console.WriteLine(stream.Length);
```

## SpanMemory
- Span<T> is a stack-confined view over contiguous memory; slicing avoids copying.
- Memory<T> can be stored and used across async boundaries; Span<T> cannot be kept in heap objects.
- Example (the runnable demo):
```csharp
int[] data = [1, 2, 3, 4]; Span<int> middle = data.AsSpan(1, 2); middle[0] = 9; Console.WriteLine(string.Join(", ", data));
```

