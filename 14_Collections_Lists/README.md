# Project 14: Collections - Lists

## Overview
Lists are fundamental ordered collections that dynamically grow and shrink. This project covers `List<T>` (equivalent to C++'s `std::vector`) and `LinkedList<T>` (equivalent to C++'s `std::list`), their methods, time complexities, and when to use each. Essential for managing ordered data efficiently.

---

## 1. List<T> Overview

### What is List<T>?
`List<T>` is a dynamic array that grows automatically. It implements `IList<T>` and provides fast random access but slower insertion/deletion at arbitrary positions.

```csharp
// Create and initialize
List<int> numbers = new List<int>();
List<string> names = new List<string> { "Alice", "Bob", "Charlie" };
List<int> range = new List<int>(10);  // Pre-allocate 10 capacity
```

**Internal Structure:** Dynamic array (resizes when full)
- Capacity: Current allocated space
- Count: Current number of elements

**Time Complexity:**
- Access by index: O(1)
- Append (amortized): O(1)
- Insert at arbitrary position: O(n)
- Remove: O(n)
- Search (unsorted): O(n)

---

## 2. List<T> Basic Operations

### Adding Elements

```csharp
var list = new List<int> { 1, 2, 3 };

// Add to end: O(1) amortized
list.Add(4);
list.Add(5);

// Add range: O(k) where k = number of items
list.AddRange(new[] { 6, 7, 8 });

// Insert at index: O(n - index)
list.Insert(0, 0);   // Insert at beginning: O(n)
list.Insert(2, 1.5); // Insert at middle: O(n/2)

Console.WriteLine(string.Join(", ", list));  // 0, 1, 2, 3, 4, 5, 6, 7, 8
```

**Time Complexity Analysis:**
- `Add()`: O(1) amortized (occasionally O(n) when capacity exceeded)
- `Insert()`: O(n - index) (must shift elements)
- `AddRange()`: O(k)

### Removing Elements

```csharp
var list = new List<int> { 1, 2, 3, 4, 5 };

// Remove by value: O(n)
list.Remove(3);       // Removes first occurrence of 3
Console.WriteLine(string.Join(", ", list));  // 1, 2, 4, 5

// Remove at index: O(n - index)
list.RemoveAt(0);     // Remove first (O(n))
list.RemoveAt(list.Count - 1);  // Remove last (O(1))

// Remove range: O(n)
list.RemoveRange(0, 2);  // Remove 2 items starting at index 0

// Clear all: O(n)
list.Clear();
```

### Accessing and Finding

```csharp
var list = new List<string> { "Alice", "Bob", "Charlie", "Alice" };

// Access by index: O(1)
string first = list[0];      // Alice
string last = list[list.Count - 1];  // Alice

// Count: O(1)
int count = list.Count;       // 4

// Contains (linear search): O(n)
bool has = list.Contains("Bob");  // true

// Find index: O(n)
int index = list.IndexOf("Alice");     // 0 (first occurrence)
int lastIndex = list.LastIndexOf("Alice");  // 3 (last occurrence)

// Find with predicate: O(n)
int evenIndex = list.FindIndex(s => s.Length == 3);  // 1 (length 3)
string found = list.Find(s => s.StartsWith("C"));     // Charlie
List<string> foundAll = list.FindAll(s => s.Contains("a"));  // Alice, Alice
```

**Time Complexity:**
- Index access: O(1)
- Contains/IndexOf: O(n)
- Find/FindAll: O(n)

---

## 3. List<T> Performance Characteristics

### Capacity vs Count

```csharp
var list = new List<int>();

// When capacity is exceeded, list grows (typically doubles)
for (int i = 0; i < 100; i++)
{
	list.Add(i);
	Console.WriteLine($"Count: {list.Count}, Capacity: {list.Capacity}");
}
```

### Growth Pattern
- Add 1st element: Capacity = 4
- Add 5th element: Capacity = 8
- Add 9th element: Capacity = 16
- Add 17th element: Capacity = 32
- ... (doubles each time capacity exceeded)

