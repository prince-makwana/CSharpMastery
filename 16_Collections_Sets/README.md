# Project 16: Collections - Sets

## Overview
Sets are unordered collections that store unique values. This project covers `HashSet<T>` (equivalent to C++'s `std::unordered_set`) and `SortedSet<T>` (equivalent to C++'s `std::set`), their operations, set mathematics (union, intersection, difference), and time complexities. Essential for deduplication, membership testing, and mathematical set operations.

---

## 1. HashSet<T> Overview

### What is HashSet<T>?
`HashSet<T>` is a hash table-based collection storing unique values. It provides O(1) average add, remove, and contains operations with no duplicates allowed.

```csharp
// Create and initialize
HashSet<int> numbers = new HashSet<int> { 1, 2, 3, 4, 5 };
HashSet<string> names = new HashSet<string>();

// Add elements
names.Add("Alice");
names.Add("Bob");
names.Add("Alice");  // Duplicate ignored, returns false

Console.WriteLine(names.Count);  // 2 (Alice added only once)
```

**Internal Structure:** Hash table with unique value constraint

**Time Complexity:**
- Add: O(1) average, O(n) worst case
- Remove: O(1) average, O(n) worst case
- Contains: O(1) average, O(n) worst case
- Iteration: O(n)

---

## 2. HashSet<T> Basic Operations

### Adding and Removing

```csharp
var set = new HashSet<int> { 1, 2, 3 };

// Add: O(1) avg, returns bool (true if added, false if duplicate)
bool added = set.Add(4);      // true
bool duplicate = set.Add(2);  // false (2 already exists)

// Remove: O(1) avg
bool removed = set.Remove(2);  // true
bool notFound = set.Remove(10); // false (10 not in set)

// Clear: O(n)
set.Clear();
```

### Membership Testing

```csharp
var set = new HashSet<int> { 1, 2, 3, 4, 5 };

// Contains: O(1) avg
bool has3 = set.Contains(3);   // true
bool has10 = set.Contains(10); // false

// Count: O(1)
int count = set.Count;  // 5

// Check empty: O(1)
bool empty = set.Count == 0;
```

---

## 3. Set Mathematics Operations

### Union (combining sets)

```csharp
var setA = new HashSet<int> { 1, 2, 3 };
var setB = new HashSet<int> { 3, 4, 5 };

// Union: O(n + m) where n, m = set sizes
setA.UnionWith(setB);  // Modifies setA
// Result: {1, 2, 3, 4, 5}

Console.WriteLine(string.Join(", ", setA));
```

### Intersection (common elements)

```csharp
var setA = new HashSet<int> { 1, 2, 3 };
var setB = new HashSet<int> { 2, 3, 4 };

// Intersection: O(min(n, m))
setA.IntersectWith(setB);  // Modifies setA
// Result: {2, 3}

Console.WriteLine(string.Join(", ", setA));
```

### Difference (elements only in first)

```csharp
var setA = new HashSet<int> { 1, 2, 3 };
var setB = new HashSet<int> { 2, 4 };

// ExceptWith: O(n + m)
setA.ExceptWith(setB);  // Modifies setA
// Result: {1, 3}

Console.WriteLine(string.Join(", ", setA));
```

### Symmetric Difference (elements in either, not both)

```csharp
var setA = new HashSet<int> { 1, 2, 3 };
var setB = new HashSet<int> { 2, 3, 4 };

// SymmetricExceptWith: O(n + m)
setA.SymmetricExceptWith(setB);  // Modifies setA
// Result: {1, 4}

Console.WriteLine(string.Join(", ", setA));
```

### Subset and Superset Testing

```csharp
var setA = new HashSet<int> { 1, 2 };
var setB = new HashSet<int> { 1, 2, 3 };

// IsSubsetOf: O(n)
bool isSubset = setA.IsSubsetOf(setB);  // true

// IsSupersetOf: O(m)
bool isSuperset = setB.IsSupersetOf(setA);  // true

// IsProperSubsetOf: O(n)
bool isProper = setA.IsProperSubsetOf(setB);  // true (not equal)

// Overlaps: O(min(n, m))
bool overlaps = setA.Overlaps(setB);  // true (share elements)

// SetEquals: O(n)
bool equals = setA.SetEquals(new HashSet<int> { 1, 2 });  // true
```

---

## 4. SortedSet<T> Overview

