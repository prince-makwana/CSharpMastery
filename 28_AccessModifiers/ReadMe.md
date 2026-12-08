# 28_AccessModifiers

Run with `dotnet run --project 28_AccessModifiers\28_AccessModifiers.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## AccessLevels
- public is visible everywhere; private stays in its declaring type; protected is visible to derived types.
- internal limits visibility to the assembly; protected internal is either derived or same assembly; private protected requires both.
- Example (the runnable demo):
```csharp
var box = new Box(7); Console.WriteLine(box.Value);
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Box(int value) { public int Value { get; } = value; }
```

## Assemblies
- Project references make public types from another assembly available to a caller.
- internal types remain inside their library unless InternalsVisibleTo is explicitly granted; exposing a public API is a deliberate choice.
- The console project's Program.cs calls the public `CSharpMastery.Assemblies.Demo.Run()` method from the separate Assemblies library. The method prints its library's assembly name; `internal` members would not be callable from Program.cs.
- Example (the runnable demo):
```csharp
Console.WriteLine($"Demo assembly: {typeof(Demo).Assembly.GetName().Name}");
```

