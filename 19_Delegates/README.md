# Project 19: Delegates

## Overview
Delegates are type-safe function pointers that enable callback mechanisms and functional programming in C#. This project covers single-cast delegates, multi-cast delegates, `Func<T>`, `Action<T>`, `Predicate<T>`, and their applications. Essential for event handling, LINQ, callbacks, and asynchronous programming patterns.

---

## 1. Delegate Basics

### What is a Delegate?
A delegate is a type-safe reference type representing a method signature. Think of it as a "type-safe function pointer" or "method container."

```csharp
// Define delegate type (signature)
public delegate void GreetDelegate(string name);
public delegate int CalculateDelegate(int a, int b);

// Create delegate instance pointing to a method
GreetDelegate greet = Console.WriteLine;
CalculateDelegate add = (a, b) => a + b;

// Invoke delegate
greet("Alice");     // Calls Console.WriteLine("Alice")
int result = add(3, 5);  // Calls lambda, returns 8
```

**Key Concepts:**
- **Type-safe:** Compiler enforces parameter and return types
- **Encapsulate:** Wraps a method call in an object
- **Callback:** Method receives delegate, calls it later

**Time Complexity:**
- Delegate creation: O(1)
- Delegate invocation: O(1)
- Multicast invocation: O(n) where n = number of delegates in chain

---

## 2. Single-Cast Delegates

### Basic Delegate Definition and Usage

```csharp
// Define delegate type
public delegate string ProcessDelegate(string input);

// Method matching the delegate signature
public static string Uppercase(string s) => s.ToUpper();
public static string Lowercase(string s) => s.ToLower();

// Create delegate instances
ProcessDelegate process1 = Uppercase;
ProcessDelegate process2 = Lowercase;

// Invoke
Console.WriteLine(process1("Hello"));  // "HELLO"
Console.WriteLine(process2("Hello"));  // "hello"
```

### Method Reference vs Lambda

```csharp
public delegate int MathDelegate(int a, int b);

// Method reference
MathDelegate add = Add;
int result1 = add(3, 5);  // 8

// Lambda expression
MathDelegate multiply = (x, y) => x * y;
int result2 = multiply(3, 5);  // 15

public static int Add(int a, int b) => a + b;
```

### Nullable Delegates

```csharp
public delegate void NotifyDelegate(string message);

NotifyDelegate callback = null;  // No subscriber yet

// Check before invoking
if (callback != null)
	callback("Hello");  // Only calls if not null

// C# 6.0+ Null-conditional operator
callback?.Invoke("Hello");  // Safe invoke (no exception if null)
```

---

## 3. Multi-Cast Delegates

### Combining Delegates with += and -=

```csharp
public delegate void LogDelegate(string message);

public static void LogToConsole(string msg) => Console.WriteLine($"[Console] {msg}");
public static void LogToFile(string msg) => Console.WriteLine($"[File] {msg}");

// Create multicast delegate
LogDelegate logger = null;
logger += LogToConsole;   // Add subscriber
logger += LogToFile;      // Add another subscriber

// Both methods called in order
logger("Application started");  // Output: [Console] and [File]

// Remove subscriber
logger -= LogToConsole;
logger("Application stopped");  // Output: [File] only
```

**Time Complexity:** O(n) to invoke n delegates in chain

### Return Values in Multicast

```csharp
public delegate int MathDelegate(int a, int b);

MathDelegate ops = null;
ops += Add;
ops += Multiply;

// Only last delegate's return value returned
int result = ops(3, 5);  // Returns 15 (Multiply's result)
```

---

## 4. Func<T>, Action<T>, Predicate<T>

### Action<T> - No Return Value

```csharp
// Action<in T> - takes parameter, returns void
Action<string> print = Console.WriteLine;
Action<int> addFive = x => Console.WriteLine(x + 5);

print("Hello");  // Writes "Hello"
addFive(10);     // Writes 15
```

### Func<T, TResult> - With Return Value

```csharp
// Func<in T, out TResult> - takes parameter, returns value
Func<int, int> square = x => x * x;
Func<string, int> length = s => s.Length;

int result = square(5);      // 25
int len = length("Hello");   // 5
```

### Predicate<T> - Boolean Return

```csharp
// Predicate<T> - takes parameter, returns bool
Predicate<int> isEven = x => x % 2 == 0;
Predicate<string> isNullOrEmpty = string.IsNullOrEmpty;

bool even = isEven(4);           // true
bool empty = isNullOrEmpty("");  // true
```

### Multiple Parameters

```csharp
// Func can have multiple input parameters
Func<int, int, int> add = (a, b) => a + b;
Func<string, int, bool> startsAt = (s, len) => s.Length == len;

int sum = add(3, 5);              // 8
bool match = startsAt("Hello", 5); // true
```

**Time Complexity:** Same as delegate - O(1) invocation

---

## 5. Delegate Applications

### Callback Pattern

```csharp
public class DataProcessor
{
	// Define delegate for completion callback
	public delegate void ProcessCompleteDelegate(int processedItems);

	public ProcessCompleteDelegate OnProcessComplete;

	public void ProcessData(int[] data)
	{
		Console.WriteLine("Processing data...");
		// Process...
		int itemsProcessed = data.Length;

		// Notify subscribers
		OnProcessComplete?.Invoke(itemsProcessed);
	}
}

// Usage
var processor = new DataProcessor();
processor.OnProcessComplete += (count) => Console.WriteLine($"Processed {count} items");
processor.ProcessData(new[] { 1, 2, 3, 4, 5 });  // Invokes callback
```

