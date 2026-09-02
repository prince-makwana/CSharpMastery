# Project 01: Variables & Data Types

## Overview
This project covers fundamental concepts in C# type system: value types vs reference types, type casting (explicit and implicit), and modern nullable reference type features introduced in C# 8.0+.

---

## 1. Value vs Reference Types

### Core Concepts

**Value Types:**
- Stored on the **stack**
- Each variable holds its own copy of the data
- Passing to a method creates a copy (pass-by-value)
- Includes: `int`, `double`, `struct`, `enum`, `bool`, etc.
- Automatically cleaned up when out of scope

**Reference Types:**
- Stored on the **heap**
- Variable holds a reference (memory address) to the data
- Passing to a method passes the reference (same object)
- Includes: `class`, `string`, `array`, `delegate`, etc.
- Cleaned up by garbage collector when no references exist

### Key Difference Example
```csharp
int x = 5;      // Value type on stack
int y = x;      // y gets a COPY of 5
y = 10;         // x is still 5

Person p = new Person();  // Reference on heap
Person q = p;             // q points to SAME object
q.Name = "Bob";           // p.Name is also "Bob"
```

### Interview Tip
Be prepared to explain **memory layout**: Stack stores direct values and method calls; Heap stores objects. Stack is faster but limited; Heap is larger but requires garbage collection. Value types are faster since they avoid heap allocation.

---

## 2. Explicit vs Implicit Casting

### Implicit Casting (Safe)
- Automatic conversion between compatible types
- Compiler ensures **no data loss** is possible
- Examples: `int` → `long`, `int` → `double`

**Time Complexity:** O(1) – Just changes how data is interpreted

```csharp
int x = 42;
long y = x;       // Implicit – always safe
double z = x;     // Implicit – always safe
```

### Explicit Casting (Unsafe)
- Manual conversion; developer takes responsibility
- May cause **data loss** (e.g., `double` to `int` loses decimal)
- Syntax: `(TargetType) variable`

**Time Complexity:** O(1) – Direct conversion (may truncate/round)

```csharp
double d = 3.14;
int i = (int)d;   // Explicit – converts to 3, loses .14
```

### Built-in Conversion Methods
- **`int.Parse(string)`**: O(n) where n = string length – scans entire string
- **`int.TryParse(string, out int)`**: O(n) – safer, returns bool
- **`Convert.ToInt32(object)`**: O(n) – more flexible, handles null

---

## 3. Nullable Reference Types (C# 8.0+)

### The Problem
Reference types could historically be `null`, leading to `NullReferenceException` at runtime.

### The Solution: Modern Nullable Annotations
Introduced in C# 8.0 as a **compile-time safety feature**.

#### `string?` (Nullable Reference Type)
- Explicitly allows `null` values
- Compiler warns if you use it without null-checking
- **Time Complexity:** O(1) – Just metadata, no runtime cost

```csharp
string? maybeNull = GetName();  // Can be null or value
string definitelyValue = "test"; // Non-nullable
```

#### `??` (Null-Coalescing Operator)
- Returns left operand if not null; otherwise right operand
- **Time Complexity:** O(1) – Single evaluation

```csharp
string name = GetName() ?? "Unknown";  // If null, use "Unknown"
```

#### `!` (Null-Forgiving Operator)
- Tells compiler "I know this is not null" (suppresses warnings)
- **Runtime Cost:** O(1) but dangerous – use only when certain
- **Interview Question Warning:** Overuse indicates poor null safety design

```csharp
string name = GetName()!;  // Suppress null warning (use sparingly)
```

#### `?.` (Null-Conditional Operator)
- Safely access members or call methods on potentially null references
- Returns `null` if object is null; otherwise evaluates normally
- **Time Complexity:** O(1) + cost of member access

```csharp
string? name = person?.GetName();  // null if person is null, otherwise calls method
```

---

## 4. Modern C# Language Features Used

### Nullable Reference Types (C# 8.0)
- **`string?`**, **`?.`**, **`??`**, **`!`** enable null-safety at compile-time
- Requires `<nullable>enable</nullable>` in `.csproj` for older projects
- Reduces `NullReferenceException` bugs significantly

### Null-Coalescing Assignment (C# 8.0)
- **`??=`** operator: assigns only if variable is null
- **Time Complexity:** O(1)
```csharp
name ??= "DefaultName";  // Only assigns if name is null
```

### Records (C# 9.0)
- Immutable reference types with automatic `GetHashCode()`, `Equals()`, `ToString()`
- Common in modern C# for data containers

### Init-Only Properties (C# 9.0)
- Properties can only be set during object initialization
- Ensures immutability without using `readonly` fields

---

## 5. Time Complexity Summary

| Operation | Complexity | Reason |
|-----------|-----------|--------|
| Boxing (value → object) | O(1) | Direct heap allocation |
| Unboxing (object → value) | O(1) | Direct memory access |
| Implicit cast (compatible types) | O(1) | Type system coercion |
| Explicit cast | O(1) | Direct conversion (may truncate) |
| `int.Parse(string)` | O(n) | Must scan and validate entire string |
| `TryParse` | O(n) | Same as Parse |
| `?.` operator | O(1) | Single null check + member access |
| `??` operator | O(1) | Single null check |
| `??=` operator | O(1) | Single null check + assignment |

---

## 6. Key Interview Questions

1. **Q: Why are value types faster than reference types?**
   - A: Stack allocation and no GC overhead; stack is CPU-cache friendly.

2. **Q: When should you use `struct` vs `class`?**
   - A: Structs for small, immutable data (Point, Vector); Classes for large, mutable objects.

3. **Q: What's the difference between `??` and `?.`?**
   - A: `??` for null-coalescing (replace null); `?.` for null-conditional access (stop if null).

4. **Q: Explain boxing and unboxing performance impact.**
   - A: Both O(1) but boxing allocates heap memory; frequent boxing in loops hurts performance.

5. **Q: When would you use the `!` operator?**
   - A: Only when you're 100% certain a reference isn't null; prefer null-checking with `??` or `?.` otherwise.

---

## References
- [Microsoft Docs: Value Types vs Reference Types](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/value-types)
- [Nullable Reference Types](https://docs.microsoft.com/en-us/dotnet/csharp/nullable-reference-types)
- [Null-Coalescing and Null-Conditional Operators](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-coalescing-operator)
