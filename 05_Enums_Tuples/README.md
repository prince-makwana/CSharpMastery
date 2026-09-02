# Project 05: Enums & Tuples

## Overview
Enums provide type-safe named constants; the `[Flags]` attribute enables bitwise operations. Tuples (ValueTuple) offer lightweight immutable value types for grouping data. Essential for competitive programming and modern C# design patterns.

---

## 1. Enumerations (Enums)

### Basic Enum

```csharp
enum Color
{
	Red = 0,
	Green = 1,
	Blue = 2
}
```

**Characteristics:**
- **Value type** (struct): stored on stack
- **Default type:** `int` (32-bit)
- Zero-indexed by default; values auto-increment
- **Memory:** Enum member is just an `int` value

### Enum Usage

```csharp
Color myColor = Color.Red;        // O(1) assignment
if (myColor == Color.Blue) { }    // O(1) comparison
int value = (int)myColor;         // O(1) cast to int
Color restored = (Color)value;    // O(1) cast back
```

**Time Complexity:** All enum operations are O(1) – just integer operations.

### Custom Values

```csharp
enum HttpStatus
{
	OK = 200,
	NotFound = 404,
	ServerError = 500
}
```

### Enum Underlying Type

```csharp
enum ByteColor : byte { Red = 1, Green = 2 }      // byte (8-bit)
enum LongStatus : long { Active = 1, Inactive = 2 } // long (64-bit)
```

---

## 2. [Flags] Attribute for Bitwise Enums

### What is [Flags]?

The `[Flags]` attribute marks an enum as a **bit field**. Each value is a **power of 2**, allowing bitwise combinations.

```csharp
[Flags]
enum Permissions
{
	None = 0,
	Read = 1,       // 0001
	Write = 2,      // 0010
	Execute = 4,    // 0100
	Delete = 8      // 1000
}
```

### Combining Flags with Bitwise OR

```csharp
Permissions userPerms = Permissions.Read | Permissions.Write;
// userPerms = Read(1) | Write(2) = 3 (0011)
```

**Time Complexity:** O(1) – single bitwise operation

### Checking Flags with Bitwise AND

```csharp
if ((userPerms & Permissions.Read) != 0)
{
	Console.WriteLine("User can read");
}
```

**Time Complexity:** O(1) – bitwise AND operation

### Removing Flags with XOR

```csharp
userPerms = userPerms ^ Permissions.Write;  // Toggle Write
userPerms = userPerms & ~Permissions.Delete;  // Remove Delete
```

**Time Complexity:** O(1)

### Enum.HasFlag Method

```csharp
if (userPerms.HasFlag(Permissions.Read))
{
	// User has Read permission
}
```

**Time Complexity:** O(1) – wraps bitwise AND

---

## 3. Tuples in C#

### What are Tuples?

Lightweight immutable compound values; like anonymous classes but value types.

### ValueTuple (Recommended, C# 7.0+)

```csharp
(int, string) tuple1 = (42, "Alice");  // Positional
(int id, string name) tuple2 = (1, "Bob");  // Named elements
```

**Characteristics:**
- **Value type** (struct): allocated on stack
- **Immutable:** Cannot modify after creation
- **Zero-allocation:** No extra heap memory
- **Equality:** Based on element values, not reference

---

## 4. ValueTuple Usage Patterns

### Deconstructing Tuples

```csharp
(int id, string name) = GetUser();  // Deconstruction
var (id, name) = GetUser();         // With var
(int id, _) = GetUser();            // Ignore second element
var (_, name) = GetUser();          // Ignore first
```

**Time Complexity:** O(1) – destructuring is compile-time sugar

### Returning Multiple Values

```csharp
// Before (with 'out' parameters)
bool TryGetUser(int id, out string name) { /* ... */ }

// Modern style with ValueTuple
(bool success, string name) GetUser(int id) { /* ... */ }

// Usage
(bool ok, string userName) = GetUser(42);
```

**Time Complexity:** O(1) – no allocation, returns by value

### Tuples in Collections

```csharp
List<(string name, int age)> people = new()
{
	("Alice", 30),
	("Bob", 25),
	("Charlie", 35)
};

foreach ((string name, int age) in people)
{
	Console.WriteLine($"{name}: {age}");
}
```

**Time Complexity:** O(n) iteration

### Named Tuple Elements

```csharp
(int Id, string Name, double Salary) employee = (1, "Eve", 75000.50);

int empId = employee.Id;        // O(1) named access
string empName = employee.Name; // O(1)
double empSal = employee.Salary; // O(1)
```

---

## 5. ValueTuple vs KeyValuePair

### ValueTuple (Preferred in Modern C#)

```csharp
(int key, string value) item = (1, "data");  // Value type, stack
```

**Advantages:**
- Value type → stack allocation
- Better performance (no GC)
- Named elements
- Lightweight deconstructionadministrator

