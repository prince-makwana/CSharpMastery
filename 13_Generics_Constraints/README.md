# Project 13: Generics & Constraints

## Overview
Generics enable writing type-safe, reusable code that works with any data type. This project covers generic classes and methods, type constraints (`where` clauses), and best practices for generic programming. Essential for building flexible, maintainable frameworks and libraries without sacrificing type safety.

---

## 1. Generic Basics

### What are Generics?
Generics allow you to define classes, methods, and interfaces with type parameters that are specified when the code is used.

```csharp
// Generic class with type parameter T
public class Container<T>
{
	private T value;

	public void Store(T item)
	{
		value = item;
	}

	public T Retrieve()
	{
		return value;
	}
}

// Usage
var intContainer = new Container<int>();
intContainer.Store(42);
int num = intContainer.Retrieve();  // Type-safe, no casting needed

var stringContainer = new Container<string>();
stringContainer.Store("Hello");
string text = stringContainer.Retrieve();
```

**Benefits:**
- Type safety (compile-time checking)
- No boxing/unboxing overhead
- Better performance
- Cleaner code without casts

**Time Complexity:** Generic operations: O(1) overhead (same as non-generic)

---

## 2. Generic Classes

### Simple Generic Class

```csharp
public class Pair<T>
{
	public T First { get; set; }
	public T Second { get; set; }

	public Pair(T first, T second)
	{
		First = first;
		Second = second;
	}

	public void Swap()
	{
		T temp = First;
		First = Second;
		Second = temp;
	}
}

// Usage
var pair = new Pair<int>(10, 20);
pair.Swap();
Console.WriteLine($"{pair.First}, {pair.Second}");  // Output: 20, 10
```

**Time Complexity:** O(1) for operations

### Multiple Type Parameters

```csharp
public class Tuple<T1, T2>
{
	public T1 Item1 { get; set; }
	public T2 Item2 { get; set; }

	public Tuple(T1 item1, T2 item2)
	{
		Item1 = item1;
		Item2 = item2;
	}
}

// Usage
var tuple = new Tuple<string, int>("Alice", 30);
Console.WriteLine($"{tuple.Item1}: {tuple.Item2}");
```

---

## 3. Generic Methods

### Simple Generic Method

```csharp
public class Utilities
{
	// Generic method that works with any type
	public static T GetDefault<T>()
	{
		return default(T);  // null for reference types, 0/false for value types
	}

	public static void Print<T>(T value)
	{
		Console.WriteLine($"Value: {value}, Type: {typeof(T).Name}");
	}
}

// Usage
int defaultInt = Utilities.GetDefault<int>();      // 0
string defaultString = Utilities.GetDefault<string>();  // null
Utilities.Print<int>(42);       // Output: Value: 42, Type: Int32
Utilities.Print<string>("Hi");  // Output: Value: Hi, Type: String
```

**Time Complexity:** O(1) for generic method dispatch

### Generic Method with Multiple Parameters

```csharp
public static T Max<T>(T a, T b) where T : IComparable<T>
{
	return a.CompareTo(b) > 0 ? a : b;
}

// Usage
Console.WriteLine(Max(10, 20));        // 20
Console.WriteLine(Max("Apple", "Zoo")); // Zoo
```

---

## 4. Generic Constraints (where Clauses)

Constraints limit what types can be substituted for a type parameter.

### where T : class (Reference Type Constraint)

```csharp
public class Repository<T> where T : class
{
	// T must be a reference type (class, not struct, int, etc.)

	public void Store(T item)
	{
		if (item == null)  // Can check null for reference types
			throw new ArgumentNullException();
	}
}

// Valid: string and object are classes
var stringRepo = new Repository<string>();
var objectRepo = new Repository<object>();

// Invalid: int is a struct
// var intRepo = new Repository<int>();  // Compilation error
```

**Time Complexity:** O(1) constraint check (compile-time)

### where T : struct (Value Type Constraint)

```csharp
public class ValueWrapper<T> where T : struct
{
	// T must be a value type (int, double, bool, custom struct, etc.)

	private T? value;  // Can use nullable

	public ValueWrapper(T val)
	{
		value = val;
	}
}

// Valid: int is a struct
var intWrapper = new ValueWrapper<int>(42);

// Invalid: string is a class
// var stringWrapper = new ValueWrapper<string>("text");  // Compilation error
```

