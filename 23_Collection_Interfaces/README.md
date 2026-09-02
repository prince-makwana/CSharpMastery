# Project 23: Collection Interfaces

## Overview
This project explores the **interface hierarchy** for working with collections in .NET: `IEnumerable<T>`, `ICollection<T>`, `IList<T>`, and `IQueryable<T>`. Understanding these interfaces is crucial for writing flexible, reusable code.

### Key Concepts
- **IEnumerable<T>:** Minimal iteration interface; deferred execution
- **ICollection<T>:** Adds size/mutability (Add, Remove, Count)
- **IList<T>:** Adds indexed access (O(1) or O(n) depending on implementation)
- **IQueryable<T>:** LINQ provider translation (e.g., SQL conversion)
- **Variance:** Covariance (out) for read-only, contravariance (in) for write-only

### Modern C# Features
- Generic interfaces (C# 2.0+)
- LINQ providers (C# 3.0+)
- Expression trees (C# 3.0+)
- Nullable reference types (C# 8.0+)
- Range and Index (C# 8.0+)

---

## The Interface Hierarchy

### 1. IEnumerable<T> (Most Abstract)

```csharp
public interface IEnumerable<T> : IEnumerable
{
	IEnumerator<T> GetEnumerator();  // Only method!
}

public interface IEnumerator<T> : IEnumerator
{
	T Current { get; }
	bool MoveNext();
}
```

**Characteristics:**
- **Most minimal** contract – just "iterate forward"
- **Read-only** – no mutation
- **Deferred execution** – values generated on-demand
- **Lazy evaluation** – LINQ operators chain without allocation
- **Variance:** `IEnumerable<out T>` is read-only covariant

**Time Complexity:**
| Operation | Time |
|-----------|------|
| GetEnumerator() | O(1) |
| MoveNext() | O(1) per item |
| Total iteration (N items) | O(N) |

**Example:**
```csharp
// Custom implementation
public class CountingEnumerator : IEnumerable<int>
{
	private int max;
	public CountingEnumerator(int max) => this.max = max;

	public IEnumerator<int> GetEnumerator()
	{
		for (int i = 0; i < max; i++)
			yield return i;
	}

	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();  // Non-generic
}

// Usage:
var counter = new CountingEnumerator(5);
foreach (int num in counter)  // Calls GetEnumerator()
	Console.WriteLine(num);   // 0, 1, 2, 3, 4
```

**When to use:**
- Returning results from methods
- Streaming large datasets
- Composing with LINQ operators

---

### 2. ICollection<T>

```csharp
public interface ICollection<T> : IEnumerable<T>
{
	int Count { get; }
	bool IsReadOnly { get; }

	void Add(T item);
	void Clear();
	bool Contains(T item);
	void CopyTo(T[] array, int arrayIndex);
	bool Remove(T item);
}
```

**Adds:**
- **Count:** O(1) or O(N) depending on source
- **Mutability:** Add, Remove, Clear
- **Search:** Contains (O(N) linear search by default)

**Implementations:**
- `List<T>`: Mutable, indexed, dynamic array
- `LinkedList<T>`: Mutable, node-based
- `HashSet<T>`: Mutable, unordered, no duplicates
- `Dictionary<K,V>.Values`: Read-only collection view

**Time Complexity:**
| Operation | List<T> | LinkedList<T> | HashSet<T> |
|-----------|---------|---------------|-----------|
| Count | O(1) | O(1) | O(1) |
| Add | O(1) amortized | O(1) | O(1) avg |
| Contains | O(N) | O(N) | O(1) avg |
| Remove | O(N) | O(N) | O(1) avg |

**When to use:**
- Working with finite, mutable collections
- APIs that may add/remove items
- Generic progress (not just iteration)

---

### 3. IList<T>

```csharp
public interface IList<T> : ICollection<T>
{
	T this[int index] { get; set; }  // Indexer

	int IndexOf(T item);
	void Insert(int index, T item);
	void RemoveAt(int index);
}
```

**Adds:**
- **Random Access:** O(1) for List<T>, O(N) for LinkedList<T>
- **Indexed Mutation:** Insert/RemoveAt at specific positions

**Implementations:**
- `List<T>`: O(1) indexing
- `LinkedList<T>`: O(N) indexing (must traverse)
- `Array`: O(1) indexing

**Time Complexity (List<T> only):**
| Operation | Time |
|-----------|------|
| this[index] get/set | O(1) |
| Insert(index, item) | O(N) – must shift subsequent items |
| RemoveAt(index) | O(N) – must shift subsequent items |

**Important Note:** Not all implementations have O(1) indexing!

```csharp
IList<int> list = new LinkedList<int> { 1, 2, 3 };
int first = list[0];  // O(N)! Must traverse from start
```

**When to use:**
- APIs requiring random access (algorithms, binary search)
- Position-based iteration
- Performance-sensitive scenarios requiring O(1) indexing

---

### 4. IQueryable<T> (LINQ Provider)

```csharp
public interface IQueryable<T> : IEnumerable<T>
{
	Expression Expression { get; }
	IQueryProvider Provider { get; }
	Type ElementType { get; }
}
```

**Purpose:** Allow LINQ operators to be **translated** (not executed in-process)

**Key Difference from IEnumerable<T>:**

| IEnumerable<T> | IQueryable<T> |
|---|---|
| Executes in-process (C#) | Translates to external query language (SQL, API, etc) |
| Deferred but local | Deferred and remote |
| No query inspection | Expression tree for inspection/optimization |
| Used by LINQ to Objects | Used by Entity Framework, LINQ to SQL |

**Example:**

```csharp
// IEnumerable: Local filtering (C#)
var inMemory = new List<Person> { /* ... */ }
	.Where(p => p.Age > 30);  // Executed by C#, all rows in RAM

// IQueryable: Remote filtering (SQL)
IQueryable<Person> sqlQuery = dbContext.People
	.Where(p => p.Age > 30);  // Translated to: SELECT * FROM People WHERE Age > 30
```

**How IQueryable Works:**

1. Build expression tree (Abstract Syntax Tree):
   ```csharp
   Where(p => p.Age > 30)
   // ↓ Becomes:
   // MethodCall(
   //   Method: Where<Person>
   //   Args: Lambda(p => BinaryOp(Property(p, "Age"), 30))
   // )
   ```

2. Provider inspects expression tree

3. Provider translates to target language (SQL, OData, etc)

4. Execute remotely, return results

**Time Complexity:**
- Expression building: O(k) where k = number of operators
- Remote execution: Depends on query engine (typically O(N) scan or O(log N) indexed)
- Network roundtrip: Add latency

**Implementations:**
- `DbSet<T>` (Entity Framework Core)
- `IAsyncQueryable<T>` (async queries)
- `IQueryable` over Azure, REST APIs, etc

**When to use:**
- Database/remote queries (Entity Framework)
- Pushing down filtering to data source
- Large datasets (avoid loading all to RAM)

---

## Interface Variance

### Covariance (output position, `out`)

```csharp
// IEnumerable<T> is covariant: out T
IEnumerable<Dog> dogs = new List<Dog>();
IEnumerable<Animal> animals = dogs;  // ✓ Allowed (Dog is-a Animal)
```

**Enables:** Assigning derived sequence to base sequence  
**Why:** Safe; only reading values

### Contravariance (input position, `in`)

```csharp
// Used in delegates like Func<in T, out TResult>
Action<Animal> animalAction = (a) => Console.WriteLine(a.Name);
Action<Dog> dogAction = animalAction;  // ✓ Allowed 
// (can pass any Dog as Animal)
```

**Enables:** Accepting derived types  
**Why:** Safe; Liskov substitution principle

---

## Real-World Scenarios

### Scenario 1: Generic Collection Parameter

```csharp
public class DataProcessor
{
	// Accept any collection (List, LinkedList, Set, etc)
	public void Process(ICollection<Person> people)
	{
		Console.WriteLine($"Processing {people.Count} people");
		foreach (var person in people)
			Console.WriteLine($"  {person.Name}");
	}
}

// Clients can pass different implementations:
var processor = new DataProcessor();
processor.Process(new List<Person> { /* ... */ });
processor.Process(new LinkedList<Person> { /* ... */ });
processor.Process(new HashSet<Person>(comparer) { /* ... */ });
```

**Benefit:** Loose coupling; client chooses implementation

### Scenario 2: IEnumerable for Streaming

```csharp
// Efficient memory for large files
public IEnumerable<string> ReadLogFile(string path)
{
	using (var reader = new StreamReader(path))
	{
		string line;
		while ((line = reader.ReadLine()) != null)
			yield return line;  // Stream, don't load all
	}
}

// Process 1GB file without RAM spike
var errors = ReadLogFile("huge.log")
	.Where(line => line.Contains("ERROR"))
	.Take(100);
```

### Scenario 3: IQueryable for Database

```csharp
// Entity Framework
public IQueryable<Order> GetHighValueOrders(decimal minAmount)
{
	return dbContext.Orders
		.Where(o => o.TotalAmount > minAmount)  // Deferred, not-executed
		.OrderByDescending(o => o.DateCreated);
}

// Consumer can further filter:
var recentOrders = GetHighValueOrders(1000)
	.Where(o => o.DateCreated > DateTime.Now.AddMonths(-1))
	.ToList();

// Entire query fused into single SQL: 
// SELECT * FROM Orders 
// WHERE TotalAmount > 1000 AND DateCreated > [date]
```

**Benefit:** All filtering happens at database (efficient)

### Scenario 4: Choosing Right Interface

```csharp
// Method 1: Only need to iterate once
public void DisplayPeople(IEnumerable<Person> people)
{
	foreach (var p in people)
		Console.WriteLine(p.Name);
}

// Method 2: Need to know count and iterate multiple times
public void AnalyzePeople(ICollection<Person> people)
{
	Console.WriteLine($"Total: {people.Count}");
	foreach (var p in people)
		Process(p);
	foreach (var p in people)
		Validate(p);
}

// Method 3: Need indexed access (binary search, etc)
public Person FindById(IList<Person> people, int id)
{
	int left = 0, right = people.Count - 1;
	while (left <= right)
	{
		int mid = (left + right) / 2;
		int cmp = people[mid].Id.CompareTo(id);
		if (cmp == 0) return people[mid];
		if (cmp < 0) left = mid + 1;
		else right = mid - 1;
	}
	return null;
}

// Method 4: Need to push filtering to database
public IQueryable<Order> GetFilteredOrders(decimal minAmount)
{
	return dbContext.Orders.Where(o => o.Amount > minAmount);
}
```

---

## Time Complexity Comparison

| Interface | Iteration | Count | Add | Remove | Index |
|-----------|-----------|-------|-----|--------|-------|
| **IEnumerable<T>** | O(N) | ✗ | ✗ | ✗ | ✗ |
| **ICollection<T>** | O(N) | O(1)* | O(1)‡ | O(N)‡ | ✗ |
| **IList<T>** (List) | O(N) | O(1) | O(1)§ | O(N) | O(1) |
| **IList<T>** (LinkedList) | O(N) | O(1) | O(1)§ | O(1)§ | O(N) |
| **IQueryable<T>** | Deferred | Deferred | N/A | N/A | Deferred |

*Can be O(N) for some implementations  
‡Depends on implementation  
§For nodes (add/remove at ends)  

---

## Interview Q&A

| Question | Answer |
|----------|--------|
| **Difference between IEnumerable and ICollection?** | IEnumerable is read-only iteration; ICollection adds Add/Remove and Count. |
| **When use IList instead of ICollection?** | When you need random access (indexing) or position-based insertion. |
| **Is IList always O(1) for indexing?** | No! Depends on implementation. List<T> is O(1), LinkedList<T> is O(N). |
| **What's IQueryable?** | Interface for LINQ providers; translates queries to external language (SQL). |
| **IEnumerable vs IQueryable?** | Enumerable = local execution (C#); Queryable = remote execution (translated query). |
| **When defer choosing concrete type?** | Accept interface (IEnumerable, ICollection, IList) → caller chooses implementation. |
| **What's covariance?** | Derived sequences assignable to base sequences (IEnumerable<Dog> → IEnumerable<Animal>). |
| **Performance: when to use IQueryable?** | When filtering large remote datasets (SQL); avoids loading all to RAM. |
| **Can LinkedList<T> be IList<T>?** | Yes, but O(N) indexing makes algorithms inefficient; prefer other structures. |

---

## SOLID Principles

- **D (Dependency Inversion):** Depend on interfaces, not concrete types
- **S (Single Responsibility):** Each interface = minimal needed contract
- **O (Open/Closed):** New implementations don't break interface

---

## Key Takeaways

✅ **IEnumerable<T>:** Minimal (read-only iteration), most flexible  
✅ **ICollection<T>:** Add/Remove, Count (finite, mutable)  
✅ **IList<T>:** Indexed access (but not all impls are O(1))  
✅ **IQueryable<T>:** Remote execution via expression trees  
✅ **Accept interfaces, return concrete types** (inversion principle)  
✅ **Variance:** Covariance (out) for reading, contravariance (in) for writing  

---

## Quick Reference

```csharp
// Iterate only → IEnumerable<T>
public void Display(IEnumerable<Item> items)
{
	foreach (var item in items)
		Console.WriteLine(item);
}

// Need Count and Mutate → ICollection<T>
public void Manage(ICollection<Item> items)
{
	Console.WriteLine($"Count: {items.Count}");
	items.Add(new Item());
}

// Need Random Access → IList<T>
public Item GetMiddle(IList<Item> items)
{
	return items[items.Count / 2];
}

// Need Remote Execution → IQueryable<T>
public IQueryable<Order> HighValue(IQueryable<Order> orders)
{
	return orders.Where(o => o.Amount > 1000);  // Translated!
}

// Use covariance for flexibility
IEnumerable<Dog> dogs = new List<Dog>();
IEnumerable<Animal> animals = dogs;  // Safe cast
```
