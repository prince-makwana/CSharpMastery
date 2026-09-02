# Project 10: Records & Modern Types

## Overview
Records (C# 9.0+) provide immutable, value-based equality out-of-the-box. Primary constructors (C#12+) reduce boilerplate. Together they enable concise, expressive data modeling—ideal for DTOs, domain models, and pattern matching. Covered: record classes vs structs, with expressions, deconstruction, and modern inheritance.

---

## 1. Introduction to Records

### What is a Record?
A reference type optimized for **data** (not behavior):
- **Immutable by default** (properties init-only)
- **Value-based equality** (compares contents, not reference)
- **Concise syntax** with built-in `ToString()`, `GetHashCode()`, `Equals()`

```csharp
// C# 9.0+ – record class (declaration)
public record Person(string Name, int Age);

// Usage
var p1 = new Person("Alice", 30);
var p2 = new Person("Alice", 30);

Console.WriteLine(p1 == p2);  // true (value equality, not reference)
```

**Time Complexity:**
- **Creation:** O(1)
- **Equality check:** O(k) where k = number of properties
- **Hash code:** O(k)

---

## 2. Record Classes

### Syntax

```csharp
// Positional record (primary constructor style)
public record Person(string Name, int Age);

// With additional members
public record Person(string Name, int Age)
{
	public override string ToString() => $"{Name}, age {Age}";
}

// Conventional style (if preferred)
public record Person
{
	public string Name { get; init; }
	public int Age { get; init; }
}
```

### Immutability

Properties are `init`-only (cannot modify after construction):

```csharp
var p = new Person("Alice", 30);
// p.Name = "Bob";  // Error – init-only
```

### Value Equality

Two records are equal if all properties match:

```csharp
var p1 = new Person("Alice", 30);
var p2 = new Person("Alice", 30);
var p3 = new Person("Bob", 30);

Console.WriteLine(p1 == p2);  // true (same values)
Console.WriteLine(p1 == p3);  // false (different Name)
Console.WriteLine(object.ReferenceEquals(p1, p2));  // false (different objects)
```

**Time Complexity:** O(k) where k = properties (compare each field)

---

## 3. Record Structs (C# 10+)

### Value Type Alternative

```csharp
public record struct Point(double X, double Y);
```

**Characteristics:**
- Value type (stack allocation)
- Immutable by default
- Value equality (like regular records)
- More memory-efficient for small data

### Record Struct vs Record Class

| Feature | Record Class | Record Struct |
|---------|-------------|---------------|
| Type | Reference | Value |
| Allocation | Heap | Stack (or inline) |
| Null | Can be null | Not nullable (unless `Point?`) |
| Equality | By value | By value |
| Immutability | init-only | init-only |
| Inheritance | Supported | Not supported (sealed) |

---

## 4. With Expression (Non-Destructive Mutation)

### Copy with Changes

```csharp
var p1 = new Person("Alice", 30);

// Create copy with one property changed
var p2 = p1 with { Age = 31 };

Console.WriteLine(p1);  // Person { Name = Alice, Age = 30 }
Console.WriteLine(p2);  // Person { Name = Alice, Age = 31 }
```

**Time Complexity:** O(k) where k = properties (copies all for new instance)

### Benefits

```csharp
// Without `with`: manual copying
var original = new Person("Alice", 30);
var updated = new Person(original.Name, 31);  // Verbose

// With `with`: concise update
var updated = original with { Age = 31 };  // Clean
```

---

## 5. Primary Constructors (C# 12+)

### Syntax

```csharp
public record Person(string Name, int Age)
{
	// Parameters (Name, Age) are in scope throughout class
	public string DisplayName => Name.ToUpper();

	public void PrintInfo()
	{
		Console.WriteLine($"{Name}, {Age}");  // Can access Name, Age directly
	}
}
```

### Non-Record Classes (C# 12+)

```csharp
public class Employee(string Name, int Salary)
{
	public string Name { get; } = Name;
	public int Salary { get; } = Salary;
}
```

**Benefits:**
- Parameters captured automatically
- Reduces boilerplate
- Cleaner for data-heavy classes

---

## 6. Record Inheritance

### Base Record

```csharp
public record Person(string Name, int Age);
```

### Derived Record

```csharp
public record Employee(string Name, int Age, string Department) 
	: Person(Name, Age)
{
}

var emp = new Employee("Alice", 30, "Engineering");
Console.WriteLine(emp.Name);  // Alice (inherited)
Console.WriteLine(emp.Department);  // Engineering (own)
```

**Time Complexity:** O(k)

---

## 7. Deconstruction

Records support tuple-like deconstruction:

```csharp
var person = new Person("Alice", 30);

// Deconstruct
(string name, int age) = person;

Console.WriteLine(name);  // Alice
Console.WriteLine(age);   // 30

// With ignore
(string n, _) = person;
```

**Time Complexity:** O(1)

---

## 8. Negation of Value Equality

### Traditional Classes (Reference Equality)

```csharp
public class PersonClass
{
	public string Name { get; set; }
	public int Age { get; set; }
}

var p1 = new PersonClass { Name = "Alice", Age = 30 };
var p2 = new PersonClass { Name = "Alice", Age = 30 };

Console.WriteLine(p1 == p2);  // false (different objects)
```

### Records (Value Equality)

```csharp
public record Person(string Name, int Age);

var p1 = new Person("Alice", 30);
var p2 = new Person("Alice", 30);

Console.WriteLine(p1 == p2);  // true (same values)
```

---

## 9. Practical Patterns

### Data Transfer Object (DTO)

```csharp
public record PersonDto(string Name, int Age, string Email);

// Easy to create, pass, compare
var dto1 = new PersonDto("Alice", 30, "alice@example.com");
var dto2 = new PersonDto("Alice", 30, "alice@example.com");

if (dto1 == dto2)
{
	Console.WriteLine("Data matches");
}
```

### Pattern Matching

```csharp
public record Result(bool Success, string Message);

var result = new Result(false, "Invalid input");

string response = result switch
{
	Result(true, _) => "Operation succeeded",
	Result(false, "Invalid input") => "Please check your input",
	Result(false, _) => "Unknown error",
};
```

### Domain Model

```csharp
public record Order(int OrderId, string CustomerId, decimal Total)
{
	public bool IsValid() => Total > 0;
}

var order = new Order(1, "CUST123", 99.99m);
if (order.IsValid())
{
	var discounted = order with { Total = order.Total * 0.9m };
}
```

---

## 10. Mutable Records (Rare)

Although discouraged, records can have mutable properties:

```csharp
public record Person(string Name)
{
	public int Age { get; set; }  // Mutable (not init-only)
}

var p = new Person("Alice");
p.Age = 30;  // OK – mutable property

// Still uses value equality for all properties
```

**Best Practice:** Keep records immutable for predictability.

---

## 11. Built-in Members

### ToString()

```csharp
var person = new Person("Alice", 30);
Console.WriteLine(person);  // Person { Name = Alice, Age = 30 }
```

### GetHashCode() & Equals()

```csharp
var p1 = new Person("Alice", 30);
var p2 = new Person("Alice", 30);

Console.WriteLine(p1.GetHashCode() == p2.GetHashCode());  // true
Console.WriteLine(p1.Equals(p2));  // true
```

### Deconstruction (Automatically Generated)

```csharp
var (name, age) = person;
```

---

## 12. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Record creation | O(1) | Property assignment |
| Equality check | O(k) | k = number of properties |
| GetHashCode() | O(k) | Combines hashes of all properties |
| With expression | O(k) | Copies all properties to new instance |
| Deconstruction | O(1) | Syntactic sugar, no runtime cost |
| Reference equality (ReferenceEquals) | O(1) | Object identity check |

---

## 13. Interview Tips

1. **Records for Data:** Use records for immutable data (DTOs, domain models); classes for behavior.

2. **Value Equality:** Records compare contents; classes compare references. Impacts collections (HashSet, Dictionary).

3. **Primary Constructors:** Reduces boilerplate; parameters available throughout class (C# 12+).

4. **With Expression:** Elegant non-destructive mutation for immutable types.

5. **Record Structs:** Choose when small, immutable data + stack allocation preferred (C# 10+).

6. **Pattern Matching:** Records work seamlessly with switch expressions and pattern matching.

7. **Inheritance:** Records support inheritance; be mindful of equality with derived types (base + derived properties compared).

---

## 14. Modern C# Features Summary

- **C# 9.0:** Records, nullable reference types, positional patterns
- **C# 10.0:** Record structs, global using statements, file-scoped types
- **C# 11.0:** Static abstract members, required members, raw string literals
- **C# 12.0:** Primary constructors, collection expressions, inline arrays

---

## References
- [Records (C# 9.0)](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/types/records)
- [Record Structs (C# 10.0)](https://devblogs.microsoft.com/dotnet/announcing-csharp-10/)
- [With Expression](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression)
- [Primary Constructors (C# 12.0)](https://devblogs.microsoft.com/dotnet/primary-constructors-in-csharp-12/)
- [Pattern Matching](https://docs.microsoft.com/en-us/dotnet/csharp/pattern-matching)