**Amortized O(1) for Add():**
```
Total operations = n + reallocation costs
Reallocation costs ≈ n/2 + n/4 + n/8 + ... ≈ n
Average cost per operation = n/n = O(1)
```

### Pre-allocating Capacity

```csharp
// Good: Know approximate size
var optimized = new List<int>(10000);
for (int i = 0; i < 10000; i++)
{
	optimized.Add(i);  // No reallocations
}

// Bad: Reallocates multiple times
var unoptimized = new List<int>();
for (int i = 0; i < 10000; i++)
{
	unoptimized.Add(i);  // ~14 reallocations
}
```

---

## 4. LinkedList<T> Overview

### What is LinkedList<T>?
`LinkedList<T>` is a doubly-linked list. Each node stores a reference to previous and next nodes. Provides efficient insertion/deletion but slower random access.

```csharp
// Create and initialize
LinkedList<int> linkedList = new LinkedList<int>();
linkedList.AddLast(1);
linkedList.AddLast(2);
linkedList.AddLast(3);

linkedList.AddFirst(0);  // Add at beginning

Console.WriteLine(string.Join(", ", linkedList));  // 0, 1, 2, 3
```

**Internal Structure:** Doubly-linked nodes
- Each node has Value, Next, Previous
- Head and Tail pointers

**Time Complexity:**
- Access by value: O(n) (must traverse)
- Insert at known position: O(1) (if you have the node)
- Insert by value: O(n) (must find position first)
- Remove: O(1) (if you have the node)
- Search: O(n)

---

## 5. LinkedList<T> Operations

### Adding Elements

```csharp
var list = new LinkedList<int> { 1, 3, 5 };

// Add at end: O(1)
LinkedListNode<int> node5 = list.AddLast(5);

// Add at beginning: O(1)
LinkedListNode<int> nodeFirst = list.AddFirst(0);

// Insert before/after node: O(1)
if (list.Find(3) is LinkedListNode<int> node3)
{
	// Insert 2 before 3: O(1) once we have the node
	list.AddBefore(node3, 2);

	// Insert 4 after 3: O(1)
	list.AddAfter(node3, 4);
}

Console.WriteLine(string.Join(", ", list));  // 0, 1, 2, 3, 4, 5, 5
```

### Removing Elements

```csharp
var list = new LinkedList<int> { 1, 2, 3, 4, 5 };

// Remove first: O(1)
list.RemoveFirst();

// Remove last: O(1)
list.RemoveLast();

// Remove by node: O(1)
if (list.Find(3) is LinkedListNode<int> node)
{
	list.Remove(node);  // O(1)
}

// Remove by value: O(n) (must find first)
list.Remove(2);

Console.WriteLine(string.Join(", ", list));  // 4
```

### Traversing

```csharp
var list = new LinkedList<string> { "A", "B", "C", "D" };

// Forward traversal: O(n)
for (var node = list.First; node != null; node = node.Next)
{
	Console.Write($"{node.Value} ");  // A B C D
}

// Backward traversal: O(n)
for (var node = list.Last; node != null; node = node.Previous)
{
	Console.Write($"{node.Value} ");  // D C B A
}

// Using foreach: O(n)
foreach (var value in list)
{
	Console.Write($"{value} ");  // A B C D
}
```

### Finding Nodes

```csharp
var list = new LinkedList<int> { 10, 20, 30, 20, 40 };

// Find first matching: O(n)
LinkedListNode<int> node = list.Find(20);
Console.WriteLine(node?.Value);  // 20 (first occurrence)

// Find last matching: O(n)
LinkedListNode<int> lastNode = list.FindLast(20);
Console.WriteLine(lastNode?.Value);  // 20 (last occurrence)
```

---

## 6. List<T> vs LinkedList<T>

### Performance Comparison