### where T : new() (Parameterless Constructor Constraint)

```csharp
public class Factory<T> where T : new()
{
	// T must have a parameterless constructor

	public T CreateInstance()
	{
		return new T();  // Can call parameterless constructor
	}
}

// Valid: List<int> has parameterless constructor
var listFactory = new Factory<List<int>>();
var newList = listFactory.CreateInstance();  // Creates new List<int>

// Invalid: string doesn't have parameterless constructor
// var stringFactory = new Factory<string>();  // Compilation error
```

### where T : IComparable<T> (Interface Constraint)

```csharp
public class SortedPair<T> where T : IComparable<T>
{
	private T first, second;

	public SortedPair(T a, T b)
	{
		// T must implement IComparable for comparison
		if (a.CompareTo(b) <= 0)
		{
			first = a;
			second = b;
		}
		else
		{
			first = b;
			second = a;
		}
	}

	public T Min => first;
	public T Max => second;
}

// Valid: int implements IComparable<int>
var sortedInts = new SortedPair<int>(10, 5);
Console.WriteLine($"Min: {sortedInts.Min}, Max: {sortedInts.Max}");  // Min: 5, Max: 10

// Valid: string implements IComparable<string>
var sortedStrings = new SortedPair<string>("Zebra", "Apple");
Console.WriteLine($"Min: {sortedStrings.Min}, Max: {sortedStrings.Max}");  // Min: Apple, Max: Zebra
```

**Time Complexity:** O(1) for constraint comparisons

### where T : BaseClass (Base Class Constraint)

```csharp
public abstract class Animal
{
	public abstract void MakeSound();
}

public class AnimalCare<T> where T : Animal
{
	// T must be Animal or derived from Animal

	public void CareForAnimal(T animal)
	{
		animal.MakeSound();  // Can call Animal methods
	}
}

public class Dog : Animal
{
	public override void MakeSound() => Console.WriteLine("Woof!");
}

// Valid: Dog derives from Animal
var dogCare = new AnimalCare<Dog>();
dogCare.CareForAnimal(new Dog());

// Invalid: string doesn't derive from Animal
// var stringCare = new AnimalCare<string>();  // Compilation error
```

---

## 5. Multiple Constraints

A single type parameter can have multiple constraints.

```csharp
public class DataValidator<T> where T : class, IComparable<T>, new()
{
	// T must satisfy ALL constraints:
	// 1. Be a reference type (class)
	// 2. Implement IComparable<T>
	// 3. Have a parameterless constructor

	public T Validate(T obj)
	{
		if (obj == null)
			throw new ArgumentNullException();

		return obj;
	}
}

// string: class (✓), IComparable<string> (✓), new() (✗)
// Can't use string because it doesn't have parameterless constructor

// Custom class that satisfies all constraints
public class Person : IComparable<Person>
{
	public string Name { get; set; }

	public Person()  // Parameterless constructor
	{
		Name = "";
	}

	public int CompareTo(Person other)
	{
		return Name.CompareTo(other?.Name);
	}
}

// Valid: Person satisfies all constraints
var validator = new DataValidator<Person>();
var person = validator.Validate(new Person { Name = "Alice" });
```

---

## 6. Generic Constraints Combinations

### Common Patterns

| Constraint | Meaning | Example |
|-----------|---------|---------|
| `where T : class` | T is a reference type | `Repository<T> where T : class` |
| `where T : struct` | T is a value type | `ValueCache<T> where T : struct` |
| `where T : new()` | T has parameterless constructor | `Factory<T> where T : new()` |
| `where T : IInterface` | T implements an interface | `Processor<T> where T : IComparable<T>` |
| `where T : BaseClass` | T inherits from a base class | `Handler<T> where T : Exception` |
| `where T : U` | T must derive from U (another type param) | `Comparer<T, U> where T : U` |

### Type Parameter Dependencies

```csharp
public class Container<T, U> 
	where T : class 
	where U : T  // U must be derived from T
{
	public void Store(T baseItem, U derivedItem)
	{
		// U is guaranteed to be compatible with T
	}
}

public class Animal { }
public class Dog : Animal { }

// Valid: Dog derives from Animal
var container = new Container<Animal, Dog>();

// Invalid: string doesn't derive from Animal
// var invalidContainer = new Container<Animal, string>();  // Compilation error
```