### What is SortedSet<T>?
`SortedSet<T>` maintains elements in sorted order using a balanced binary search tree (Red-Black Tree). Slower than `HashSet<T>` but provides ordered iteration and range queries.

```csharp
// Create and initialize
var sorted = new SortedSet<int> { 5, 2, 8, 1, 9 };

// Elements are automatically sorted
foreach (var value in sorted)
{
	Console.WriteLine(value);  // Output: 1, 2, 5, 8, 9
}
```

**Internal Structure:** Red-Black Tree (balanced BST)

**Time Complexity:**
- Add: O(log n)
- Remove: O(log n)
- Contains: O(log n)
- Iteration: O(n)

---

## 5. SortedSet<T> Operations

### Adding and Removing

```csharp
var sorted = new SortedSet<int>();

// Add: O(log n)
sorted.Add(5);
sorted.Add(2);
sorted.Add(8);

// Elements are automatically sorted
Console.WriteLine(string.Join(", ", sorted));  // 2, 5, 8

// Remove: O(log n)
sorted.Remove(5);  // Removes 5, remaining sorted

// Contains: O(log n)
bool has2 = sorted.Contains(2);  // true
```

### Range Operations

```csharp
var sorted = new SortedSet<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

// GetViewBetween: O(log n + k) where k = items in range
var range = sorted.GetViewBetween(3, 7);  // View of items 3-7
foreach (var value in range)
	Console.WriteLine(value);  // 3, 4, 5, 6, 7

// Min and Max: O(log n)
int min = sorted.Min;  // 1
int max = sorted.Max;  // 10

// Min >= value: O(log n)
int ceiling = sorted.Min < 5 ? 99 : sorted.Min;  // Get element >= 5
```

---

## 6. HashSet<T> vs SortedSet<T>

### Performance Comparison

| Operation | HashSet<T> | SortedSet<T> | Use Case |
|-----------|-----------|--------------|----------|
| Add | O(1) avg | O(log n) | HashSet for bulk adds |
| Remove | O(1) avg | O(log n) | HashSet for removal speed |
| Contains | O(1) avg | O(log n) | HashSet for membership test |
| Iteration | O(n) unordered | O(n) sorted | SortedSet if order matters |
| Union/Intersect | O(n + m) | O(n + m) | Same |
| Range queries | O(n) | O(log n + k) | SortedSet for ranges |

### When to Use HashSet<T>

```csharp
// ✓ Use HashSet<T> when:

// 1. Deduplication (remove duplicates from list)
var numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };
var unique = new HashSet<int>(numbers);  // O(n)
// Result: {1, 2, 3, 4}

// 2. Fast lookup/membership testing
var userIds = new HashSet<int> { 101, 102, 103, 104 };
if (userIds.Contains(102))  // O(1)
	Console.WriteLine("User found");

// 3. Removing duplicates in streaming data
var evenNumbers = new HashSet<int>();
foreach (int num in largeList)
{
	if (num % 2 == 0)
		evenNumbers.Add(num);  // O(1), duplicates ignored
}

// 4. Performance-critical set operations
var setA = new HashSet<int> { 1, 2, 3 };
var setB = new HashSet<int> { 3, 4, 5 };
setA.UnionWith(setB);  // O(n + m)
```

### When to Use SortedSet<T>

```csharp
// ✓ Use SortedSet<T> when:

// 1. Elements need to be sorted
var scores = new SortedSet<int> { 95, 87, 92, 88 };
foreach (var score in scores)
	Console.WriteLine(score);  // 87, 88, 92, 95

// 2. Need min/max efficiently
Console.WriteLine($"Highest score: {scores.Max}");  // O(log n)
Console.WriteLine($"Lowest score: {scores.Min}");   // O(log n)

// 3. Range queries needed
var sorted = new SortedSet<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var range = sorted.GetViewBetween(4, 8);  // View of 4-8

// 4. Ranked operations (kth smallest)
var sorted2 = new SortedSet<int> { 10, 20, 30, 40, 50 };
int thirdSmallest = sorted2.ElementAt(2);  // 30
```

---

## 7. Practical Examples

### Example 1: Deduplication and Counting Unique

```csharp
public class UniqueWordCounter
{
	public HashSet<string> GetUniqueWords(string text)
	{
		var words = text.ToLower().Split(new[] { ' ', '.', ',' }, StringSplitOptions.RemoveEmptyEntries);
		return new HashSet<string>(words);  // O(n)
	}

	public int CountUnique(string text)
	{
		return GetUniqueWords(text).Count;  // O(1)
	}
}

// Usage
var counter = new UniqueWordCounter();
var unique = counter.GetUniqueWords("The quick brown fox jumps over the lazy dog");
Console.WriteLine($"Unique words: {unique.Count}");
```

