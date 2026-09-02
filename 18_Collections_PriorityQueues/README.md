# Project 18: Collections - Priority Queues

## Overview
Priority Queues are specialized collections where elements are retrieved based on priority rather than insertion order. This project covers `PriorityQueue<TElement, TPriority>` (.NET 6+), min-heaps vs max-heaps, custom comparers, and time complexities. Essential for task scheduling, Dijkstra's algorithm, and real-time system applications.

---

## 1. PriorityQueue<T> Overview

### What is PriorityQueue<T>?
`PriorityQueue<TElement, TPriority>` is a min-heap by default where elements are dequeued in priority order (lowest value first). It's internally implemented as a binary heap for O(log n) operations.

```csharp
// Create priority queue (min-heap by default)
var pq = new PriorityQueue<string, int>();

// Enqueue with priority
pq.Enqueue("Task A", 3);  // Priority 3
pq.Enqueue("Task B", 1);  // Priority 1 (highest priority)
pq.Enqueue("Task C", 2);  // Priority 2

// Dequeue (lowest priority value first)
string first = pq.Dequeue();  // Returns "Task B" (priority 1)
```

**Internal Structure:** Binary Min-Heap (complete binary tree)

```
		1(B)
	   /    \
	 2(C)   3(A)
```

**Time Complexity:**
- Enqueue: O(log n)
- Dequeue: O(log n)
- Peek: O(1)
- Count: O(1)

---

## 2. Min-Heap vs Max-Heap

### Min-Heap (Default)
Smaller priority values extracted first.

```csharp
var minHeap = new PriorityQueue<string, int>();
minHeap.Enqueue("Urgent", 1);
minHeap.Enqueue("Normal", 3);
minHeap.Enqueue("Low", 5);

// Dequeues in order: Urgent (1), Normal (3), Low (5)
while (minHeap.Count > 0)
	Console.WriteLine(minHeap.Dequeue());
```

### Max-Heap (with custom comparer)
Larger priority values extracted first.

```csharp
// Use Comparer.Create with reversed logic
var maxHeap = new PriorityQueue<string, int>(
	Comparer<int>.Create((a, b) => b.CompareTo(a))  // Reversed
);

maxHeap.Enqueue("Low", 1);
maxHeap.Enqueue("Normal", 3);
maxHeap.Enqueue("Urgent", 5);

// Dequeues in order: Urgent (5), Normal (3), Low (1)
while (maxHeap.Count > 0)
	Console.WriteLine(maxHeap.Dequeue());
```

---

## 3. Basic Operations

### Enqueue and Dequeue

```csharp
var pq = new PriorityQueue<int, int>();

// Enqueue: O(log n) – maintains heap property
pq.Enqueue(10, 2);  // Value, Priority
pq.Enqueue(20, 1);
pq.Enqueue(30, 3);

Console.WriteLine($"Count: {pq.Count}");

// Dequeue: O(log n) – removes and returns min element
int first = pq.Dequeue();   // 20 (priority 1)
int second = pq.Dequeue();  // 10 (priority 2)
```

### Peek

```csharp
var pq = new PriorityQueue<string, double>();
pq.Enqueue("Alice", 1.5);
pq.Enqueue("Bob", 1.0);

// Peek: O(1) – view without removing
string top = pq.Peek();  // "Bob" (priority 1.0)
Console.WriteLine($"Count still: {pq.Count}");  // Still 2
```

### TryDequeue and TryPeek (C# 11+)

```csharp
var pq = new PriorityQueue<int, int>();

// TryDequeue: O(log n), returns false if empty
if (pq.TryDequeue(out int value, out int priority))
	Console.WriteLine($"Value: {value}, Priority: {priority}");
else
	Console.WriteLine("Queue is empty");

// TryPeek: O(1), returns false if empty
if (pq.TryPeek(out int top, out int topPriority))
	Console.WriteLine($"Top: {top}, Priority: {topPriority}");
```

---

## 4. Custom Priority Types

### Using Double as Priority

```csharp
var pq = new PriorityQueue<Task, double>();

// Tasks with floating-point priorities
pq.Enqueue(new Task { Name = "High" }, 1.5);
pq.Enqueue(new Task { Name = "Critical" }, 0.5);
pq.Enqueue(new Task { Name = "Low" }, 3.0);

while (pq.Count > 0)
{
	var task = pq.Dequeue();
	Console.WriteLine(task.Name);  // Critical, High, Low
}
```

