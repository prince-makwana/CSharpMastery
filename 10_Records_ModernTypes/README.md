# 10_Records_ModernTypes

Run with `dotnet run --project 10_Records_ModernTypes\10_Records_ModernTypes.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Records
- Records provide value-based equality and with expressions for nondestructive updates.
- A positional record generates properties and deconstruction; with copies the record rather than changing the original.
- Example (the runnable demo):
```csharp
var first = new User("Ada", 1); var next = first with { Id = 2 }; Console.WriteLine($"{first} equals {next}: {first == next}");
```

- Supporting declarations in the same demo class:
```csharp
private sealed record User(string Name, int Id);
```

## ModernTypes
- Nullable reference annotations express whether null is expected; required members and init restrict construction.
- Use ?? for a fallback and ?. for conditional access; nullable warnings are compile-time guidance, not runtime validation.
- Example (the runnable demo):
```csharp
string? optional = null; Console.WriteLine(optional?.Length ?? 0); var item = new Item { Name = "Book" }; Console.WriteLine(item.Name);
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Item { public required string Name { get; init; } }
```

