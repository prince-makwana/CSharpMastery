# Project 17: Collections - Stacks & Queues

## Overview
Stacks and Queues are fundamental data structures for ordered collection with restricted access. This project covers `Stack<T>` (LIFO - Last In First Out) and `Queue<T>` (FIFO - First In First Out), their operations, time complexities, and competitive programming applications. Essential for parsing, undo/redo systems, breadth-first search, and job scheduling.

---

## 1. Stack<T> Overview

### What is Stack<T>?
`Stack<T>` is a Last In First Out (LIFO) collection where elements are pushed and popped from the same end. Think of a stack of plates - you add/remove from the top.

```csharp
// Create and initialize
Stack<int> stack = new Stack<int>();
stack.Push(1);
stack.Push(2);
stack.Push(3);

// Pop (LIFO)
int top = stack.Pop();  // Returns 3

Console.WriteLine(string.Join(" ", stack));  // 2 1 (top to bottom)
```

**Internal Structure:** Dynamic array (resizable)

**Time Complexity:**
- Push: O(1) amortized
- Pop: O(1)
- Peek: O(1)
- Count: O(1)

---

## 2. Stack<T> Basic Operations

### Push and Pop

```csharp
var stack = new Stack<int>();

// Push: O(1) amortized
stack.Push(10);
stack.Push(20);
stack.Push(30);

Console.WriteLine($"Count: {stack.Count}");  // 3

// Pop: O(1)
int top = stack.Pop();  // Returns 30
Console.WriteLine($"Popped: {top}");
Console.WriteLine($"New count: {stack.Count}");  // 2

// Pop from empty throws exception
// var empty = new Stack<int>();
// empty.Pop();  // Throws InvalidOperationException
```

### Peek

```csharp
var stack = new Stack<int> { 10, 20, 30 };

// Peek: O(1) (doesn't remove)
int top = stack.Peek();  // Returns 30
Console.WriteLine($"Top: {top}");
Console.WriteLine($"Count still: {stack.Count}");  // Still 3
```

### TryPop and TryPeek (C# 11+)

```csharp
var stack = new Stack<int> { 10 };

// TryPop: O(1), returns false if empty
if (stack.TryPop(out int value))
{
	Console.WriteLine($"Popped: {value}");
}

// TryPeek: O(1), returns false if empty
if (stack.TryPeek(out int top))
{
	Console.WriteLine($"Top: {top}");
}
else
{
	Console.WriteLine("Stack is empty");
}
```

### Iteration

```csharp
var stack = new Stack<int> { 1, 2, 3 };

Console.WriteLine("Stack contents (top to bottom):");
foreach (var value in stack)
	Console.WriteLine(value);  // 3, 2, 1

// Reverse iteration (bottom to top)
Console.WriteLine("Reverse (bottom to top):");
foreach (var value in stack.Reverse())
	Console.WriteLine(value);  // 1, 2, 3
```

---

## 3. Queue<T> Overview

### What is Queue<T>?
`Queue<T>` is a First In First Out (FIFO) collection where elements are enqueued at the back and dequeued from the front. Think of a line at a ticket counter.

```csharp
// Create and initialize
Queue<int> queue = new Queue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.Enqueue(3);

// Dequeue (FIFO)
int first = queue.Dequeue();  // Returns 1

Console.WriteLine(string.Join(" ", queue));  // 2 3 (front to back)
```

**Internal Structure:** Circular array with head/tail pointers

**Time Complexity:**
- Enqueue: O(1) amortized
- Dequeue: O(1)
- Peek: O(1)
- Count: O(1)

---

## 4. Queue<T> Basic Operations

### Enqueue and Dequeue

```csharp
var queue = new Queue<int>();

// Enqueue: O(1) amortized
queue.Enqueue(10);
queue.Enqueue(20);
queue.Enqueue(30);

Console.WriteLine($"Count: {queue.Count}");  // 3

// Dequeue: O(1)
int first = queue.Dequeue();  // Returns 10
Console.WriteLine($"Dequeued: {first}");
Console.WriteLine($"New count: {queue.Count}");  // 2
```

### Peek

```csharp
var queue = new Queue<int> { 10, 20, 30 };

// Peek: O(1) (doesn't remove)
int front = queue.Peek();  // Returns 10
Console.WriteLine($"Front: {front}");
Console.WriteLine($"Count still: {queue.Count}");  // Still 3
```

