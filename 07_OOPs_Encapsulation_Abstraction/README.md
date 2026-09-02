# Project 07: OOPs Encapsulation & Abstraction

## Overview
Encapsulation hides internal implementation details; Abstraction defines contracts for operations. Together they enforce Information Hiding principle, reducing coupling and enabling maintainability. Covered: access modifiers, properties, abstract classes, and modern init-only patterns.

---

## 1. Access Modifiers

### Visibility Levels

| Modifier | Class | Assembly | Outside |
|----------|-------|----------|---------|
| `public` | ✓ | ✓ | ✓ |
| `protected` | ✓ | ✓ | Only subclasses |
| `internal` | ✓ | ✓ | ✗ |
| `private` | ✓ | ✗ | ✗ |
| `protected internal` | ✓ | ✓ | Subclasses + same assembly |
| `private protected` | ✓ | ✗ (subclasses only) | ✗ |

### Best Practice Hierarchy

```csharp
public class BankAccount
{
	// Private: Only this class accesses
	private decimal _balance;

	// Protected: Subclasses can override
	protected virtual void OnWithdraw(decimal amount) { }

	// Internal: Visible within assembly only
	internal void AuditLog() { }

	// Public: External API
	public decimal GetBalance() => _balance;
}
```

**Time Complexity:** O(1) – access modifiers are compile-time only

---

## 2. Property Encapsulation

### Auto-Properties

```csharp
class Person
{
	public string Name { get; set; }      // Both getter & setter
	public int Age { get; private set; }  // Public get, private set
	public string Id { get; }             // Read-only (C# 6.0+)
}
```

**Time Complexity:** O(1) – compiled to field access

### Init-Only Properties (C# 9.0+)

Allow assignment only during initialization, then become immutable.

```csharp
public class Employee
{
	public string Name { get; init; }    // Can only be set during initialization
	public int EmployeeId { get; init; }

	public string Department { get; set; }  // Regular property (mutable)
}

// Usage
var emp = new Employee { Name = "Alice", EmployeeId = 101 };
// emp.Name = "Bob";  // Compiler error – readonly after init
emp.Department = "Sales";  // OK – regular property
```

**Advantages:**
- Enforces immutability for key fields
- More readable than readonly fields
- Enables value-based equality easily

**Time Complexity:** O(1)

### Property Backing Fields

```csharp
private int _age;

public int Age
{
	get => _age;
	set => _age = value >= 0 ? value : throw new ArgumentException();
}
```

**Time Complexity:** O(1) for simple getter/setter; O(n) for validation

### Computed Properties

```csharp
public class Rectangle
{
	public double Width { get; set; }
	public double Height { get; set; }

	// Computed property – no backing field
	public double Area => Width * Height;  // O(1)
}
```

---

## 3. Abstract Classes

## Purpose
Define a contract (abstract methods) that subclasses **must implement**. Cannot instantiate directly.

### Syntax

```csharp
public abstract class Animal
{
	// Concrete method (optional)
	public void Sleep()
	{
		Console.WriteLine("Zzz...");
	}

	// Abstract method – subclasses must implement
	public abstract void MakeSound();

	// Abstract property – subclasses must implement
	public abstract string Species { get; }
}

public class Dog : Animal
{
	public override void MakeSound() => Console.WriteLine("Woof!");

	public override string Species => "Canis familiaris";
}
```

**Time Complexity:** O(1) for method calls (virtual dispatch via VTable)

### Abstract vs Concrete Methods

```csharp
public abstract class Shape
{
	// Concrete (implemented)
	public string Name { get; set; }

	public void PrintName() => Console.WriteLine(Name);

	// Abstract (no implementation)
	public abstract double Area();
	public abstract void Draw();
}
```

### Sealed Methods

Prevent subclass override:

```csharp
public abstract class Animal
{
	public virtual void Eat() => Console.WriteLine("Eating...");

	// Subclass can override
	public abstract void MakeSound();
}

public class Dog : Animal
{
	public sealed override void Eat() => Console.WriteLine("Dog eats bone");

	// Derived classes CANNOT override sealed Eat()
}
```

---

## 4. Encapsulation Best Practices

### Hiding Implementation Details

```csharp
// Good: Encapsulates internal list
public class StudentList
{
	private List<string> _students = new();

	public void AddStudent(string name) => _students.Add(name);

	public int Count => _students.Count;

	public IEnumerable<string> GetStudents() => _students.AsReadOnly();
}

// Bad: Exposes internal list
public class BadStudentList
{
	public List<string> Students { get; set; } = new();  // Caller can modify list directly
}
```

**Benefit:** Implementation can change without affecting callers

### Property Validation

