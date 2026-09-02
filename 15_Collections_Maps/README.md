# Project 15: Collections - Maps (Dictionaries)

## Overview
Maps (dictionaries) are key-value collections that provide efficient lookup by key. This project covers `Dictionary<K,V>` (equivalent to C++'s `std::unordered_map`) and `SortedDictionary<K,V>` (equivalent to C++'s `std::map`), their methods, performance characteristics, and when to use each. Essential for fast data retrieval and counting/grouping operations.

---

## 1. Dictionary<K,V> Overview

### What is Dictionary<K,V>?
`Dictionary<K,V>` is a hash table-based collection storing key-value pairs. It provides fast lookups, insertions, and deletions by key.

```csharp
// Create and initialize
Dictionary<string, int> ages = new Dictionary<string, int>();
ages["Alice"] = 30;
ages["Bob"] = 25;

// Initialize with values
Dictionary<int, string> numberNames = new Dictionary<int, string>
{
	{ 1, "One" },
	{ 2, "Two" },
	{ 3, "Three" }
};

// Add from pairs
Dictionary<string, double> prices = new Dictionary<string, double>
{
	["Apple"] = 1.50,
	["Banana"] = 0.50,
	["Orange"] = 1.00
};
```

**Internal Structure:** Hash table with collision handling (chaining or open addressing)

**Time Complexity:**
- Add: O(1) average, O(n) worst case (hash collision)
- Remove: O(1) average, O(n) worst case
- Lookup: O(1) average, O(n) worst case
- Iteration: O(n + capacity)

---

## 2. Dictionary<K,V> Basic Operations

### Adding and Updating

```csharp
var dict = new Dictionary<string, int>();

// Add via Add method: O(1) avg
dict.Add("Apple", 5);
dict.Add("Banana", 3);

// Add via indexer: O(1) avg (updates if exists)
dict["Orange"] = 2;
dict["Apple"] = 6;  // Update: overwrites 5

// TryAdd (C# 9.0+): O(1) avg (returns false if key exists)
bool added = dict.TryAdd("Grape", 4);  // true
bool added2 = dict.TryAdd("Apple", 10); // false (key exists)

Console.WriteLine(string.Join(", ", dict.Select(kvp => $"{kvp.Key}:{kvp.Value}")));
```

### Removing Elements

```csharp
var dict = new Dictionary<string, int> { ["A"] = 1, ["B"] = 2, ["C"] = 3 };

// Remove by key: O(1) avg
bool removed = dict.Remove("A");  // true, removes A:1
bool notFound = dict.Remove("Z");  // false, Z not in dict

// Remove all (clear): O(n)
dict.Clear();

Console.WriteLine($"Count: {dict.Count}");  // 0
```

### Accessing and Lookups

```csharp
var dict = new Dictionary<string, int> { ["Alice"] = 30, ["Bob"] = 25, ["Charlie"] = 35 };

// Direct access via indexer: O(1) avg
int aliceAge = dict["Alice"];  // 30

// Safe access with TryGetValue: O(1) avg (recommended)
if (dict.TryGetValue("Alice", out int age))
{
	Console.WriteLine($"Alice is {age}");
}
else
{
	Console.WriteLine("Alice not found");
}

// ContainsKey: O(1) avg
bool hasAlice = dict.ContainsKey("Alice");  // true

// ContainsValue: O(n) (must scan all)
bool has30 = dict.ContainsValue(30);  // true

// Get count: O(1)
int count = dict.Count;  // 3

// Check if empty: O(1)
bool empty = dict.Count == 0;
```

**Best Practice:** Always use `TryGetValue` instead of catching exceptions.

```csharp
// ❌ Bad: Creates exception for missing keys
try
{
	int value = dict["NonExistent"];  // Throws KeyNotFoundException
}
catch (KeyNotFoundException) { }

// ✓ Good: Efficient, no exceptions
if (dict.TryGetValue("NonExistent", out int value))
{
	Console.WriteLine(value);
}
```

---

## 3. Dictionary<K,V> Collision Handling

### Hash Function Quality

```csharp
var dict = new Dictionary<string, int>();

// Good: Well-distributed hash function (like string.GetHashCode in .NET 6+)
dict["abc"] = 1;    // Hash: 123456
dict["bca"] = 2;    // Hash: 234567 (different)
dict["cab"] = 3;    // Hash: 345678 (different)

// All different buckets: O(1) per operation

// Hash collision example (rare with good hash function)
// If hash("abc") == hash("xyz"), both map to same bucket
// Dictionary uses chaining: bucket stores list of key-value pairs
// Lookup requires checking all items in that bucket: O(k) where k = items in bucket
```

### Load Factor

