# Project 22: LINQ Basics

## Overview
**LINQ (Language Integrated Query)** provides a unified syntax for querying various data sources (collections, databases, XML). This project covers **method syntax** vs **query syntax**, and the most essential operators: Where, Select, OrderBy, GroupBy, Aggregate, and SelectMany.

### Key Concepts
- **Query Syntax (SQL-like):** from/where/select/orderby statements
- **Method Syntax (fluent):** `.Where().Select().OrderBy()` chaining
- **Deferred Execution:** LINQ operators don't run until enumeration (lazy)
- **Composition:** Chain multiple operators for complex transformations
- **Standard Query Operators:** Where, Select, OrderBy, GroupBy, Aggregate, SelectMany (and 40+ others)

### Modern C# Features
- Lambda expressions (C# 3.0+)
- Expression trees (C# 3.0+)
- Async LINQ (C# 5.0+)
- PLINQ (Parallel LINQ, C# 4.0+)
- Nullable reference types (C# 8.0+)

---

## Query Syntax vs. Method Syntax

### Query Syntax (Declarative, SQL-like)

```csharp
var query = from person in people
			where person.Age > 30
			orderby person.Name
			select new { person.Name, person.Age };
```

**Characteristics:**
- Reads like SQL
- Easier to teach to SQL developers
- Limited operator support (compiler transforms to method calls)
- Syntactic sugar only

### Method Syntax (Imperative, Fluent)

```csharp
var query = people
	.Where(p => p.Age > 30)
	.OrderBy(p => p.Name)
	.Select(p => new { p.Name, p.Age });
```

**Characteristics:**
- Functional/fluent style
- All operators available
- More powerful (can nest, compose)
- Preferred in modern code

### Equivalence

Both compile to **identical IL code**. Query syntax is purely syntactic sugar:

```csharp
// Query syntax
from x in list where x > 5 select x * 2

// ↓ Compiler transforms to ↓

// Method syntax
list.Where(x => x > 5).Select(x => x * 2)
```

---

## The Six Core LINQ Operators

### 1. Where (Filter)

**Purpose:** Include items matching a condition  
**Time Complexity:** O(N) – must examine all items  
**Returns:** `IEnumerable<T>`

```csharp
// Query syntax
var adults = from p in people where p.Age >= 18 select p;

// Method syntax
var adults = people.Where(p => p.Age >= 18);

// Lazy: query is NOT executed until enumeration
var query = people.Where(p => p.Age >= 18);  // No work yet
foreach (var person in query)  // Work happens here
	Console.WriteLine(person.Name);
```

**Time Complexity:** O(N) for filtering N items, but **lazy** – only processes items used

### 2. Select (Transform)

**Purpose:** Transform each item to a new shape  
**Time Complexity:** O(N) – one transformation per item  
**Returns:** `IEnumerable<TResult>`

```csharp
// Extract specific fields
var names = people.Select(p => p.Name);

// Create anonymous objects
var simplified = people.Select(p => new { p.Name, p.Age });

// Flatten (with SelectMany, see below)
```

**Lazy:** Yes; transformations only happen on enumeration

**Example:**
```csharp
var ages = people.Select(p => p.Age);  // IEnumerable<int>
var doubled = ages.Select(x => x * 2);  // Transform each age
```

### 3. OrderBy (Sort)

**Purpose:** Sort items by key  
**Time Complexity:** O(N log N) – requires full enumeration  
**Returns:** `IOrderedEnumerable<T>`

```csharp
// Single key
var sorted = people.OrderBy(p => p.Name);  // Ascending

// Multiple keys
var complex = people
	.OrderBy(p => p.Department)      // Primary sort
	.ThenBy(p => p.Salary);          // Secondary sort

// Descending
var descending = people.OrderByDescending(p => p.Age);
```

**Important:** OrderBy is **NOT lazy** – must sort everything upfront

### 4. GroupBy (Aggregate by Key)

**Purpose:** Group items by key  
**Time Complexity:** O(N) – one pass over data  
**Returns:** `IEnumerable<IGrouping<TKey, T>>`

```csharp
// Simple grouping
var byDept = people.GroupBy(p => p.Department);

// Result structure:
// foreach (var group in byDept)  // IGrouping<string, Person>
// {
//     string dept = group.Key;   // The group key ("Sales", "IT", etc)
//     foreach (var person in group)  // Items in this group
//         Console.WriteLine(person.Name);
// }

// With transformation
var deptList = people
	.GroupBy(p => p.Department)
	.Select(g => new 
	{ 
		Department = g.Key, 
		Count = g.Count(), 
		AvgSalary = g.Average(p => p.Salary) 
	});
```

**Lazy:** Yes, but `Count()` forces evaluation of that group

### 5. Aggregate (Combine into Single Value)

**Purpose:** Reduce collection to single value (sum, product, min, max)  
**Time Complexity:** O(N) – single pass  
**Returns:** Scalar value

```csharp
// Sum, Count, Average, Min, Max
int total = numbers.Sum();                    // Add all
int count = numbers.Count();                  // Total items
double avg = numbers.Average();               // Mean
int max = numbers.Max();                      // Largest

// Custom aggregation (fold/reduce)
int product = numbers.Aggregate(1, (acc, x) => acc * x);  // Multiply all

// Complex example
string csv = people.Aggregate(
	"",  // Initial accumulator
	(csv, person) => csv + person.Name + ", "  // Build string
).TrimEnd(',', ' ');
```

**Not lazy:** Must process all items to compute aggregate

### 6. SelectMany (Flatten)

**Purpose:** Flatten nested collections into single sequence  
**Time Complexity:** O(total items across all sub-collections)  
**Returns:** `IEnumerable<TResult>`

```csharp
// Flatten List<List<int>> → IEnumerable<int>
var nested = new[] 
{ 
	new[] { 1, 2, 3 }, 
	new[] { 4, 5 } 
};
var flat = nested.SelectMany(arr => arr);  // 1, 2, 3, 4, 5

// More realistic: Orders containing Items
var allItems = orders
	.SelectMany(o => o.Items)
	.ToList();

// Query syntax equivalent (join-like)
var query = from order in orders
			from item in order.Items
			select item;
```

**Lazy:** Yes; items yielded as they're encountered in traversal

---

## Real-World Scenarios

### Scenario 1: Employee Analysis
```csharp
var report = employees
	.Where(e => e.Salary > 50000)
	.GroupBy(e => e.Department)
	.Select(g => new
	{
		Department = g.Key,
		Count = g.Count(),
		AvgSalary = g.Average(e => e.Salary),
		Employees = g.OrderByDescending(e => e.Salary)
	})
	.OrderByDescending(x => x.AvgSalary);
```

### Scenario 2: Word Frequency (Aggregate)
```csharp
string text = "the quick brown fox jumps over the lazy dog";
var frequency = text
	.Split(' ')
	.GroupBy(word => word)
	.Select(g => new { Word = g.Key, Count = g.Count() })
	.OrderByDescending(x => x.Count);
```

### Scenario 3: Nested Data (SelectMany)
```csharp
// Get all book titles from all libraries
var allBooks = libraries
	.SelectMany(lib => lib.Branches)
	.SelectMany(branch => branch.Books)
	.Select(book => book.Title)
	.Distinct();
```

### Scenario 4: Custom Aggregation
```csharp
// Calculate running balance
var balances = transactions
	.OrderBy(t => t.Date)
	.Aggregate(
		new List<(DateTime, decimal)>(),
		(list, transaction) =>
		{
			decimal prev = list.Count == 0 ? 0 : list.Last().Item2;
			list.Add((transaction.Date, prev + transaction.Amount));
			return list;
		}
	);
```

---

## Deferred Execution (Lazy Evaluation)

### Key Principle
LINQ operators return `IEnumerable<T>`, which **doesn't execute until enumerated**.

```csharp
var query = numbers
	.Where(x => { Console.WriteLine($"Checking {x}"); return x > 5; })
	.Select(x => { Console.WriteLine($"Doubling {x}"); return x * 2; });

// Nothing printed yet! Deferred.

Console.WriteLine("Starting iteration...");
foreach (var item in query)
	Console.WriteLine($"Result: {item}");

// Output:
// Starting iteration...
// Checking 1
// Checking 2
// ...
// Checking 6
// Doubling 6
// Result: 12
// (repeats for each item)
```

### Forcing Evaluation

Use `.ToList()`, `.ToArray()`, or aggregates:

```csharp
var query = people.Where(p => p.Age > 30);  // Deferred
var list = query.ToList();                   // Executed now, cached
```

### Trade-offs

| Deferred (Lazy) | Forced (Eager) |
|-----------------|----------------|
| Low memory (streaming) | High memory (all in RAM) |
| Good for filtering/first-N | Good for sorting (needs all) |
| Can't iterate twice efficiently | Iterate multiple times free |

---

## Time Complexity Summary

| Operator | Complexity | Lazy? | Notes |
|----------|-----------|-------|-------|
| **Where** | O(N) | Yes | Single pass filter |
| **Select** | O(N) | Yes | Single pass transform |
| **OrderBy** | O(N log N) | No | Must see all items |
| **GroupBy** | O(N) | Yes* | Yes, but groups on first access |
| **Take/First** | O(K) | Yes | Only examines K items |
| **Aggregate** | O(N) | No | Requires all items |
| **SelectMany** | O(total) | Yes | Linear to total items |
| **Distinct** | O(N) | No | Needs hashset of all |
| **Join** | O(N) | No | Builds hash from right side |

*GroupBy is lazy on enumeration of groups, but not-lazy on creation

---

## Interview Q&A

| Question | Answer |
|----------|--------|
| **What is LINQ?** | Unified query API for any data source (collections, DB, XML); uses deferred execution via `IEnumerable<T>`. |
| **Query vs Method syntax?** | Query is SQL-like declarative syntax; method is fluent imperative. Both compile to identical code. |
| **Why defer execution?** | Efficiency: only compute what's used; streaming large data without RAM pile-up. |
| **What's deferred execution?** | LINQ operators return `IEnumerable<T>` but don't run until enumeration (foreach, .ToList(), etc). |
| **When does GroupBy execute?** | Grouping happens on first enumeration of groups; results are cached after that. |
| **OrderBy is not lazy?** | Correct; must examine all items to sort, so O(N log N). |
| **What's SelectMany?** | Flattens nested collections; `collection.SelectMany(x => x.SubItems)` → single stream. |
| **Performance: LINQ vs loop?** | LINQ is usually faster (optimized enumerators); always profile, not assume. |
| **Aggregate vs ForEach?** | Aggregate is lazy (returns result); ForEach is eager side-effect (void). |

---

## SOLID Principles

- **S:** Each operator has single responsibility (filter, transform, etc)
- **O:** Operators compose without modification
- **I:** IEnumerable<T> interface is simple, extensible
- **D:** Depend on IEnumerable<T>, not List<T> / array

---

## Key Takeaways

✅ **Query vs Method syntax:** Equivalent; choose for readability  
✅ **Deferred execution:** Don't assume LINQ runs immediately  
✅ **Six core operators:** Where, Select, OrderBy, GroupBy, Aggregate, SelectMany  
✅ **Time complexity:** Varies; OrderBy O(N log N), most others O(N)  
✅ **Lazy = efficiency:** Streaming, first-N, partial enumerations  
✅ **Composability:** Chain operators without intermediate collections  

---

## Quick Reference

```csharp
// Where: Filter
list.Where(x => x > 5)

// Select: Transform
list.Select(x => x * 2)

// OrderBy: Sort
list.OrderBy(x => x)
	.ThenBy(x => x.Name)

// GroupBy: Aggregate by key
list.GroupBy(x => x.Category)
	.Select(g => new { Key = g.Key, Count = g.Count() })

// Aggregate: Reduce to single value
list.Aggregate((acc, x) => acc + x)  // Sum all

// SelectMany: Flatten
nested.SelectMany(x => x.SubItems)

// Combining: Complex query
var result = data
	.Where(x => x.IsActive)
	.GroupBy(x => x.Type)
	.Select(g => new { Type = g.Key, Count = g.Count() })
	.OrderByDescending(x => x.Count)
	.First();
```
