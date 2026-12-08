# 24_PatternMatching

Run with `dotnet run --project 24_PatternMatching\24_PatternMatching.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## TypePatterns
- is tests a type and can bind a variable; switch expressions return values for matching arms.
- Order specific cases before broad ones; use a discard arm for unmatched inputs.
- Example (the runnable demo):
```csharp
object input = "hello";
string result = input switch
{
	string text => $"Length {text.Length}",
	int number => $"Number {number}",
	_ => "Unknown"
};
Console.WriteLine(result);
```

## RelationalPatterns
- Relational and logical patterns combine range checks with readable syntax.
- Property patterns inspect members without manual casts; null can be matched explicitly.
- Example (the runnable demo):
```csharp
int score = 82;
string grade = score switch
{
	>= 90 => "A",
	>= 70 and < 90 => "B",
	_ => "C"
};
Console.WriteLine(grade);
```

## PropertyPatterns
- A property pattern tests named members without a manual cast. A record's positional parameters also create named properties.
- Place more specific arms before general ones; `null` and `_` handle missing and otherwise unmatched values.
- Example (the runnable demo):
```csharp
Person? person = new("Ada", 36);
string category = person switch
{
	{ Name: "Ada", Age: >= 18 } => "Adult Ada",
	{ Age: >= 18 } => "Adult",
	null => "Missing",
	_ => "Minor"
};
Console.WriteLine(category);
```

## PositionalPatterns
- A positional pattern compares components supplied by `Deconstruct`; positional records generate that method automatically.
- The order of components matters: `(> 0, < 0)` checks X before Y in this `Point` record.
- Example: `new Point(5, 10) is (> 0, > 0)` is true; the runnable demo chooses a quadrant with a switch expression.

## LogicalPatterns
- Combine patterns with `and`, `or`, and `not`; binding precedence is `not`, then `and`, then `or`.
- Example: `score is >= 60 and <= 100` checks a passing range; `score is < 0 or > 100` identifies invalid values.

## ListPatterns
- List patterns check a sequence's shape and elements; `..` matches zero or more elements.
- Example: `[1, 2, ..]` matches an array starting with 1 and 2, while `[]` matches an empty array.
- Switch arms are checked in order, so an array beginning with 1, 2 takes that arm even if it also ends in 3, 4.