### Using Custom Objects as Priority

```csharp
public class TaskPriority : IComparable<TaskPriority>
{
	public int Level { get; set; }  // 1 = Critical, 3 = Low
	public int Sequence { get; set; }  // Tie-breaker

	public int CompareTo(TaskPriority other)
	{
		int levelCmp = this.Level.CompareTo(other.Level);
		if (levelCmp != 0) return levelCmp;
		return this.Sequence.CompareTo(other.Sequence);
	}
}

var pq = new PriorityQueue<string, TaskPriority>();
pq.Enqueue("Task A", new TaskPriority { Level = 1, Sequence = 1 });
pq.Enqueue("Task B", new TaskPriority { Level = 2, Sequence = 1 });
pq.Enqueue("Task C", new TaskPriority { Level = 1, Sequence = 2 });

// Dequeues: A (1,1), C (1,2), B (2,1)
```

---

## 5. Real-World Applications

### Task Scheduling

```csharp
public class TaskScheduler
{
	private PriorityQueue<Task, int> queue = new();

	public void ScheduleTask(Task task, int priority)
	{
		queue.Enqueue(task, priority);  // O(log n)
	}

	public Task GetNextTask()
	{
		return queue.TryDequeue(out var task, out _) ? task : null;
	}

	public int PendingCount => queue.Count;
}

public class Task
{
	public int Id { get; set; }
	public string Name { get; set; }
	public DateTime CreatedAt { get; set; }
}

// Usage
var scheduler = new TaskScheduler();
scheduler.ScheduleTask(new Task { Id = 1, Name = "Backup" }, 5);
scheduler.ScheduleTask(new Task { Id = 2, Name = "Security Alert" }, 1);
scheduler.ScheduleTask(new Task { Id = 3, Name = "Email" }, 3);

while (scheduler.PendingCount > 0)
{
	var task = scheduler.GetNextTask();
	Console.WriteLine($"Processing: {task.Name}");
}
```

### Huffman Coding (Priority Queue Application)

```csharp
public class FreqNode
{
	public char Character { get; set; }
	public int Frequency { get; set; }
}

public static string BuildHuffmanCode(string text)
{
	// Count frequencies
	var freq = new Dictionary<char, int>();
	foreach (char c in text)
	{
		if (freq.ContainsKey(c))
			freq[c]++;
		else
			freq[c] = 1;
	}

	// Build priority queue (min-heap)
	var pq = new PriorityQueue<FreqNode, int>();
	foreach (var kvp in freq)
	{
		pq.Enqueue(
			new FreqNode { Character = kvp.Key, Frequency = kvp.Value },
			kvp.Value
		);
	}

	// Build Huffman tree (simplified)
	while (pq.Count > 1)
	{
		var node1 = pq.Dequeue();
		var node2 = pq.Dequeue();
		// Combine nodes...
	}

	return "Huffman codes built";
}
```

---

## 6. Dijkstra's Algorithm with Priority Queue

```csharp
public class Graph
{
	private Dictionary<int, List<(int neighbor, int weight)>> adj = new();

	public void AddEdge(int u, int v, int weight)
	{
		if (!adj.ContainsKey(u)) adj[u] = new();
		adj[u].Add((v, weight));
	}

	public Dictionary<int, int> Dijkstra(int start)
	{
		var distances = new Dictionary<int, int>();
		var visited = new HashSet<int>();
		var pq = new PriorityQueue<int, int>();

		// Initialize distances
		foreach (var node in adj.Keys)
			distances[node] = int.MaxValue;
		distances[start] = 0;

		pq.Enqueue(start, 0);  // O(log n)

		while (pq.Count > 0)
		{
			int u = pq.Dequeue();  // O(log n)

			if (visited.Contains(u)) continue;
			visited.Add(u);

			if (adj.ContainsKey(u))
			{
				foreach (var (v, weight) in adj[u])
				{
					int newDist = distances[u] + weight;

					if (newDist < distances[v])
					{
						distances[v] = newDist;
						pq.Enqueue(v, newDist);  // O(log n)
					}
				}
			}
		}

		return distances;
	}
}

// Usage
var graph = new Graph();
graph.AddEdge(0, 1, 4);
graph.AddEdge(0, 2, 1);
graph.AddEdge(2, 1, 2);

var distances = graph.Dijkstra(0);
Console.WriteLine($"Distance to 1: {distances[1]}");  // 3 (0→2→1)
```