```csharp
// Dictionary automatically resizes when load factor exceeds threshold (typically 0.75)
var dict = new Dictionary<string, int>();

// Adding many items triggers resize (rehash)
for (int i = 0; i < 1000; i++)
{
	dict[$"Key{i}"] = i;  // O(1) average, O(n) during rehash
}

// Resize happens automatically, but rare rehashes keep O(1) amortized
```

---

## 4. Iterating Over Dictionaries

### Iterating Keys and Values

```csharp
var dict = new Dictionary<string, int> { ["A"] = 1, ["B"] = 2, ["C"] = 3 };

// Iterate key-value pairs: O(n)
foreach (var kvp in dict)
{
	Console.WriteLine($"{kvp.Key}: {kvp.Value}");  // A: 1, B: 2, C: 3
}

// Iterate keys only: O(n)
foreach (var key in dict.Keys)
{
	Console.WriteLine(key);  // A, B, C
}

// Iterate values only: O(n)
foreach (var value in dict.Values)
{
	Console.WriteLine(value);  // 1, 2, 3
}

// Keys and Values are views (O(1) to get, O(n) to enumerate)
ICollection<string> keys = dict.Keys;
ICollection<int> values = dict.Values;
```

---

## 5. SortedDictionary<K,V> Overview

### What is SortedDictionary<K,V>?
`SortedDictionary<K,V>` maintains keys in sorted order using a Red-Black Tree. Slower than `Dictionary<K,V>` but provides ordered iteration.

```csharp
// Create and initialize
var sorted = new SortedDictionary<int, string>
{
	{ 3, "Three" },
	{ 1, "One" },
	{ 2, "Two" }
};

// Keys are automatically sorted
foreach (var kvp in sorted)
{
	Console.WriteLine($"{kvp.Key}: {kvp.Value}");  // 1:One, 2:Two, 3:Three
}
```

**Internal Structure:** Red-Black Tree (balanced binary search tree)

**Time Complexity:**
- Add: O(log n)
- Remove: O(log n)
- Lookup: O(log n)
- Iteration: O(n)

---

## 6. SortedDictionary<K,V> Operations

### Adding and Accessing

```csharp
var sorted = new SortedDictionary<string, int>();

// Add: O(log n)
sorted["Charlie"] = 3;
sorted["Alice"] = 1;
sorted["Bob"] = 2;

// Keys are sorted alphabetically
Console.WriteLine(string.Join(", ", sorted.Keys));  // Alice, Bob, Charlie

// Lookup: O(log n)
if (sorted.TryGetValue("Bob", out int value))
{
	Console.WriteLine($"Bob: {value}");  // Bob: 2
}

// Remove: O(log n)
sorted.Remove("Bob");
```

### Range Queries

```csharp
var sorted = new SortedDictionary<int, string>();
for (int i = 1; i <= 10; i++)
	sorted[i] = $"Value{i}";

// Get all keys from 3 to 7: O(k) where k = number of matching keys
var range = sorted.Where(kvp => kvp.Key >= 3 && kvp.Key <= 7).ToList();
foreach (var kvp in range)
	Console.WriteLine($"{kvp.Key}: {kvp.Value}");
```

---

## 7. Dictionary<K,V> vs SortedDictionary<K,V>

### Performance Comparison

| Operation | Dictionary<K,V> | SortedDictionary<K,V> | Use Case |
|-----------|-----------------|----------------------|----------|
| Add | O(1) avg | O(log n) | Dictionary for bulk adds |
| Remove | O(1) avg | O(log n) | Dictionary for bulk removes |
| Lookup | O(1) avg | O(log n) | Dictionary for many lookups |
| Iteration | O(n) unordered | O(n) sorted | SortedDict if order matters |
| Range query | O(n) | O(k + log n) | SortedDict for ranges |
| Memory | Lower (compact) | Higher (tree overhead) | Dictionary for memory |

### When to Use Dictionary<K,V>

```csharp
// ✓ Use Dictionary<K,V> when:

// 1. Performance is critical
var cache = new Dictionary<string, object>();
for (int i = 0; i < 1000000; i++)
{
	cache[$"Key{i}"] = i;  // O(1) - very fast
}

// 2. Order doesn't matter
var userScores = new Dictionary<string, int>
{
	["Alice"] = 100,
	["Bob"] = 95,
	["Charlie"] = 88
};
foreach (var user in userScores)  // Insertion order (unordered)
	Console.WriteLine(user.Key);

// 3. Key lookups are frequent
var wordFreq = new Dictionary<string, int>();
foreach (string word in document)
{
	if (wordFreq.TryGetValue(word, out int count))
		wordFreq[word] = count + 1;
	else
		wordFreq[word] = 1;
}

// 4. Storing cache/memoization
var memo = new Dictionary<int, long>();  // Cache fibonacci results
```