### TryDequeue and TryPeek (C# 11+)

```csharp
var queue = new Queue<int> { 10 };

// TryDequeue: O(1), returns false if empty
if (queue.TryDequeue(out int value))
{
	Console.WriteLine($"Dequeued: {value}");
}

// TryPeek: O(1), returns false if empty
if (queue.TryPeek(out int front))
{
	Console.WriteLine($"Front: {front}");
}
else
{
	Console.WriteLine("Queue is empty");
}
```

---

## 5. Stack Applications

### Parenthesis Matching

```csharp
public static bool IsBalanced(string s)
{
	var stack = new Stack<char>();

	foreach (char c in s)
	{
		if (c == '(' || c == '[' || c == '{')
		{
			stack.Push(c);  // O(1)
		}
		else if (c == ')' || c == ']' || c == '}')
		{
			if (stack.Count == 0)
				return false;

			char open = stack.Pop();  // O(1)

			if ((c == ')' && open != '(') ||
				(c == ']' && open != '[') ||
				(c == '}' && open != '{'))
				return false;
		}
	}

	return stack.Count == 0;
}

// Usage
Console.WriteLine(IsBalanced("({[]})"));  // true
Console.WriteLine(IsBalanced("({[}])"));  // false
```

**Time Complexity:** O(n) where n = string length

### Undo/Redo

```csharp
public class TextEditor
{
	private Stack<string> undoStack = new();
	private Stack<string> redoStack = new();
	private string currentText = "";

	public void Type(string text)
	{
		undoStack.Push(currentText);  // Save previous state
		currentText += text;
		redoStack.Clear();  // Clear redo on new action
	}

	public void Undo()
	{
		if (undoStack.Count == 0) return;
		redoStack.Push(currentText);
		currentText = undoStack.Pop();
	}

	public void Redo()
	{
		if (redoStack.Count == 0) return;
		undoStack.Push(currentText);
		currentText = redoStack.Pop();
	}

	public string GetText() => currentText;
}

// Usage
var editor = new TextEditor();
editor.Type("Hello");
editor.Type(" World");
editor.Undo();
Console.WriteLine(editor.GetText());  // "Hello"
editor.Redo();
Console.WriteLine(editor.GetText());  // "Hello World"
```

### Expression Evaluation (Postfix)

```csharp
public static int EvaluatePostfix(string expression)
{
	var stack = new Stack<int>();
	var tokens = expression.Split(' ');

	foreach (string token in tokens)
	{
		if (int.TryParse(token, out int num))
		{
			stack.Push(num);  // O(1)
		}
		else
		{
			int b = stack.Pop();  // O(1)
			int a = stack.Pop();  // O(1)

			int result = token switch
			{
				"+" => a + b,
				"-" => a - b,
				"*" => a * b,
				"/" => a / b,
				_ => 0
			};

			stack.Push(result);  // O(1)
		}
	}

	return stack.Pop();
}

// Usage
Console.WriteLine(EvaluatePostfix("3 4 + 2 * 7 /"));  // (3+4)*2/7 = 2
```

**Time Complexity:** O(n) where n = number of tokens

---

## 6. Queue Applications

### Breadth-First Search (BFS)

```csharp
public class Graph
{
	private Dictionary<int, List<int>> adjacencyList = new();

	public void AddEdge(int u, int v)
	{
		if (!adjacencyList.ContainsKey(u))
			adjacencyList[u] = new List<int>();
		adjacencyList[u].Add(v);
	}

	public List<int> BFS(int start)
	{
		var result = new List<int>();
		var visited = new HashSet<int>();
		var queue = new Queue<int>();

		queue.Enqueue(start);  // O(1)
		visited.Add(start);

		while (queue.Count > 0)
		{
			int node = queue.Dequeue();  // O(1)
			result.Add(node);

			if (adjacencyList.ContainsKey(node))
			{
				foreach (int neighbor in adjacencyList[node])
				{
					if (!visited.Contains(neighbor))
					{
						visited.Add(neighbor);
						queue.Enqueue(neighbor);  // O(1)
					}
				}
			}
		}

		return result;
	}
}

// Usage
var graph = new Graph();
graph.AddEdge(0, 1);
graph.AddEdge(0, 2);
graph.AddEdge(1, 3);
var traversal = graph.BFS(0);
Console.WriteLine(string.Join(", ", traversal));  // 0, 1, 2, 3
```