### Higher-Order Functions with Func

```csharp
// Function that takes a function as parameter
public static List<int> FilterList(List<int> numbers, Predicate<int> filter)
{
	var result = new List<int>();
	foreach (int num in numbers)
	{
		if (filter(num))
			result.Add(num);
	}
	return result;
}

// Usage
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var evens = FilterList(numbers, x => x % 2 == 0);      // [2, 4, 6, 8, 10]
var biggerThan5 = FilterList(numbers, x => x > 5);    // [6, 7, 8, 9, 10]
```

### Func Composition

```csharp
// Compose functions
Func<int, int> addTwo = x => x + 2;
Func<int, int> multiplyByThree = x => x * 3;

// Compose: multiply first, then add
Func<int, int> composed = x => addTwo(multiplyByThree(x));

int result = composed(5);  // (5 * 3) + 2 = 17
```

---

## 6. Delegates with Collections (LINQ-like)

### Using Func with List Operations

```csharp
public static List<TResult> Map<T, TResult>(
	List<T> items, 
	Func<T, TResult> transformer)
{
	var result = new List<TResult>();
	foreach (var item in items)
		result.Add(transformer(item));
	return result;
}

public static List<T> Filter<T>(
	List<T> items, 
	Predicate<T> predicate)
{
	var result = new List<T>();
	foreach (var item in items)
		if (predicate(item))
			result.Add(item);
	return result;
}

// Usage
var numbers = new List<int> { 1, 2, 3, 4, 5 };
var squared = Map(numbers, x => x * x);        // [1, 4, 9, 16, 25]
var evens = Filter(numbers, x => x % 2 == 0); // [2, 4]
```

---

## 7. Delegate Contravariance and Covariance

### Contravariance (in delegate parameters)

```csharp
public delegate void PrintDelegate(object obj);

public static void PrintString(string s) => Console.WriteLine(s);

// Contravariance: Can assign more specific handler to less specific delegate
PrintDelegate printer = PrintString;  // String is derived from object
printer("Hello");  // Works - object parameter accepts string
```

### Covariance (in delegate return type)

```csharp
public delegate object GetValueDelegate();

public static string GetGreeting() => "Hello";

// Covariance: Can assign more specific return to less specific delegate
GetValueDelegate getter = GetGreeting;  // String return to object return
object result = getter();  // "Hello"
```

---

## 8. Common Delegate Patterns

### Observer Pattern

```csharp
public class Subject
{
	public delegate void NotifyDelegate(string message);

	private List<NotifyDelegate> observers = new();

	public void Subscribe(NotifyDelegate observer)
	{
		observers.Add(observer);
	}

	public void Notify(string message)
	{
		foreach (var observer in observers)
			observer?.Invoke(message);
	}
}
```

### Strategy Pattern

```csharp
public class Calculator
{
	private Func<int, int, int> operation;

	public Calculator(Func<int, int, int> op)
	{
		operation = op;
	}

	public int Execute(int a, int b) => operation(a, b);
}

// Usage
var adder = new Calculator((x, y) => x + y);
var multiplier = new Calculator((x, y) => x * y);

Console.WriteLine(adder.Execute(3, 5));        // 8
Console.WriteLine(multiplier.Execute(3, 5));  // 15
```

---

## 9. Performance Characteristics

### Delegate Invocation

```csharp
const int iterations = 1_000_000;
var sw = Stopwatch.StartNew();

// Direct method call
for (int i = 0; i < iterations; i++)
	Add(1, 2);  // Fast

sw.Stop();
Console.WriteLine($"Direct call: {sw.ElapsedMilliseconds}ms");

// Delegate invocation
Func<int, int, int> add = Add;
sw.Restart();
for (int i = 0; i < iterations; i++)
	add(1, 2);  // Slightly slower (indirect call)

sw.Stop();
Console.WriteLine($"Delegate invocation: {sw.ElapsedMilliseconds}ms");
```

**Result:** Delegate invocation is ~1-2% slower due to indirection, negligible in most applications.

---

## 10. Advanced: Custom Delegate Syntax

### Named Delegates vs Built-in Types

```csharp
// Custom delegate
public delegate int MyMathDelegate(int a, int b);

// Equivalent with Func
// Func<int, int, int>

// Use custom if:
// - Semantic meaning (CalculatorDelegate vs Func)
// - Multiple uses in codebase
// Otherwise, prefer Func/Action for consistency
```

---

## 11. Interview Q&A

**Q: How is a delegate different from a method?**  
A: Delegate is a type-safe reference to a method; can be passed as parameter, stored, invoked later.

**Q: What's the difference between delegate and interface?**  
A: Delegate wraps one method; interface defines contract with multiple methods.

**Q: Can delegates be null?**  
A: Yes; always check with `?.Invoke()` or `if (delegate != null)` before invoking.

**Q: What's the performance cost of delegates?**  
A: ~1-2% slower than direct call due to indirection; negligible in most cases.

**Q: When use Func vs Action?**  
A: Use Action for void methods; Func when you need return value.

---

## Key Takeaways

1. **Delegate** = type-safe function reference, enable callbacks
2. **Single-cast** = one method per delegate instance
3. **Multi-cast** = += and -= chain multiple methods
4. **Func<T, TResult>** for methods with return values
5. **Action<T>** for void methods
6. **Predicate<T>** for boolean-returning methods
7. **Higher-order functions** = methods taking/returning delegates
8. **Performance** nearly identical to direct calls
9. **Contravariance/Covariance** enable flexible delegate assignment
10. **Observer/Strategy patterns** use delegates for loose coupling

