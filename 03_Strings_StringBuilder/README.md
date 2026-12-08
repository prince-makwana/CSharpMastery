# 03_Strings_StringBuilder

Run with `dotnet run --project 03_Strings_StringBuilder\03_Strings_StringBuilder.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Strings
- Strings are immutable sequences of UTF-16 characters; operations return a new string.
- Choose StringComparison.OrdinalIgnoreCase for culture-independent identifiers; Trim and Split help parse input.
- Example (the runnable demo):
```csharp
string input = "  C#,.NET  "; string[] words = input.Trim().Split(","); Console.WriteLine(string.Join(" | ", words));
```

## StringBuilder
- StringBuilder changes a character buffer efficiently when appending in a loop.
- Use AppendLine or AppendFormat for incremental text; call ToString once when finished. For a few pieces, interpolation is clearer.
- Example (the runnable demo):
```csharp
var builder = new System.Text.StringBuilder(); foreach (int number in new[] { 1, 2, 3 }) builder.Append(number).Append(", "); Console.WriteLine(builder.ToString().TrimEnd(',', ' '));
```

