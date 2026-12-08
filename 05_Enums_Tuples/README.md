# 05_Enums_Tuples

Run with `dotnet run --project 05_Enums_Tuples\05_Enums_Tuples.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Enums
- An enum gives named constants to an integral value; use it for a closed set of states.
- Define Flags only for combinable powers-of-two values; unvalidated casts may produce unnamed enum values.
- Example (the runnable demo):
```csharp
Status state = Status.Ready; Console.WriteLine($"{state} = {(int)state}");
```

- Supporting declarations in the same demo class:
```csharp
private enum Status { Waiting, Ready, Done }
```

## Tuples
- Value tuples group a few values without defining a named class.
- Named elements improve readability; deconstruction extracts values. Use a record when the shape is part of a public API.
- Example (the runnable demo):
```csharp
(string name, int age) person = ("Ada", 36); var (name, age) = person; Console.WriteLine($"{name}: {age}");
```

