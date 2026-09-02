# Project 02: Operators & Control Flow

## Overview
This project covers operators (arithmetic, relational, logical, bitwise), control flow structures (if/else, switch, loops), and modern C# features like switch expressions and pattern matching for interview-level proficiency.

---

## 1. Relational & Logical Operators

### Relational Operators (Comparisons)
- **`==`**, **`!=`**: Equality comparison (O(1) for primitives)
- **`<`**, **`>`**, **`<=`**, **`>=`**: Ordering comparisons (O(1) for primitives)
- **Time Complexity:** O(1) for primitives; O(n) for strings (character-by-character comparison)

```csharp
int x = 5, y = 10;
bool isEqual = (x == y);      // false
bool isGreater = (x > y);     // false
bool isLessOrEqual = (x <= y); // true
```

### Logical Operators
- **`&&`** (AND): Returns true only if both operands are true
- **`||`** (OR): Returns true if at least one operand is true
- **`!`** (NOT): Inverts boolean value
- **Time Complexity:** O(1)

```csharp
bool a = true, b = false;
bool result = (a && b);  // false
bool result2 = (a || b); // true
bool result3 = !a;       // false
```

---

## 2. Short-Circuit Evaluation (Critical for Performance)

### What is Short-Circuiting?
The second operand of `&&` and `||` is **only evaluated if necessary**.

