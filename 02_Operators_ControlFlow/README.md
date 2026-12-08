# 02_Operators_ControlFlow

Run with `dotnet run --project 02_Operators_ControlFlow\02_Operators_ControlFlow.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Operators
- Arithmetic operators calculate values; comparison and logical operators produce bool.
- Integer division truncates; use a floating-point operand when you need fractions. && skips its right side when the left is false.
- Example (the runnable demo):
```csharp
int total = 7; Console.WriteLine($"Quotient: {total / 2}, remainder: {total % 2}, eligible: {total > 5 && total < 10}");
```

## ControlFlow
- if selects a branch, switch selects a matching case, and loops repeat work.
- Use for when an index matters and foreach when iterating a collection; break exits a loop, continue skips one iteration.
- Example (the runnable demo):
```csharp
for (int index = 0; index < 3; index++) { if (index == 1) continue; Console.WriteLine(index switch { 0 => "first", _ => "last" }); }
```

