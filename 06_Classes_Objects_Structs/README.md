# Project 06: Classes & Objects & Structs

## Overview
This project covers the fundamental distinction between reference types (classes) and value types (structs), constructors, readonly types, and static members. Critical for understanding memory allocation, performance, and design decisions in C#.

---

## 1. Class vs Struct: Memory Allocation

### Classes (Reference Types)
- Allocated on the **heap**
- Variable holds reference (memory address)
- Instance methods and fields shared via reference
- Garbage collected when no references remain
- **Default initialization:** All fields = null/default(T)
- **Performance:** Slower due to heap allocation and GC

```csharp
class Person
{
	public string Name { get; set; }
	public int Age { get; set; }
}

Person p = new Person();  // Reference on heap
```

**Time Complexity:**
- **Creation:** O(1) heap allocation
- **Assignment:** O(1) reference copy
- **Garbage collection:** O(n) proportional to heap size

### Structs (Value Types)
- Allocated on the **stack** (or inline in objects)
- Variable holds actual data
- Each assignment creates a **copy**
- **No garbage collection:** Automatic cleanup when out of scope
- **Default initialization:** All fields = 0/false/null automatically
- **Performance:** Faster for small data due to stack locality

```csharp
struct Point
{
	public int X { get; set; }
	public int Y { get; set; }
}

Point p = new Point();  // Value on stack (or inline)
```

**Time Complexity:**
- **Creation:** O(1) stack allocation (very fast)
- **Assignment:** O(m) where m = struct size (copies all bytes)
- **No GC overhead**

---

## 2. Key Differences Summary

| Feature | Class | Struct |
|---------|-------|--------|
| Type | Reference | Value |
| Memory | Heap | Stack (or inline) |
| Assignment | References copied | Values copied (O(m)) |
| Default ctor | Allowed (optional) | Parameterless auto-generated |
| Inheritance | Base classes | None (sealed implicitly) |
| Virtual methods | Supported | Via boxing (slow) |
| Null assignment | yes = null | Not nullable (unless nullable<T>) |
| GC | Required | Automatic cleanup |

---

## 3. Constructors

### Class Constructors

```csharp
class Person
{
	public string Name { get; set; }

	// Default constructor (parameterless)
	public Person() => Name = "Unknown";

	// Parameterized constructor
	public Person(string name) => Name = name;

	// Constructor chaining with 'this'
	public Person(string firstName, string lastName) 
		: this($"{firstName} {lastName}") { }
}
```

**Time Complexity:** O(1)

### Struct Constructors

```csharp
struct Point
{
	public int X { get; set; }
	public int Y { get; set; }

	// Parameterless ctor auto-generated (all fields = 0)
	// BUT can be overridden (C# 10.0+)
	public Point() => X = Y = 0;

	// Parameterized constructor
	public Point(int x, int y) => (X, Y) = (x, y);
}
```

**Gotcha:** Structs auto-generate parameterless constructor. Custom parameterless ctors rarely needed.

**Time Complexity:** O(1)

### Constructor Initialization

```csharp
// Field initializers (execute before constructor)
class Example
{
	private int _value = 42;  // Initialized first

	public Example()
	{
		// _value already = 42 here
	}
}
```

**Time Complexity:** O(1)

---

## 4. readonly Struct

### Immutability Guarantee
Marking a struct `readonly` makes **all fields immutable** after construction.

```csharp
readonly struct Vector
{
	public double X { get; }
	public double Y { get; }

	public Vector(double x, double y) => (X, Y) = (x, y);

	// Methods cannot modify fields
	public double Magnitude() => Math.Sqrt(X * X + Y * Y);
}
```

**Benefits:**
1. **Compiler enforcement:** Prevents accidental mutations
2. **Performance:** Compiler can optimize (e.g., pass by reference inside methods)
3. **Safety:** Thread-safe by design

**Time Complexity:** O(1) for operations

### readonly vs regular struct

```csharp
// Regular struct – mutable
struct MutablePoint
{
	public int X { get; set; }
}

// readonly struct – immutable
readonly struct ImmutablePoint
{
	public int X { get; }
}

// Usage difference
var p1 = new MutablePoint();
p1.X = 10;  // Allowed

var p2 = new ImmutablePoint(5);
// p2.X = 10;  // Compiler error – readonly struct
```