### When to Use SortedDictionary<K,V>

```csharp
// ✓ Use SortedDictionary<K,V> when:

// 1. Keys need to be sorted
var events = new SortedDictionary<DateTime, string>();
events[new DateTime(2024, 1, 15)] = "Event A";
events[new DateTime(2024, 1, 10)] = "Event B";
events[new DateTime(2024, 1, 20)] = "Event C";

foreach (var evt in events)  // Sorted by date
	Console.WriteLine($"{evt.Key:yyyy-MM-dd}: {evt.Value}");

// 2. Range queries needed
var scores = new SortedDictionary<int, string>();
for (int i = 0; i < 100; i++)
	scores[i] = $"Score_{i}";

// Find all scores between 40 and 60
var range = scores.Where(kvp => kvp.Key >= 40 && kvp.Key <= 60);

// 3. Need min/max efficiently
var pricesDict = new SortedDictionary<decimal, int>();
decimal minPrice = pricesDict.Keys.First();    // O(log n)
decimal maxPrice = pricesDict.Keys.Last();     // O(log n)

// 4. Sorted iteration required
var leaderboard = new SortedDictionary<int, string>();  // Sort by score
leaderboard[1000] = "Alice";
leaderboard[950] = "Bob";
leaderboard[900] = "Charlie";

foreach (var entry in leaderboard.Reverse())  // Top scores first
	Console.WriteLine(entry.Value);
```

---

## 8. Dictionary<K,V> With Different Key Types

### Simple Key Types

```csharp
// String keys
var stringDict = new Dictionary<string, int> { ["Hello"] = 1 };

// Integer keys
var intDict = new Dictionary<int, string> { [42] = "Answer" };

// Enum keys
public enum Color { Red, Green, Blue }
var colorDict = new Dictionary<Color, string> 
{ 
	[Color.Red] = "#FF0000",
	[Color.Green] = "#00FF00",
	[Color.Blue] = "#0000FF"
};
```

### Custom Key Types

```csharp
public class Person
{
	public string Name { get; set; }
	public int Age { get; set; }

	// For Dictionary to work, must override GetHashCode() and Equals()
	public override int GetHashCode() => Name.GetHashCode() ^ Age.GetHashCode();

	public override bool Equals(object obj)
	{
		return obj is Person p && p.Name == Name && p.Age == Age;
	}
}

// ✓ Custom type as key (if properly implemented)
var personDict = new Dictionary<Person, string>();
var person1 = new Person { Name = "Alice", Age = 30 };
personDict[person1] = "ID001";

// ⚠ Warning: If Person is mutable, changing properties breaks the dictionary
person1.Age = 31;  // Bad: hash code changed, lookup will fail!
```

**Best Practice:** Use immutable types as keys (string, int, enum, etc.)

---

## 9. Practical Examples

### Example 1: Word Frequency Counter

```csharp
public class WordCounter
{
	public Dictionary<string, int> Count(string text)
	{
		var frequencies = new Dictionary<string, int>();

		var words = text.ToLower().Split(' ');
		foreach (var word in words)
		{
			if (frequencies.TryGetValue(word, out int count))
				frequencies[word] = count + 1;
			else
				frequencies[word] = 1;
		}

		return frequencies;
	}

	// Using GetValueOrDefault (C# 8.0+)
	public Dictionary<string, int> CountWithGetValueOrDefault(string text)
	{
		var frequencies = new Dictionary<string, int>();

		foreach (var word in text.ToLower().Split(' '))
		{
			frequencies[word] = frequencies.GetValueOrDefault(word) + 1;  // O(1)
		}

		return frequencies;
	}
}

// Usage
var counter = new WordCounter();
var freq = counter.Count("the quick brown fox jumps over the lazy dog");
foreach (var kvp in freq.OrderByDescending(x => x.Value))
	Console.WriteLine($"{kvp.Key}: {kvp.Value}");
```

**Time Complexity:** O(n) where n = number of words

### Example 2: Phone Book with SortedDictionary

```csharp
public class PhoneBook
{
	private SortedDictionary<string, string> contacts = new();

	public void AddContact(string name, string phone)  // O(log n)
	{
		contacts[name] = phone;
	}

	public string LookupPhone(string name)  // O(log n)
	{
		return contacts.TryGetValue(name, out var phone) ? phone : null;
	}

	public void PrintAllContacts()  // O(n)
	{
		Console.WriteLine("=== Phone Book ===");
		foreach (var kvp in contacts)
			Console.WriteLine($"{kvp.Key}: {kvp.Value}");
	}

	// Find all contacts starting with 'A'
	public List<string> FindByPrefix(string prefix)  // O(n)
	{
		return contacts.Keys
			.Where(name => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
			.ToList();
	}
}

// Usage
var book = new PhoneBook();
book.AddContact("Alice", "555-0001");
book.AddContact("Bob", "555-0002");
book.AddContact("Charlie", "555-0003");
book.PrintAllContacts();  // Alphabetically sorted
```

