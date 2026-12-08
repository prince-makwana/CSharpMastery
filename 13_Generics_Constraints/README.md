# 13_Generics_Constraints

Run with `dotnet run --project 13_Generics_Constraints\13_Generics_Constraints.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Generics
- A generic type or method works across types while preserving compile-time type safety.
- T is a type parameter supplied by the caller or inferred by the compiler; no boxing is required for ordinary generic collections.
- Example (the runnable demo):
```csharp
Console.WriteLine(Echo(42)); Console.WriteLine(Echo("text"));
```

- Supporting declarations in the same demo class:
```csharp
private static T Echo<T>(T value) => value;
```

## Constraints
- where constraints specify capabilities a type argument must provide.
- where T : IComparable<T> permits CompareTo; other common constraints include class, struct, new(), and notnull.
- Example (the runnable demo):
```csharp
Console.WriteLine(Max(4, 9));
```

- Supporting declarations in the same demo class:
```csharp
private static T Max<T>(T left, T right) where T : IComparable<T> => left.CompareTo(right) >= 0 ? left : right;
```