| Operation | List<T> | LinkedList<T> | Use Case |
|-----------|---------|---------------|----------|
| Access by index | O(1) | O(n) | List for random access |
| Add at end | O(1) amortized | O(1) | Both equally fast |
| Add at beginning | O(n) | O(1) | LinkedList for prepend |
| Insert at position | O(n) | O(n) first time, O(1) after | List if unknown, LinkedList if known |
| Remove from end | O(1) | O(1) | Same |
| Remove from beginning | O(n) | O(1) | LinkedList for dequeue |
| Search | O(n) | O(n) | Same |
| Memory | Contiguous array | Scattered nodes | List more cache-friendly |

### When to Use List<T>

```csharp
// ✓ Use List<T> when:

// 1. Random access is frequent
List<int> scores = new List<int> { 100, 95, 88, 92 };
int secondScore = scores[1];  // O(1) - cheap

// 2. Most operations are appends
var numbers = new List<int>();
for (int i = 0; i < 1000000; i++)
{
	numbers.Add(i);  // O(1) amortized
}

// 3. Need sorted access or binary search
List<int> sortedNumbers = new List<int> { 1, 3, 5, 7, 9 };
sortedNumbers.Sort();  // O(n log n)
int index = sortedNumbers.BinarySearch(5);  // O(log n)

// 4. Working with LINQ queries
var filtered = numbers.Where(n => n % 2 == 0).ToList();
```

**Memory Layout:** Continuous block
```
[0] [1] [2] [3] [4] ...
```

### When to Use LinkedList<T>

```csharp
// ✓ Use LinkedList<T> when:

// 1. Frequent insertions at known positions
var deque = new LinkedList<int>();
var nodeA = deque.AddLast(1);   // O(1)
var nodeB = deque.AddLast(3);   // O(1)
deque.AddBefore(nodeB, 2);      // O(1) - Insert 2 before 3

// 2. Implemented as a queue or deque
var queue = new LinkedList<string>();
queue.AddLast("First");   // O(1) - Enqueue
queue.AddLast("Second");  // O(1)
var removed = queue.First.Value;  // O(1) - Dequeue
queue.RemoveFirst();      // O(1)

// 3. Bidirectional traversal needed
var list = new LinkedList<int> { 1, 2, 3, 4, 5 };
for (var node = list.Last; node != null; node = node.Previous)
	Console.WriteLine(node.Value);  // O(n) traversal both directions

// 4. Frequent removals from middle
var data = new LinkedList<int> { 1, 2, 3, 4, 5 };
var node = data.Find(3);
data.Remove(node);  // O(1) once you have the node
```

**Memory Layout:** Scattered nodes
```
[1]→ [2]→ [3]→ [4]→ [5]→ null
↑                       ↑
Head                   Tail
```

---

## 7. Common List<T> Methods

### Sorting and Searching

```csharp
var numbers = new List<int> { 5, 2, 8, 1, 9 };

// Sort: O(n log n)
numbers.Sort();  // 1, 2, 5, 8, 9

// Sort descending: O(n log n)
numbers.Sort((a, b) => b.CompareTo(a));  // 9, 8, 5, 2, 1

// Reverse: O(n)
numbers.Reverse();

// Binary search (requires sorted): O(log n)
int index = numbers.BinarySearch(5);  // Returns index if found

// Get range: O(k)
List<int> sublist = numbers.GetRange(1, 3);  // Items at indices 1-3
```

### Transformations

```csharp
var numbers = new List<int> { 1, 2, 3, 4, 5 };

// ConvertAll: O(n)
List<string> stringNumbers = numbers.ConvertAll(n => n.ToString());

// ForEach: O(n)
numbers.ForEach(n => Console.WriteLine(n));

// TrueForAll: O(n)
bool allPositive = numbers.TrueForAll(n => n > 0);  // true

// Exists: O(n)
bool hasEven = numbers.Exists(n => n % 2 == 0);  // true
```

---

## 8. Practical Examples

### Example 1: Simple Todo List