**Time Complexity:** O(V + E) where V = vertices, E = edges

### Print Queue

```csharp
public class PrintJob
{
	public int Id { get; set; }
	public string FileName { get; set; }
	public int Pages { get; set; }
}

public class PrintQueue
{
	private Queue<PrintJob> jobs = new();

	public void EnqueueJob(PrintJob job)
	{
		jobs.Enqueue(job);  // O(1)
		Console.WriteLine($"Job {job.Id} ({job.FileName}) added to queue");
	}

	public void ProcessNext()
	{
		if (jobs.TryDequeue(out var job))
		{
			Console.WriteLine($"Printing Job {job.Id}: {job.FileName} ({job.Pages} pages)");
		}
		else
		{
			Console.WriteLine("No jobs in queue");
		}
	}

	public int GetQueueLength() => jobs.Count;
}

// Usage
var printQueue = new PrintQueue();
printQueue.EnqueueJob(new PrintJob { Id = 1, FileName = "Document1.pdf", Pages = 10 });
printQueue.EnqueueJob(new PrintJob { Id = 2, FileName = "Document2.pdf", Pages = 5 });
printQueue.ProcessNext();
printQueue.ProcessNext();
printQueue.ProcessNext();  // No jobs
```

---

## 7. Stack vs Queue Comparison

| Feature | Stack | Queue | Use Case |
|---------|-------|-------|----------|
| Order | LIFO (Last In First Out) | FIFO (First In First Out) | Stack for undo/redo, Queue for BFS |
| Push/Enqueue | O(1) | O(1) | Same |
| Pop/Dequeue | O(1) | O(1) | Same |
| Peek | O(1) | O(1) | Same |
| Use Case | Parser, undo/redo, DFS | BFS, scheduling, print queue | Stack for recursion, Queue for level-order |

---

## 8. Stack<T> Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Push | O(1) amortized |
| Pop | O(1) |
| Peek | O(1) |
| Count | O(1) |
| Clear | O(n) |
| Iteration | O(n) |

---

## 9. Queue<T> Big-O Summary

| Operation | Time Complexity |
|-----------|-----------------|
| Enqueue | O(1) amortized |
| Dequeue | O(1) |
| Peek | O(1) |
| Count | O(1) |
| Clear | O(n) |
| Iteration | O(n) |

---

## 10. Competitive Programming Patterns

### Stack Pattern: Next Greater Element
```csharp
public static int[] NextGreaterElement(int[] arr)
{
	int n = arr.Length;
	int[] result = new int[n];
	var stack = new Stack<int>();

	for (int i = n - 1; i >= 0; i--)
	{
		while (stack.Count > 0 && stack.Peek() <= arr[i])
			stack.Pop();

		result[i] = stack.Count == 0 ? -1 : stack.Peek();
		stack.Push(arr[i]);
	}

	return result;
}

// [1, 5, 0, 3, 4, 5] → [5, -1, 3, 4, 5, -1]
```

### Queue Pattern: Sliding Window Maximum
```csharp
public static int[] MaxSlidingWindow(int[] nums, int k)
{
	if (nums.Length == 0) return new int[0];

	var result = new List<int>();
	var deque = new Deque<int>();  // Use Queue as deque alternative

	for (int i = 0; i < nums.Length; i++)
	{
		// Remove elements outside window
		while (deque.Count > 0 && deque.First < i - k + 1)
			deque.RemoveFirst();

		// Remove smaller elements
		while (deque.Count > 0 && nums[deque.Last] <= nums[i])
			deque.RemoveLast();

		deque.Add(i);

		if (i >= k - 1)
			result.Add(nums[deque.First]);
	}

	return result.ToArray();
}
```

---

## 11. Key Takeaways

1. **Stack<T>** = LIFO, O(1) all operations, use for undo/redo, parsing, DFS
2. **Queue<T>** = FIFO, O(1) all operations, use for BFS, scheduling, print jobs
3. **Both are fast** = O(1) for core operations (no O(n) like List insertion)
4. **Circular array** = Queue uses internal circular buffer for efficiency
5. **Empty checking** = Use TryPop/TryDequeue to avoid exceptions (C# 11+)
6. **Balanced parentheses** = Classic stack problem - O(n) solution
7. **BFS** = Queue-based traversal - O(V+E) complexity
8. **Competitive programming** = Many problems use monotonic stacks/queues