---

## 7. Generic Collections

### Generic Dictionary

```csharp
public class Cache<TKey, TValue > 
	where TKey : notnull  // TKey cannot be null
	where TValue : class
{
	private Dictionary<TKey, TValue> items = new();

	public void Store(TKey key, TValue value)
	{
		items[key] = value;
	}

	public TValue Retrieve(TKey key)
	{
		return items.TryGetValue(key, out var value) ? value : null;
	}
}

// Usage
var cache = new Cache<int, string>();
cache.Store(1, "One");
cache.Store(2, "Two");
Console.WriteLine(cache.Retrieve(1));  // One
```

**Time Complexity:** O(1) average for dictionary operations

---

## 8. Covariance and Contravariance

### Covariance (out T)

```csharp
// Covariant interface: T only appears in return positions
public interface IProducer<out T>
{
	T Produce();
}

public class StringProducer : IProducer<string>
{
	public string Produce() => "Hello";
}

// Covariance: IProducer<string> is compatible with IProducer<object>
IProducer<object> producer = new StringProducer();
object obj = producer.Produce();  // Works: string is object
```

### Contravariance (in T)

```csharp
// Contravariant interface: T only appears in parameter positions
public interface IConsumer<in T>
{
	void Consume(T item);
}

public class ObjectConsumer : IConsumer<object>
{
	public void Consume(object item) => Console.WriteLine(item);
}

// Contravariance: IConsumer<object> is compatible with IConsumer<string>
IConsumer<string> consumer = new ObjectConsumer();
consumer.Consume("Hello");  // Works: object can accept string
```

**Use Cases:**
- **Covariance:** Producer interfaces (returns T)
- **Contravariance:** Consumer interfaces (accepts T)

---

## 9. Generic Constraints in Practice

### Real-World Example: Sorted Stack

```csharp
public class SortedStack<T> where T : IComparable<T>
{
	private List<T> items = new();

	public void Push(T item)
	{
		// Insert in sorted order
		int index = items.Count;
		for (int i = 0; i < items.Count; i++)
		{
			if (item.CompareTo(items[i]) < 0)
			{
				index = i;
				break;
			}
		}
		items.Insert(index, item);
	}

	public T Pop()
	{
		if (items.Count == 0)
			throw new InvalidOperationException("Stack is empty");

		T item = items[items.Count - 1];
		items.RemoveAt(items.Count - 1);
		return item;
	}

	public bool IsEmpty => items.Count == 0;
}

// Usage
var stack = new SortedStack<int>();
stack.Push(5);
stack.Push(3);
stack.Push(7);
Console.WriteLine(stack.Pop());  // 7
Console.WriteLine(stack.Pop());  // 5
Console.WriteLine(stack.Pop());  // 3
```

**Time Complexity:** 
- Push: O(n) (insertion sort)
- Pop: O(1)

---

## 10. Best Practices

### Do's ✓
- Use constraints to enforce requirements
- Use `where T : class` for reference type operations
- Use `where T : IComparable<T>` for sortable types
- Use `out` for producer interfaces (covariance)
- Use `in` for consumer interfaces (contravariance)

### Don'ts ✗
- Avoid overly complex constraint chains
- Avoid multiple type parameters without constraints
- Don't use `where T : object` (everything inherits from object)
- Don't confuse covariance with contravariance

---

## 11. Generic Constraints Summary Table

| Constraint | Allows | Restricts |
|-----------|--------|-----------|
| `where T : class` | Classes, delegates, interfaces | Structs, primitives |
| `where T : struct` | Structs, primitives, Nullable<T> | Classes, delegates |
| `where T : new()` | Types with parameterless constructor | Types without it |
| `where T : IInterface` | Types implementing interface | Other types |
| `where T : BaseClass` | BaseClass and derived types | Unrelated types |
| `where T : notnull` | Non-nullable types | Nullable reference types |
| `where T : U` | Types derived from U | Unrelated types |

---

## Key Takeaways

1. **Generics** provide type safety without sacrificing flexibility
2. **Constraints** restrict generic types to meet specific requirements
3. **Multiple constraints** are useful but can reduce reusability
4. **Covariance/Contravariance** enable flexible type compatibility
5. **Generic collections** (List<T>, Dictionary<K,V>) are O(1) per operation
6. **No runtime overhead** – generics are compiled to efficient code
