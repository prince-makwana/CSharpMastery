# Project 04: Arrays & Matrices

## Overview
This project covers 1D arrays, 2D rectangular arrays, jagged arrays, and key algorithms: Array.Sort, Array.BinarySearch, and iteration patterns. Essential for competitive programming and technical interviews.

---

## 1. One-Dimensional Arrays (1D)

### Declaration & Initialization
```csharp
int[] arr = new int[5];               // Allocate 5 elements, default 0
int[] arr2 = [1, 2, 3, 4, 5];        // Collection initializer (C# 9.0+)
int[] arr3 = new int[] { 1, 2, 3 };  // Explicit initialization
```

### Memory Layout
- **Contiguous memory:** Elements stored sequentially in heap
- **Zero-indexed:** First element at index 0
- **Time Complexity:** O(1) random access by index; O(n) iteration

```csharp
int[] arr = [10, 20, 30];
int first = arr[0];     // O(1) – direct memory access
int length = arr.Length; // O(1)
```

### Properties & Methods
- **`Length`**: O(1) – total elements
- **`GetLength(0)`**: O(1) – for multi-dimensional arrays

---

## 2. Two-Dimensional Arrays (Rectangular)

### Declaration & Initialization
```csharp
int[,] matrix = new int[3, 4];              // 3 rows, 4 cols
int[,] matrix2 = new int[,] { 
	{ 1, 2, 3 },
	{ 4, 5, 6 },
	{ 7, 8, 9 }
};
```

### Memory Layout
- **Row-major order** in C#: Stored row-by-row in sequential memory
- **Direct 2D indexing:** `matrix[row, col]`
- **Time Complexity:** O(1) access; O(m*n) full iteration

```csharp
int value = matrix[1, 2];       // O(1) – address = base + (1 * cols + 2)
int rows = matrix.GetLength(0);  // O(1)
int cols = matrix.GetLength(1);  // O(1)
```

### Iteration Patterns
```csharp
// Outer loop: rows, Inner loop: columns (cache-friendly)
for (int i = 0; i < matrix.GetLength(0); i++)
{
	for (int j = 0; j < matrix.GetLength(1); j++)
	{
		int value = matrix[i, j];
	}
}
```

---

## 3. Jagged Arrays

### What is a Jagged Array?
An array of arrays. Each "row" can have **different length**, unlike rectangular arrays.

### Declaration & Initialization
```csharp
int[][] jagged = new int[3][];           // 3 rows, each with unknown cols
int[][] jagged2 = new int[][]
{
	new int[] { 1, 2 },
	new int[] { 3, 4, 5 },
	new int[] { 6 }
};
```

### Memory Layout
- **Two-level heap allocation:** Outer array + inner arrays separately
- **Flexible rows:** Each inner array has its own length
- **Time Complexity:** O(1) access; O(total elements) iteration

```csharp
int value = jagged[1][2];           // O(1)
int rowLength = jagged[1].Length;   // O(1)
int outerLength = jagged.Length;    // O(1)
```

### Use Cases
- **Sparse data:** Rows with different numbers of elements
- **Competitive programming:** Flexibility for problem-specific structures
- **Memory efficiency:** No padding for irregular data

---

## 4. Array.Sort()

### Basic Sorting
```csharp
int[] arr = [5, 2, 8, 1, 9];
Array.Sort(arr);  // Sorts in-place
// Result: [1, 2, 5, 8, 9]
```

**Time Complexity:**
- **Average case:** O(n log n) – Quicksort variant (Quicksort3)
- **Worst case:** O(n log n) – Guarantees via Heapsort fallback
- **Space Complexity:** O(log n) – in-place sorting with recursion stack

### Sorting with Custom Comparator
```csharp
// Descending order
Array.Sort(arr, (a, b) => b.CompareTo(a));

// Complex objects
Person[] people = [...];
Array.Sort(people, (p1, p2) => p1.Age.CompareTo(p2.Age));
```

**Time Complexity:** O(n log n) + O(1) per comparison

### Sorting with Range
```csharp
Array.Sort(arr, startIndex: 2, length: 3);  // Sort subarray
```

**Time Complexity:** O(m log m) where m = length to sort

### Stable Sort Alternative
For equal elements, `Array.Sort` doesn't guarantee order preservation:
```csharp
// Use LINQ OrderBy for stable sort (if needed)
var sorted = arr.OrderBy(x => x).ToArray();  // Stable, O(n log n)
```

---

## 5. Array.BinarySearch()

### Prerequisites
- **Array must be sorted** (ascending order by default)
- **Time Complexity:** O(log n) – divides search space in half