### `&&` (AND) Short-Circuiting
- If left operand is **false**, right operand is **not evaluated** (result is definitely false)
- **Time Complexity:** O(1) for left operand; O(1-n) for right (depends on whether it's evaluated)

```csharp
bool result = false && ExpensiveMethod();  // ExpensiveMethod() NOT called
bool result2 = true && ExpensiveMethod();  // ExpensiveMethod() IS called
```

### `||` (OR) Short-Circuiting
- If left operand is **true**, right operand is **not evaluated** (result is definitely true)
- **Time Complexity:** O(1) for left operand; O(1-n) for right

```csharp
bool result = true || ExpensiveMethod();   // ExpensiveMethod() NOT called
bool result2 = false || ExpensiveMethod(); // ExpensiveMethod() IS called
```

### Performance Impact
Placing cheaper operations on the **left** side of `&&`/`||` improves performance:
```csharp
// Good: null check is fast, ToString() only if needed
if (person != null && person.Name.Contains("John")) { }

// Bad: ToString() is expensive and happens even if person is null
if (person.Name.Contains("John") && person != null) { } // NullReferenceException!
```

---

## 3. Switch Statements vs Switch Expressions

### Traditional Switch Statement
- Multiple `case` labels and `break` statements
- Verbose syntax
- **Time Complexity:** O(1) average case; O(n) worst case (compares each case)

```csharp
switch (day)
{
	case "Monday":
		Console.WriteLine("Start of week");
		break;
	case "Friday":
		Console.WriteLine("Almost weekend!");
		break;
	default:
		Console.WriteLine("Regular day");
		break;
}
```

### Modern Switch Expression (C# 8.0+)
- Concise, expression-based syntax
- Each pattern maps to a value
- Falls through to `_` (discard) if no match
- **Time Complexity:** O(1) average; O(n) worst case

```csharp
string message = day switch
{
	"Monday" => "Start of week",
	"Friday" => "Almost weekend!",
	_ => "Regular day"
};
```

### Switch Expression - Advanced Patterns
```csharp
// When clause for complex conditions
string Category = age switch
{
	< 13 => "Child",
	>= 13 and < 18 => "Teen",
	>= 18 and < 65 => "Adult",
	_ => "Senior"
};

// Relational patterns
string Urgency(int severity) => severity switch
{
	>= 9 => "Critical",
	>= 6 => "High",
	>= 3 => "Medium",
	_ => "Low"
};
```

---

## 4. Pattern Matching

### Introduction to Patterns
Pattern matching enables sophisticated conditional logic:

#### Type Patterns
```csharp
if (obj is string str)
{
	Console.WriteLine($"String: {str}");
}
else if (obj is int number)
{
	Console.WriteLine($"Number: {number}");
}
```

#### Constant Patterns
```csharp
string result = value switch
{
	null => "Value is null",
	0 => "Value is zero",
	1 => "Value is one",
	_ => "Value is something else"
};
```

#### Property Patterns
```csharp
string result = person switch
{
	{ Age: >= 18, IsActive: true } => "Adult and active",
	{ Age: < 18 } => "Minor",
	_ => "Inactive"
};
```

#### Relational Patterns (C# 9.0+)
```csharp
string Size(int length) => length switch
{
	< 10 => "Small",
	>= 10 and < 100 => "Medium",
	>= 100 => "Large"
};
```

#### List Patterns (C# 11+)
```csharp
string Describe(int[] arr) => arr switch
{
	[] => "Empty",
	[var first] => $"Single: {first}",
	[var first, .. var rest] => $"First {first}, {rest.Length} more",
};
```

---

## 5. Loop Control & Modern Iteration

### Traditional Loops
- **`for`**: O(n) – iterates n times
- **`while`**: O(n) – depends on condition
- **`do...while`**: O(n) – similar to while, always executes once

```csharp
for (int i = 0; i < 10; i++) { }       // Known iterations
while (condition) { }                   // Unknown iterations
do { } while (condition);               // Executes at least once
```

### Foreach Loop with Enumerators
- **`foreach`**: O(n) – enumerates all items
- Uses `IEnumerable` interface (or `IEnumerable<T>`)
- **Time Complexity:** O(n) for collection with n items

```csharp
foreach (var item in collection) { }
```

### Modern Iteration: Pattern-Based Foreach
C# supports custom enumerators via pattern (duck-typing):
```csharp
public class CustomCollection
{
	public Enumerator GetEnumerator() => new Enumerator();
	public class Enumerator
	{
		public int Current { get; private set; }
		public bool MoveNext() { /* ... */ }
	}
}

foreach (var item in new CustomCollection()) { }  // Works!
```

### Loop Control with `break` and `continue`
```csharp
for (int i = 0; i < 10; i++)
{
	if (i == 3) continue;  // Skip iteration
	if (i == 7) break;     // Exit loop
	Console.WriteLine(i);
}
```

---

## 6. Bitwise Operators

### Bitwise AND (`&`)
- Sets bit to 1 only if both operands have 1 at that position
- **Time Complexity:** O(1)

```csharp
int a = 5;      // 0101
int b = 3;      // 0011
int result = a & b;  // 0001 = 1
```

### Bitwise OR (`|`)
- Sets bit to 1 if either operand has 1 at that position
- **Time Complexity:** O(1)

```csharp
int a = 5;      // 0101
int b = 3;      // 0011
int result = a | b;  // 0111 = 7
```

### Bitwise XOR (`^`)
- Sets bit to 1 only if operands differ at that position
- **Time Complexity:** O(1)

```csharp
int a = 5;      // 0101
int b = 3;      // 0011
int result = a ^ b;  // 0110 = 6
```

### Bitwise NOT (`~`)
- Inverts all bits (2's complement)
- **Time Complexity:** O(1)

```csharp
int a = 5;      // 0101
int result = ~a;     // 1010 (in 2's complement, = -6)
```

### Bit Shift Operators
- **`<<`** (Left Shift): Multiplies by 2^n – **O(1)**
- **`>>`** (Right Shift): Divides by 2^n – **O(1)**

```csharp
int x = 5;       // 0101
int y = x << 1;  // 1010 = 10 (5 * 2)
int z = x >> 1;  // 0010 = 2 (5 / 2, with truncation)
```

---

## 7. Modern C# Language Features

### Nullable Conditional Operator (`?.`)
- Safely access member if object is not null
- **Time Complexity:** O(1) + member access cost

```csharp
string? name = person?.Name;  // null if person is null
int? length = person?.Name?.Length;  // Chained safely
```

### Null-Coalescing (`??`) and Assignment (`??=`)
- Provide defaults or conditional assignment
- **Time Complexity:** O(1)

```csharp
string name = nullableName ?? "Default";
count ??= 0;  // Assign only if null
```

### Range Operator (`..`)
- Extract subsequences from arrays/strings (C# 8.0+)
- **Time Complexity:** O(n) – copies subarray

```csharp
int[] arr = { 1, 2, 3, 4, 5 };
int[] middle = arr[1..4];  // { 2, 3, 4 }
string sub = "Hello"[1..4];  // "ell"
```

### Discard Operator (`_`)
- Explicitly ignore values
- **Time Complexity:** O(1)

```csharp
(int x, _) = GetTuple();  // Ignore second value
_ = DoSomething();        // Ignore return value
```

---

## 8. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Relational ops (`==`, `<`, etc.) | O(1) primitives; O(n) strings | String comparison scans chars |
| Logical ops (`&&`, `||`, `!`) | O(1) | Short-circuit evaluation applies |
| Bitwise ops (`&`, `|`, `^`, `~`, `<<`, `>>`) | O(1) | CPU native operations |
| Switch statement/expression | O(1) avg; O(n) worst | Compares against cases |
| For/while loops | O(n) | n = iterations |
| Foreach loop | O(n) | n = collection size |
| Pattern matching | O(1) avg; O(n) worst | Depends on pattern complexity |
| Range operator (`..`) | O(n) | Copies subsequence |

---

## 9. Interview Tips

1. **Short-circuit evaluation:** Always explain why `&&` and `||` can skip evaluation. Show performance implications.

2. **Switch vs Switch Expression:** Modern C# prefers switch expressions for readability. Know both syntax conventions.

3. **Pattern matching:** Designed for cleaner, more expressive type checking and conditional logic. Better than nested `if/else`.

4. **Bitwise operations:** Useful in competitive programming (flags, bit manipulation). Know their O(1) performance.

5. **Loop optimization:** Avoid expensive operations in loop conditions; prefer pre-computed values.

---

## References
- [Microsoft Docs: Operators and Expressions](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/)
- [Switch Expressions (C# 8.0)](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression)
- [Pattern Matching](https://docs.microsoft.com/en-us/dotnet/csharp/pattern-matching)
- [Bitwise Operations](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)