```csharp
private int _age;

public int Age
{
	get => _age;
	set
	{
		if (value < 0 || value > 150)
			throw new ArgumentException("Age must be 0-150");
		_age = value;
	}
}
```

**Time Complexity:** O(1) for simple validation; O(n) for complex checks

---

## 5. Inheritance & Polymorphism via Abstract Classes

### Virtual Method Override

```csharp
public abstract class Employee
{
	public abstract decimal CalculateBonus();
}

public class Manager : Employee
{
	public decimal Salary { get; set; }

	public override decimal CalculateBonus() => Salary * 0.20m;  // 20%
}

public class Developer : Employee
{
	public decimal Salary { get; set; }

	public override decimal CalculateBonus() => Salary * 0.10m;  // 10%
}

// Usage
Employee emp1 = new Manager { Salary = 100000 };
Employee emp2 = new Developer { Salary = 80000 };

decimal bonus1 = emp1.CalculateBonus();  // 20,000
decimal bonus2 = emp2.CalculateBonus();  // 8,000
```

**Time Complexity:** O(1) for virtual method call (VTable lookup)

### Abstract Property Override

```csharp
public abstract class Vehicle
{
	public abstract int Wheels { get; }
}

public class Car : Vehicle
{
	public override int Wheels => 4;
}

public class Motorcycle : Vehicle
{
	public override int Wheels => 2;
}
```

---

## 6. Modern C# Abstraction Features

### Init-Only Abstract Properties

```csharp
public abstract class Document
{
	public abstract string Title { get; init; }
	public abstract string Content { get; set; }
}

public class Article : Document
{
	public override string Title { get; init; }
	public override string Content { get; set; }
}
```

### Default Interface Methods (See Project 09)
Can provide implementation in interfaces (more flexible than abstract).

---

## 7. Practical Patterns

### Template Method Pattern

Abstract class defines skeleton; subclasses fill details:

```csharp
public abstract class DataProcessor
{
	public void Process()  // Template method
	{
		LoadData();      // Abstract – subclass implements
		TransformData(); // Abstract
		SaveData();      // Abstract
	}

	protected abstract void LoadData();
	protected abstract void TransformData();
	protected abstract void SaveData();
}

public class CSVProcessor : DataProcessor
{
	protected override void LoadData() => Console.WriteLine("Load CSV");
	protected override void TransformData() => Console.WriteLine("Parse CSV");
	protected override void SaveData() => Console.WriteLine("Save results");
}
```

### Strategy Pattern (compared to Abstract)

```csharp
// Abstract class approach (inheritance-based)
public abstract class SortStrategy
{
	public abstract void Sort(int[] arr);
}

// Interface approach (composition-based, more flexible)
public interface ISortStrategy
{
	void Sort(int[] arr);
}
```

---

## 8. Access Modifiers in Practice

```csharp
public class BankAccount
{
	// Private: Internal state, no external access
	private decimal _balance;

	// Protected: Subclasses can access
	protected virtual void LogTransaction(string description) { }

	// Public: External API
	public decimal Deposit(decimal amount)
	{
		if (amount <= 0) throw new ArgumentException();
		_balance += amount;
		LogTransaction($"Deposited {amount}");
		return _balance;
	}
}

public class SavingsAccount : BankAccount
{
	protected override void LogTransaction(string description)
	{
		// Access protected method
		Console.WriteLine($"[SAVINGS] {description}");
	}
}
```

**Time Complexity:** All O(1)

---

## 9. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Access modifiers | O(1) | Compile-time enforcement |
| Property getter/setter | O(1) | Direct field access |
| Auto-property | O(1) | Compiled to field ops |
| Init-only property | O(1) | Immutable after init |
| Abstract method call | O(1) | VTable lookup |
| Virtual override | O(1) | Dynamic dispatch |
| Computed property | O(1-n) | Depends on calculation |
| Validation in setter | O(1-n) | Depends on checks |

---

## 10. Interview Tips

1. **Encapsulation:** Hide implementation; expose minimal public API. Reduces coupling.

2. **Init-Only Properties:** Prefer over readonly fields for cleaner syntax (C# 9.0+).

3. **Abstract Classes:** Use when subclasses share common behavior (constructor, concrete methods).

4. **Access Levels:** Default to `private`; escalate to `protected` or `public` as needed.

5. **Validation:** Place in property setter, not constructor, for reusable checks.

6. **Sealed Override:** Prevent unwanted further overrides in derived classes.

7. **Template Method:** Abstract class skeleton with abstract methods for subclass details.

---

## References
- [Access Modifiers](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/access-modifiers)
- [Properties](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties)
- [Init-Only Properties (C# 9.0)](https://devblogs.microsoft.com/dotnet/c-9-0-on-the-record/)
- [Abstract Classes and Methods](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