```csharp
public class TodoList
{
	private List<string> tasks = new();

	public void AddTask(string task)  // O(1) amortized
	{
		tasks.Add(task);
	}

	public void CompleteFirstTask()  // O(n)
	{
		if (tasks.Count > 0)
			tasks.RemoveAt(0);  // Expensive! Consider LinkedList
	}

	public void ListAll()  // O(n)
	{
		foreach (var task in tasks)
			Console.WriteLine($"- {task}");
	}
}
```

### Example 2: Leaderboard with Sorting

```csharp
public class Player
{
	public string Name { get; set; }
	public int Score { get; set; }
}

public class Leaderboard
{
	private List<Player> players = new();

	public void AddPlayer(string name, int score)  // O(1)
	{
		players.Add(new Player { Name = name, Score = score });
	}

	public void PrintRanking()  // O(n log n)
	{
		players.Sort((a, b) => b.Score.CompareTo(a.Score));

		for (int i = 0; i < players.Count; i++)
			Console.WriteLine($"#{i + 1}: {players[i].Name} - {players[i].Score}");
	}

	public Player GetTopPlayer()  // O(n log n) + O(1)
	{
		players.Sort((a, b) => b.Score.CompareTo(a.Score));
		return players[0];
	}
}
```

### Example 3: Implementing a Queue with LinkedList

```csharp
public class Queue<T>
{
	private LinkedList<T> items = new();

	public void Enqueue(T item)  // O(1)
	{
		items.AddLast(item);
	}

	public T Dequeue()  // O(1)
	{
		if (items.Count == 0)
			throw new InvalidOperationException("Queue is empty");

		T value = items.First.Value;
		items.RemoveFirst();
		return value;
	}

	public int Count => items.Count;  // O(1)
}
```

---

## 9. LINQ with Collections

### LINQ with List<T>

```csharp
List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// Filter: O(n)
var evens = numbers.Where(n => n % 2 == 0).ToList();

// Map: O(n)
var doubled = numbers.Select(n => n * 2).ToList();

// Sort: O(n log n)
var sorted = numbers.OrderByDescending(n => n).ToList();

// Aggregate: O(n)
int sum = numbers.Sum();
int max = numbers.Max();
double average = numbers.Average();

// Take/Skip: O(k)
var first5 = numbers.Take(5).ToList();
var skipFirst3 = numbers.Skip(3).ToList();

// Count matches: O(n)
int evenCount = numbers.Count(n => n % 2 == 0);
```

### LINQ with LinkedList<T>

```csharp
LinkedList<int> numbers = new LinkedList<int> { 1, 2, 3, 4, 5 };

// Same LINQ operations, but slower for most:
var evens = numbers.Where(n => n % 2 == 0).ToList();  // O(n)
var doubled = numbers.Select(n => n * 2).ToList();    // O(n)

// Note: LINQ converts to List<T> anyway, so prefer List<T> if using LINQ
```

---

## 10. List<T> Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Add (at end) | O(1) amortized |
| Add (at beginning) | O(n) |
| Add (at position i) | O(n - i) |
| Remove (from end) | O(1) |
| Remove (from beginning) | O(n) |
| Remove (at position i) | O(n - i) |
| Access `list[i]` | O(1) |
| Contains | O(n) |
| IndexOf | O(n) |
| Sort | O(n log n) |
| Binary Search | O(log n) |
| Reverse | O(n) |
| Clear | O(1) |
| Count | O(1) |
| Capacity | O(1) |

## Key Takeaways

1. **List<T>** = fast random access, slow insertion/deletion at arbitrary positions
2. **LinkedList<T>** = slow random access, fast insertion/deletion with known nodes
3. **Amortized O(1)** for List.Add() accounts for occasional reallocations
4. **Use List<T>** by default; LinkedList<T> for specific queue/deque use cases
5. **LINQ queries** work with both, but typically convert to List<T>
6. **Memory efficiency:** List<T> is contiguous (cache-friendly); LinkedList<T> is scattered
7. **Pre-allocate** List capacity if you know approximate size

