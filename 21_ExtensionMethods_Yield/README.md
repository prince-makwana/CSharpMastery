# 21_ExtensionMethods_Yield

Run with `dotnet run --project 21_ExtensionMethods_Yield\21_ExtensionMethods_Yield.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## ExtensionMethods
- An extension method adds call syntax to an existing type without modifying that type.
- It is a static method in a top-level static class with this on its first parameter; instance methods take precedence.
- Example (the runnable demo):
```csharp
Console.WriteLine("one two three".WordCount());
```

- Supporting declarations in the same demo class:
```csharp
public static int WordCount(this string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
```

## Yield
- yield return creates a lazy sequence that produces one item at a time during enumeration.
- Iterator bodies run when enumerated, not when created; repeated enumeration runs them again.
- Example (the runnable demo):
```csharp
foreach (int value in Squares(3)) Console.WriteLine(value);
```

- Supporting declarations in the same demo class:
```csharp
private static IEnumerable<int> Squares(int count) { for (int number = 1; number <= count; number++) yield return number * number; }
```