**Time Complexity:** O(n) where n = number of words

### Example 2: Finding Common Elements

```csharp
public class SetOperations
{
	public static List<int> FindCommon(List<int> list1, List<int> list2)
	{
		var set1 = new HashSet<int>(list1);     // O(n)
		var set2 = new HashSet<int>(list2);     // O(m)
		set1.IntersectWith(set2);               // O(min(n, m))
		return set1.ToList();                   // O(k)
	}

	public static List<int> FindDifference(List<int> list1, List<int> list2)
	{
		var set1 = new HashSet<int>(list1);  // O(n)
		var set2 = new HashSet<int>(list2);  // O(m)
		set1.ExceptWith(set2);                // O(n)
		return set1.ToList();
	}
}

// Usage
var common = SetOperations.FindCommon(new List<int> { 1, 2, 3 }, new List<int> { 2, 3, 4 });
// Result: {2, 3}
```

**Time Complexity:** O(n + m)

### Example 3: Leaderboard with Ranked Positions

```csharp
public class RankedLeaderboard
{
	private SortedSet<int> scores = new();

	public void AddScore(int score)  // O(log n)
	{
		scores.Add(score);
	}

	public int GetRank(int score)  // O(n) or O(log n) with int indexing
	{
		var list = scores.ToList();
		return scores.Count - list.IndexOf(score);  // Higher score = better rank
	}

	public List<int> GetTopN(int n)  // O(n log n)
	{
		return scores.Reverse().Take(n).ToList();
	}
}

// Usage
var board = new RankedLeaderboard();
board.AddScore(95);
board.AddScore(87);
board.AddScore(92);
var top2 = board.GetTopN(2);  // [95, 92]
```

---

## 8. Set Mathematics Visual Examples

```
SetA = {1, 2, 3}
SetB = {2, 3, 4}

Union:               {1, 2, 3, 4}     (all elements from both)
Intersection:        {2, 3}           (common elements)
Difference (A - B):  {1}              (only in A)
SymmetricDifference: {1, 4}           (in either but not both)
```

---

## 9. HashSet<T> Big-O Summary

| Operation | Average | Worst Case |
|-----------|---------|-----------|
| Add | O(1) | O(n) |
| Remove | O(1) | O(n) |
| Contains | O(1) | O(n) |
| UnionWith | O(n + m) | O(n + m) |
| IntersectWith | O(min(n, m)) | O(min(n, m)) |
| ExceptWith | O(n) | O(n) |
| SymmetricExceptWith | O(n + m) | O(n + m) |
| IsSubsetOf | O(n) | O(n) |
| Overlaps | O(min(n, m)) | O(min(n, m)) |
| Iteration | O(n) | O(n) |

---

## 10. SortedSet<T> Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Add | O(log n) |
| Remove | O(log n) |
| Contains | O(log n) |
| Min/Max | O(log n) |
| GetViewBetween | O(log n + k) |
| ElementAt | O(log n) |
| Iteration | O(n) |
| Set operations | O(n + m) |

---

## 11. Interview Q&A

**Q: When would you use HashSet vs SortedSet?**  
A: HashSet for O(1) performance on adds/lookups; SortedSet when you need sorted iteration or range queries.

**Q: How do you deduplicate a list?**  
A: `new HashSet<T>(list)` – O(n) time, automatically removes duplicates.

**Q: What's the time complexity of set operations?**  
A: Union/Intersect: O(n+m); Contains: O(1) avg for HashSet, O(log n) for SortedSet.

**Q: Can you have null in a set?**  
A: Yes, one null per set (treated as unique value).

---

## Key Takeaways

1. **HashSet<T>** = O(1) average for add/remove/contains, unordered
2. **SortedSet<T>** = O(log n) for add/remove/contains, maintains sorted order
3. **Deduplication** = `new HashSet<T>(collection)` is O(n)
4. **Set operations** = Union, Intersect, ExceptWith modify in-place
5. **Membership testing** = HashSet is O(1), best for "is this in the set?" queries
6. **Range queries** = SortedSet's GetViewBetween is O(log n + k)
7. **Hash quality** matters for performance (rarely worst-case with good hash)
8. **No duplicates** automatically enforced by both collections