---

## 5. Static Members

### Static Fields
Shared across **all instances** of a class/struct.

```csharp
class Counter
{
	private static int _count = 0;  // Shared by all instances

	public Counter()
	{
		_count++;
	}

	public static int GetCount() => _count;
}

var c1 = new Counter();
var c2 = new Counter();
Console.WriteLine(Counter.GetCount());  // 2 (shared)
```

**Time Complexity:** O(1) access
**Memory:** Single allocation, shared by all instances

### Static Methods
Called on **type**, not instance.

```csharp
public class Math2
{
	public static int Add(int a, int b) => a + b;
}

int result = Math2.Add(5, 3);  // Called on type, not instance
// var m = new Math2().Add(5, 3);  // Awkward, usually avoided
```

**Time Complexity:** O(1) when no allocation

### Static Constructors
Executes **once** when type first used.

```csharp
class Logger
{
	private static readonly StreamWriter _writer;

	static Logger()  // Static ctor – runs once
	{
		_writer = new StreamWriter("log.txt", append: true);
	}
}
```

**Time Complexity:** O(1) to O(n) depending on initialization

### Static Properties & Events
Can be readonly, auto-implemented.

```csharp
public class AppConfig
{
	public static string Version { get; } = "1.0.0";
	public static event Action OnShutdown;
}
```

---

## 6. Modern C# Constructor Features

### Primary Constructors (C# 12+)
Declare parameters at class level; automatically assigned to properties.

```csharp
public class Person(string name, int age)
{
	public string Name { get; } = name;      // Captured from ctor param
	public int Age { get; } = age;

	// Parameters in scope throughout class
	public void PrintInfo() => Console.WriteLine($"{name}, {age}");
}

var p = new Person("Alice", 30);
```

**Benefits:** Reduces boilerplate; parameters automatically captured

### Required Properties (C# 11+)
Enforce property initialization.

```csharp
public class Employee
{
	public required string Name { get; init; }
	public int Age { get; init; }
}

// Must initialize required properties
var emp = new Employee { Name = "Bob", Age = 25 };
// new Employee { Age = 25 };  // Error – missing required Name
```

---

## 7. Practical Interview Questions

### Q1: Stack vs Heap – When to Use Struct vs Class?
**A:** Use struct for:
- Small, immutable data (Point, Color, Vector)
- Performance-critical scenarios (tight loops)
- Stack allocation preference

Use class for:
- Large objects
- Inheritance scenarios
- Polymorphism (virtual methods)
- Null reference needs

### Q2: Why Copy Struct on Assignment?
**A:** Structs are value types. Assignment copies entire value (all bytes). For large structs, this is expensive O(m). Design small structs (128 bytes or less).

### Q3: When are Constructors Called?
**A:** 
- **Instance ctor:** Each time `new Type()` called
- **Static ctor:** Once per type, before first use
- **Field initializers:** Before constructor body

### Q4: What's the Default Struct Constructor?
**A:** Parameterless ctor auto-generated, sets all fields to default (0, false, null). Can override in C# 10+, but rarely useful.

---

## 8. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Class instance creation | O(1) | Heap allocation |
| Class assignment | O(1) | Reference copy only |
| Struct creation | O(1) | Stack allocation |
| Struct assignment | O(m) | m = struct size (copies bytes) |
| Static field access | O(1) | Direct memory access |
| Static ctor execution | O(c) | c = initialization cost |
| readonly enforcement | O(1) | Compile-time check |
| Virtual method call | O(1) | VTable lookup |

---

## 9. Best Practices

1. **Prefer class for generalization**, struct for small data aggregates
2. **Keep structs small:** < 128 bytes (fits in cache lines)
3. **Use readonly struct** for immutable value types (Vector, Point, Complex)
4. **Avoid mutable structs:** Causes confusion (value copies)
5. **Static members for shared state:** Counters, caches, configuration
6. **Primary constructors:** Reduce boilerplate in modern C# (12+)

---

## References
- [Microsoft Docs: Classes vs Structs](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes)
- [Structs](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/struct)
- [readonly struct](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/readonly)
- [Static Members](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/static-classes-and-static-class-members)
- [Primary Constructors (C# 12)](https://devblogs.microsoft.com/dotnet/primary-constructors-in-csharp-12/)