### Example 3: LRU Cache with Dictionary

```csharp
public class LRUCache
{
	private Dictionary<int, int> cache;
	private LinkedList<int> lru;
	private Dictionary<int, LinkedListNode<int>> positions;
	private int capacity;

	public LRUCache(int capacity)
	{
		this.capacity = capacity;
		cache = new Dictionary<int, int>(capacity);
		lru = new LinkedList<int>();
		positions = new Dictionary<int, LinkedListNode<int>>(capacity);
	}

	public int Get(int key)  // O(1)
	{
		if (!cache.TryGetValue(key, out int value))
			return -1;

		// Move to end (most recently used)
		lru.Remove(positions[key]);
		var node = lru.AddLast(key);
		positions[key] = node;

		return value;
	}

	public void Put(int key, int value)  // O(1)
	{
		if (cache.ContainsKey(key))
		{
			cache[key] = value;
			lru.Remove(positions[key]);
		}
		else if (cache.Count == capacity)
		{
			// Remove least recently used
			int lruKey = lru.First.Value;
			lru.RemoveFirst();
			cache.Remove(lruKey);
			positions.Remove(lruKey);
		}

		var node = lru.AddLast(key);
		positions[key] = node;
		cache[key] = value;
	}
}

// Usage
var lru = new LRUCache(capacity: 3);
lru.Put(1, 1);   // Cache: [1]
lru.Put(2, 2);   // Cache: [1, 2]
lru.Put(3, 3);   // Cache: [1, 2, 3]
lru.Get(1);      // Cache: [2, 3, 1] - 1 becomes most recent
lru.Put(4, 4);   // Cache: [3, 1, 4] - 2 evicted (least recent)
```

---

## 10. Dictionary with LINQ

### Querying Dictionaries

```csharp
var scores = new Dictionary<string, int>
{
	["Alice"] = 95,
	["Bob"] = 87,
	["Charlie"] = 92,
	["Diana"] = 88
};

// Filter by value: O(n)
var topScores = scores.Where(kvp => kvp.Value >= 90).ToDictionary(x => x.Key, x => x.Value);

// Map values: O(n)
var percentages = scores.ToDictionary(kvp => kvp.Key, kvp => $"{kvp.Value}%");

// Sort by value: O(n log n)
var sorted = scores.OrderByDescending(kvp => kvp.Value);
foreach (var kvp in sorted)
	Console.WriteLine($"{kvp.Key}: {kvp.Value}");

// Get top N: O(n log n) or O(n) with OrderBy
var top2 = scores.OrderByDescending(kvp => kvp.Value).Take(2).ToList();

// Convert to Dictionary from list
var items = new List<(string name, int age)> { ("Alice", 30), ("Bob", 25) };
var dict = items.ToDictionary(x => x.name, x => x.age);
```

---

## 11. Dictionary<K,V> Big-O Summary

| Operation | Average | Worst Case |
|-----------|---------|-----------|
| Add | O(1) | O(n) |
| Remove | O(1) | O(n) |
| Lookup/ContainsKey | O(1) | O(n) |
| Iterate | O(n) | O(n) |
| Count | O(1) | O(1) |
| Clear | O(n) | O(n) |
| ContainsValue | O(n) | O(n) |

---

## 12. SortedDictionary<K,V> Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Add | O(log n) |
| Remove | O(log n) |
| Lookup | O(log n) |
| First/Last | O(log n) |
| Iterate | O(n) |
| Range queries | O(k + log n) |

---

## Key Takeaways

1. **Dictionary<K,V>** = O(1) average, best for hash-based lookups
2. **SortedDictionary<K,V>** = O(log n), best when order matters
3. **TryGetValue** is more efficient than try/catch for missing keys
4. **Hash function** quality affects performance (use immutable key types)
5. **Load factor** and rehashing keep amortized O(1) performance
6. **Iteration order** in Dictionary<K,V> is insertion order (insertion-order preserve in .NET 3.0+)
7. **Custom types** as keys require proper GetHashCode() and Equals()
8. **SortedDictionary** supports range queries and sorted iteration
9. **GetValueOrDefault** (C# 8.0+) simplifies default value handling
10. **LINQ** works with both, enabling powerful query operations