### KeyValuePair (Legacy)

```csharp
KeyValuePair<int, string> item = new(1, "data");  // Reference type
```

**Disadvantages:**
- Generic reference type → heap allocation
- Less ergonomic naming
- More memory overhead

**Time Complexity:** O(1) for both

---

## 6. Tuple Equality & Comparison

### Equality (by Value)

```csharp
var t1 = (1, "Alice");
var t2 = (1, "Alice");
bool equal = t1 == t2;  // true (value equality)
```

**Time Complexity:** O(1) for primitives; O(n) for complex elements

### Comparison (Lexicographic)

```csharp
var a = (1, "Alice");
var b = (2, "Bob");
bool less = a < b;  // true (compares first element first, then second)
```

**Time Complexity:** O(k) where k = number of elements compared

---

## 7. Modern C# Tuple Features

### Tuple Field Inference (C# 11+)

When using collection initializer syntax, field names inferred from expressions:

```csharp
int id = 42;
string name = "Alice";
var person = (id, name);  // Fields: id, name (inferred)
// Equivalent to: (int id, string name) person = (42, "Alice");
```

### Nested Tuples

```csharp
var person = (
	Id: 1,
	Name: "Alice",
	Contact: (Email: "alice@example.com", Phone: "555-1234")
);

string email = person.Contact.Email;  // O(1)
```

### Tuples with Generic Types

```csharp
(List<int> numbers, Dictionary<string, int> lookup) data =
{
	(new List<int> { 1, 2, 3 }, new Dictionary<string, int> { ["a"] = 1 })
};
```

---

## 8. Practical Interview Questions

### Question 1: Permissions with [Flags]

```csharp
// Compact permission representation
[Flags]
enum FilePerms { Read = 1, Write = 2, Execute = 4 }

var userPerms = FilePerms.Read | FilePerms.Execute;
bool canRead = (userPerms & FilePerms.Read) != 0;  // true
bool canWrite = (userPerms & FilePerms.Write) != 0; // false
```

**Time Complexity:** O(1)

### Question 2: Enum Iteration

```csharp
enum Color { Red, Green, Blue }

// Iterate all enum values
foreach (Color color in Enum.GetValues(typeof(Color)))
{
	Console.WriteLine(color);
}
```

**Time Complexity:** O(n) where n = number of enum values

### Question 3: String to Enum Conversion

```csharp
string input = "Red";
if (Enum.TryParse(input, out Color color))
{
	Console.WriteLine($"Parsed: {color}");  // Red
}
```

**Time Complexity:** O(n) where n = number of enum values (internally scans)

---

## 9. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Enum assignment/cast | O(1) | Just integer operations |
| Enum equality comparison | O(1) | Integer comparison |
| Bitwise flag combination (`\|`) | O(1) | CPU native operation |
| Bitwise flag check (`&`) | O(1) | CPU native operation |
| `Enum.HasFlag()` | O(1) | Wraps bitwise AND |
| ValueTuple creation | O(1) | Stack allocation |
| Tuple deconstruction | O(1) | Compile-time sugar |
| Tuple access by index | O(1) | Direct field access |
| Tuple equality | O(1) primitives; O(k) complex | k = elements |
| Tuple comparison | O(k) | k = elements compared until diff |
| `Enum.GetValues()` | O(n) | Reflection; n = values |
| `Enum.TryParse()` | O(n) | Scans all enum members |

---

## 10. Interview Tips

1. **[Flags] Pattern:** Used for permission systems, configuration bits, feature flags. Each value must be power of 2 (1, 2, 4, 8, ...).

2. **Bitwise Operations:** `&` checks flags, `|` combines, `^` toggles, `~` inverts, `HasFlag()` convenience method.

3. **ValueTuple vs Tuple:** ValueTuple (stack) preferred for modern C#. Old `Tuple<T1, T2>` is reference type (heap).

4. **Deconstruction Syntax:** `var (x, y) = GetTuple()` is syntactic sugar; no runtime cost beyond value extraction.

5. **Named Elements:** `(int Id, string Name)` enables cleaner code than positional `Item1`, `Item2`.

6. **Memory Efficiency:** ValueTuple stored on stack; ideal for returning multiple small values without allocation.

7. **Enum Iteration:** Use `Enum.GetValues()` to iterate all enum members (O(n) with reflection).

8. **Performance-Critical Code:** Avoid repeated `Enum.TryParse()` in loops; cache results or use switch expressions.

---

## References
- [Microsoft Docs: Enumerations](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum)
- [Flags Attribute](https://docs.microsoft.com/en-us/dotnet/api/system.flagsattribute)
- [ValueTuple & Tuples](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-tuples)
- [Deconstruction](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/deconstruction)
- [Bitwise Operations](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)
