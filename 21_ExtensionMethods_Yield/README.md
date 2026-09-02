# Project 21: Extension Methods & Yield

## Overview
This project demonstrates **extension methods** for adding functionality to existing types without inheritance, and **`yield` keyword** for implementing lazy, memory-efficient custom iterators.

### Key Concepts
- **Extension Methods**: Add methods to sealed or existing classes (e.g., `string`, `int`, `List<T>`)
- **Yield Return**: Deferred execution – generates values on-demand (lazy evaluation)
- **Yield Break**: Terminates iteration early
- **Custom Iterators**: Implement `IEnumerable<T>` without explicit loop unrolling
- **Stateful Iteration**: Maintain state between `MoveNext()` calls transparently

### Modern C# Features
- Method chaining (fluent API design)
- Static extension classes (C# 3.0+)
- Iterator blocks (C# 2.0+, now widely accepted)
- LINQ compatibility (all extension methods compose with LINQ)

---

## Extension Methods

### What Are Extension Methods?

Extension methods allow you to "add" methods to existing types **without modifying the original class**. Particularly useful for:
- Sealed classes (`string`, `int`, `decimal`)
- Framework classes you don't control
- Cross-cutting concerns (validation, filtering, transformation)

### Syntax

```csharp
public static class StringExtensions  // Must be static class
{
	public static bool IsPalindrome(this string str)  // "this" keyword marks extension
	{
		var clean = Regex.Replace(str, @"[^a-zA-Z0-9]", "").ToLower();
		return clean == new string(clean.Reverse().ToArray());
	}
}

// Usage:
string word = "racecar";
Console.WriteLine(word.IsPalindrome());  // true
```

**Time Complexity:**
- Lookup/resolution: O(1) at compile-time (static method call)
- Execution: Depends on method implementation

### Common Examples

| Type | Extension | Example |
|------|-----------|---------|
| `string` | `IsNullOrEmpty()` | `"".IsNullOrEmpty()` → `true` |
| `IEnumerable<T>` | `ForEach()` | `list.ForEach(x => Console.WriteLine(x))` |
| `int` | `IsEven()` | `5.IsEven()` → `false` |
| `DateTime` | `IsWeekend()` | `DateTime.Now.IsWeekend()` |
| `List<T>` | `Shuffle()` | `list.Shuffle()` → randomized |

### Design Guidelines

✅ **DO:**
- Name extension methods after the behavior they add
- Place in namespace matching the extended type
- Use static classes to group related extensions
- Chain extensions for fluent APIs

❌ **DON'T:**
- Shadow existing methods (confusing precedence)
- Add so many extensions that the "real" type becomes unclear
- Misuse for cross-domain logic (belongs in business layer)

---

## Yield Keyword

### What is `yield return`?

`yield return` enables **lazy, stateful iteration** without explicitly implementing `IEnumerator<T>`. The compiler generates a state machine behind the scenes.

```csharp
public IEnumerable<int> OddNumbers(int max)
{
	for (int i = 1; i <= max; i += 2)
		yield return i;  // Pause here, resume after next MoveNext()
}

// Usage:
foreach (int num in OddNumbers(10))
	Console.WriteLine(num);  // 1, 3, 5, 7, 9
```

### Key Characteristics

| Feature | Behavior |
|---------|----------|
| **Deferred** | Code does NOT run until enumeration starts |
| **Stateful** | Maintains position between iterations |
| **Memory-efficient** | One item in memory at a time (vs. loading all into List) |
| **Composable** | Works seamlessly with LINQ operators |

### Time Complexity

- **Iteration over N items:** O(N) total, O(1) per item (amortized)
- **Setup:** O(1) – deferred until enumeration starts
- **vs. List<T>.Add() N times:** O(N) with upfront memory cost

### Yield Return vs. Yield Break

```csharp
public IEnumerable<int> YieldBreakExample()
{
	for (int i = 0; i < 10; i++)
	{
		if (i == 5)
			yield break;  // Stops iteration
		yield return i;
	}
}
// Output: 0, 1, 2, 3, 4 (stops at 5)
```

### Common Patterns

#### 1. Filtering (Lazy Filter)
```csharp
public static IEnumerable<T> Where<T>(this IEnumerable<T> items, Func<T, bool> predicate)
{
	foreach (var item in items)
		if (predicate(item))
			yield return item;
}
```
**Benefit:** Works on infinite sequences; only evaluates when needed.

#### 2. Transformation
```csharp
public static IEnumerable<T2> Select<T1, T2>(this IEnumerable<T1> items, Func<T1, T2> transform)
{
	foreach (var item in items)
		yield return transform(item);
}
```

#### 3. Flattening (SelectMany Equivalent)
```csharp
public static IEnumerable<T> Flatten<T>(this IEnumerable<IEnumerable<T>> nested)
{
	foreach (var inner in nested)
		foreach (var item in inner)
			yield return item;
}
```

#### 4. Range Generation
```csharp
public static IEnumerable<int> Range(int start, int count)
{
	for (int i = start; i < start + count; i++)
		yield return i;
}
```

---

## Real-World Scenarios

### Scenario 1: Fibonacci Sequence (Infinite)
```csharp
public static IEnumerable<long> InfiniteFibonacci()
{
	long a = 0, b = 1;
	while (true)
	{
		yield return a;
		(a, b) = (b, a + b);  // C# 7.0 tuple deconstruction
	}
}

// Take first 10:
var first10 = InfiniteFibonacci().Take(10);  // LINQ handles limit
```

**Benefit:** No allocation of huge array; computes values as needed.

### Scenario 2: File Processing (Memory-Efficient)
```csharp
public static IEnumerable<string> ReadLargeFile(string path)
{
	using (var reader = new StreamReader(path))
	{
		string line;
		while ((line = reader.ReadLine()) != null)
			yield return line;
	}
}

// Process 1 million line file without loading all into memory
foreach (var line in ReadLargeFile("huge.txt"))
{
	if (line.Contains("ERROR"))
		Console.WriteLine(line);
}
```

### Scenario 3: Pagination (Database Records)
```csharp
public static IEnumerable<T> Paginate<T>(IEnumerable<T> items, int pageSize)
{
	var page = new List<T>(pageSize);
	foreach (var item in items)
	{
		page.Add(item);
		if (page.Count == pageSize)
		{
			yield return page;  // Would yield IEnumerable<T>, but imagine IEnumerable<Page<T>>
			page = new List<T>(pageSize);
		}
	}
	if (page.Count > 0)
		yield return page;
}
```

---

## Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Extension method call | O(1) | Static method lookup at compile-time |
| `yield return` (per item) | O(1) | Constant work per iteration |
| Lazy evaluation setup | O(1) | No loop overhead until enumeration |
| Memory cost | O(1) | Constant per yielded value (no pile-up) |

### List<T> vs. Yield Pattern (100 items)

| Aspect | List<T> | Yield |
|--------|---------|-------|
| **Setup** | O(1) | O(1) |
| **Add 100 items** | O(100) upfront | O(1) defer |
| **Memory** | All 100 in RAM | 1 in RAM |
| **First item** | Instant (O(1)) | O(1) compute |
| **Full enumeration** | O(100) | O(100) |
| **Partial use** | Waste leftover | Efficient |

---

## Interview Q&A

| Question | Answer |
|----------|--------|
| **What are extension methods?** | Static methods in static classes that extend existing types using `this` keyword; compile-time trick, no performance cost. |
| **When would you use extension methods?** | Sealed classes (string, int), fluent APIs, cross-cutting concerns (validation, logging, transformation). |
| **What's the difference between `yield return` and returning a List?** | `yield return` is lazy (deferred, efficient for partial/infinite sequences); List is eager (allocates all upfront). |
| **Can `yield return` work with recursive calls?** | Yes; state machine handles recursive yields transparently. |
| **What happens with `yield break`?** | Terminates the iterator early; consumer sees `MoveNext() == false`. |
| **Time complexity of iteration with yield?** | O(N) total, O(1) per item; same as List, but no upfront allocation. |
| **How does LINQ compose with yield?** | LINQ operators (Where, Select, etc.) return `IEnumerable<T>` and use lazy evaluation via yield. |
| **Performance: Extension method vs. static utility?** | Identical; extension methods compile to ordinary static calls (method chaining is just syntax sugar). |

---

## Design Patterns

### 1. Fluent API (Decorator-like)
```csharp
public static class IntExtensions
{
	public static int Square(this int x) => x * x;
	public static int Double(this int x) => x * 2;
}

// Usage (method chaining):
int result = 5.Square().Double();  // (5*5)*2 = 50
```

### 2. LINQ-like Operators
```csharp
public static class EnumerableExtensions
{
	public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate)
	{
		foreach (var item in source)
			if (predicate(item))
				yield return item;
	}
}
```

### 3. Safe Null Access
```csharp
public static bool IsNullOrEmpty<T>(this IEnumerable<T> source)
{
	return source == null || !source.Any();
}
```

---

## SOLID Principles

- **S (Single Responsibility):** Each extension groups related behavior
- **O (Open/Closed):** Extend types without modifying them (open for extension, closed for modification)
- **L (Liskov):** Extensions don't break type contracts
- **D (Dependency Inversion):** Extensions work on interfaces (`IEnumerable<T>`, not `List<T>`)

---

## Modern C# Versions (Relevant Features)

- **C# 3.0:** Extension methods, iterator blocks
- **C# 6.0:** Expression-bodied members
- **C# 7.0:** ref `yield return` (rare)
- **C# 8.0:** Async iterators (`async IAsyncEnumerable<T>` with `yield return`)
- **C# 9.0+:** Records with deconstructors, top-level statements

---

## Key Takeaways

✅ **Extension methods** = clean fluent APIs without inheritance  
✅ **`yield return`** = memory-efficient lazy iteration  
✅ **Stateful iteration** = state machine handles complexity  
✅ **LINQ foundation** = all LINQ operators use `yield`  
✅ **O(1) memory** per item vs O(N) for eager collections  

---

## Quick Reference

```csharp
// Extension method
public static class MyExtensions
{
	public static bool IsPositive(this int x) => x > 0;
}

// Lazy iterator
public static IEnumerable<int> EvenNumbers(int max)
{
	for (int i = 0; i <= max; i += 2)
		yield return i;
}

// Lazy filter
public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
{
	foreach (var item in source)
		if (predicate(item))
			yield return item;
}

// Usage:
EvenNumbers(10)
	.MyWhere(x => x > 4)
	.ForEach(x => Console.WriteLine(x));  // 6, 8, 10
```