**Time Complexity:** O((V + E) log V) where V = vertices, E = edges

---

## 7. Performance Characteristics

### Heap Operations Visualization

```
		   40          After Enqueue(10):     10
		  /  \                                 / \
		30   20                              30  40
	   /                                    /    / \
	  50                                   50   20

	  Length: 4                            40
	  Operations: O(4), O(log 4) = O(2)   /  \
										 20  10
```

### Time Complexity vs List

| Operation | PriorityQueue | List (sorted) | List (unsorted) |
|-----------|---------------|---------------|-----------------|
| Enqueue/Add | O(log n) | O(n) | O(1) |
| Dequeue/Remove | O(log n) | O(1) | O(n) |
| Peek | O(1) | O(1) | O(1) |
| Total (n ops) | O(n log n) | O(n²) | O(n²) |

---

## 8. Max-Heap Implementation Patterns

### Using Negative Values

```csharp
var maxHeap = new PriorityQueue<int, int>();

// Negate priorities to reverse order
maxHeap.Enqueue(1, -5);   // Will be extracted last
maxHeap.Enqueue(2, -1);   // Will be extracted first (highest value)
maxHeap.Enqueue(3, -3);

while (maxHeap.Count > 0)
	Console.WriteLine(maxHeap.Dequeue());  // 2, 3, 1
```

### Using Custom Comparer (Recommended)

```csharp
var maxHeap = new PriorityQueue<int, int>(
	Comparer<int>.Create((a, b) => b.CompareTo(a))
);

maxHeap.Enqueue(1, 5);
maxHeap.Enqueue(2, 1);
maxHeap.Enqueue(3, 3);

while (maxHeap.Count > 0)
	Console.WriteLine(maxHeap.Dequeue());  // 1, 3, 2
```

---

## 9. Priority Queue Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Enqueue | O(log n) |
| Dequeue | O(log n) |
| Peek | O(1) |
| Count | O(1) |
| Clear | O(n) |
| BuildHeap | O(n) |

---

## 10. Common Pitfalls

### Priority Direction Confusion
```csharp
// ❌ Unexpected order
var pq = new PriorityQueue<string, int>();
pq.Enqueue("Urgent", 10);
pq.Enqueue("Normal", 5);
Console.WriteLine(pq.Dequeue());  // "Normal" (min-heap, 5 < 10)

// ✓ Explicit reversal for max-heap
var maxPq = new PriorityQueue<string, int>(
	Comparer<int>.Create((a, b) => b.CompareTo(a))
);
```

### Mutable Priorities
```csharp
// ❌ Changing priority after enqueue doesn't reorder
var task = new Task { Priority = 5 };
pq.Enqueue(task, 5);
task.Priority = 1;  // Doesn't reorder heap!

// ✓ Dequeue and re-enqueue if priority changes
pq.Dequeue();
pq.Enqueue(task, 1);
```

---

## 11. Interview Q&A

**Q: When would you use PriorityQueue vs List?**  
A: PriorityQueue for frequent insertions with sorting: O(n log n) total. List if you sort once: O(n log n) plus O(1) access.

**Q: What's the space complexity?**  
A: O(n) for storing n elements in the heap structure.

**Q: Can you have duplicate priorities?**  
A: Yes, order among duplicates is unspecified.

**Q: How do you implement a max-heap?**  
A: Use `Comparer<T>.Create((a, b) => b.CompareTo(a))` to reverse the comparison.

---

## Key Takeaways

1. **PriorityQueue<T>** is a binary min-heap by default
2. **O(log n)** for Enqueue/Dequeue vs O(n) for sorted List
3. **Peek is O(1)** - very efficient for checking top element
4. **Dijkstra's algorithm** uses PriorityQueue optimally
5. **Custom comparers** enable max-heap and complex priorities
6. **Task scheduling** and **load balancing** are ideal uses
7. **Heap property** maintained automatically - no manual sorting
8. **Better than List** when priorities frequently change