### Basic Binary Search
```csharp
int[] arr = [1, 3, 5, 7, 9, 11];
int index = Array.BinarySearch(arr, 7);  // Returns 3 (index of 7)
int missing = Array.BinarySearch(arr, 6); // Returns negative (~insertion point)
```

### Return Value
- **Positive:** Index where element found
- **Negative:** Bitwise NOT of insertion point (where element would go)

```csharp
int[] arr = [1, 3, 5, 9];
int result = Array.BinarySearch(arr, 7);  // ~2 = -3
// Element 7 would go at index 2; returned as -(2+1) = -3
```

### Binary Search with Comparator
```csharp
Person[] people = [...]  // Must be sorted by age
Array.BinarySearch(people, targetPerson, new PersonAgeComparer());
```

**Time Complexity:** O(log n)

### Binary Search with Range
```csharp
Array.BinarySearch(arr, index: 2, length: 4, value: 7);  // Search subarray
```

**Time Complexity:** O(log m) where m = length

---

## 6. Array Utility Methods

### Array.Reverse
- **Time Complexity:** O(n) – must visit every element
- In-place reversal

```csharp
int[] arr = [1, 2, 3, 4, 5];
Array.Reverse(arr);  // [5, 4, 3, 2, 1]
```

### Array.Copy / Array.Clone
- **Array.Copy:** O(n) explicit copy
- **Array.Clone:** O(n) returns shallow copy

```csharp
int[] original = [1, 2, 3];
int[] copy = (int[])original.Clone();  // Shallow copy
Array.Copy(original, copy, 3);         // Copy 3 elements
```

### Array.Exists / Array.Find
- **Time Complexity:** O(n) – linear search with predicate
- Stops at first match

```csharp
bool exists = Array.Exists(arr, x => x > 5);      // O(n)
int first = Array.Find(arr, x => x > 5) ?? 0;     // O(n)
```

### Array.FindAll
- **Time Complexity:** O(n) – must check every element

```csharp
int[] result = Array.FindAll(arr, x => x > 5);  // O(n)
```

---

## 7. Modern C# Array Features

### Collection Initializers (C# 3.0+)
```csharp
int[] arr = [1, 2, 3, 4, 5];  // Collection initializer
```

### Ranges and Indices (C# 8.0+)
```csharp
int[] arr = [0, 1, 2, 3, 4];
int[] middle = arr[1..4];      // [1, 2, 3] – O(n) copies subarray
int[] fromEnd = arr[^2..];     // [3, 4] – last 2 elements
```

### Foreach with Index (C# 9.0+)
```csharp
foreach (var (value, index) in arr.Index())
{
	Console.WriteLine($"{index}: {value}");
}
```

### Array Covariance (Read-Only)
```csharp
object[] objects = new string[10];  // OK: arrays are covariant
objects[0] = "string";              // OK
objects[1] = 42;                    // Runtime ArrayTypeMismatchException
```

---

## 8. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Access by index `arr[i]` | O(1) | Random access |
| Length property | O(1) | Constant time |
| Iteration (for/foreach) | O(n) | Visit all elements |
| Array.Sort() | O(n log n) | Avg & worst case guaranteed |
| Array.BinarySearch() | O(log n) | Requires sorted array |
| Array.Reverse() | O(n) | In-place reversal |
| Array.Copy() / Clone() | O(n) | Full shallow copy |
| Array.Exists() / Find() | O(n) | Linear search with predicate |
| Array.FindAll() | O(n) | Filter all matching |
| Range slicing `[i..j]` | O(m) | m = new length (copies) |
| LINQ OrderBy() | O(n log n) | Stable sort |

---

## 9. Interview Tips

1. **Rectangular vs Jagged:** Rectangular `[,]` for fixed grids; Jagged `[][]` for flexibility.

2. **Binary Search Requirement:** Always verify array is sorted. Unsorted array + BinarySearch = undefined behavior.

3. **Insertion Point Calculation:** Negative BinarySearch result = `~result` gives insertion index.

4. **Array.Sort Stability:** Not stable; if order preservation matters, use LINQ `.OrderBy()`.

5. **Memory Layout:** Rectangular arrays stored in row-major order. Iterate outer (rows), then inner (cols) for cache efficiency.

6. **Array Covariance Pitfall:** `object[] arr = new string[5]` compiles but can throw `ArrayTypeMismatchException` at runtime.

7. **Copy vs Clone:** Both O(n), but `Clone()` returns `object` (requires cast); `Copy()` is more explicit.

---

## References
- [Microsoft Docs: Arrays](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/arrays/)
- [System.Array Methods](https://docs.microsoft.com/en-us/dotnet/api/system.array)
- [Array.Sort Performance](https://github.com/dotnet/runtime)
- [Binary Search Algorithm](https://en.wikipedia.org/wiki/Binary_search_algorithm)
