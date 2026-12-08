# 01_Variables_DataTypes

Run with `dotnet run --project 01_Variables_DataTypes\01_Variables_DataTypes.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Variables
- Declare, assign, and infer local values with var; a variable must be assigned before it is read.
- Use const for compile-time constants; var still has a fixed compile-time type.
- Example (the runnable demo):
```csharp
int count = 2;
var name = "Ada";
const int limit = 5;
Console.WriteLine($"{name}: {count}/{limit}");
```

## DataTypes
- Choose value types (int, double, bool) or reference types (string, arrays) according to the data they represent.
- Use decimal for financial arithmetic; nullable value types such as int? represent an absent value.
- Example (the runnable demo):
```csharp
decimal price = 19.95m;
int? discount = null;
Console.WriteLine($"Total: {price - (discount ?? 0)}");
```

## Conversions
- An implicit conversion such as `int` to `long` preserves every possible source value; an explicit cast such as `(int)3.75` discards the fractional part.
- `int.TryParse` returns false instead of throwing when input isn't a valid integer. Use `checked` when narrowing integer conversions must report overflow; casts outside `checked` can wrap.
- The runnable demo widens 42, truncates 3.75 to 3, and parses `"123"` to 123.

## NullableReferences
- With nullable analysis enabled, `string?` marks a value that may be null and `string` expresses an intent that it should not be null. These annotations provide compiler warnings, not runtime enforcement.
- `?.` stops member access when its receiver is null; `??` substitutes a fallback. The demo prints `Unknown: 0 characters` for a missing name.
- Nullable value types such as `int?` in DataTypes are different: they are `Nullable<int>` and can represent a missing integer at runtime.

Value types are defined by copy semantics, not by a guarantee that they live on the stack: a struct field in an object and a boxed value can live on the heap.

