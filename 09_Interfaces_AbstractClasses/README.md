# Project 09: Interfaces & Abstract Classes

## Overview
Interfaces define contracts (what objects can do); Abstract classes provide structure and shared code. Modern C# (8.0+) blurs the line with default interface methods. Covered: explicit interface implementation, default methods, interface inheritance, and design patterns.

---

## 1. Interfaces vs Abstract Classes

### Interfaces: Contracts Only
```csharp
public interface IVehicle
{
	void Start();
	int GetMaxSpeed();
}
```
- **Define what** an object can do
- **No implementation** (traditionally)
- **Multiple inheritance** allowed
- **No state** (no fields)
- **Lighter weight** – just methods/properties

### Abstract Classes: Contracts + Shared Code
```csharp
public abstract class Vehicle
{
	public string Make { get; set; }

	public virtual void Start() { }  // Shared code

	public abstract int GetMaxSpeed();  // Contract
}
```
- **Define what + how** (partial)
- **Mix of implementation** and contracts
- **Single inheritance** only
- **Can have state** (fields, constructors)
- **Heavier** – more structure

### When to Use

| Scenario | Interface | Abstract Class |
|----------|-----------|-----------------|
| Unrelated types | ✓ | ✗ |
| "is-a" relationship | ✗ | ✓ |
| Shared state/logic | ✗ | ✓ |
| Multiple contracts | ✓ | ✗ |
| Define behavior only | ✓ | ✗ |

---

## 2. Basic Interface Usage

### Implementing Interfaces

```csharp
public interface IShape
{
	double Area { get; }
	void Draw();
}

public class Circle : IShape
{
	public double Radius { get; set; }

	public double Area => Math.PI * Radius * Radius;

	public void Draw() => Console.WriteLine("Drawing circle");
}

// Usage
IShape shape = new Circle { Radius = 5 };
shape.Draw();
double area = shape.Area;
```

**Time Complexity:** O(1) for method calls (VTable lookup)

### Multiple Interface Implementation

```csharp
public interface IMovable
{
	void Move();
}

public interface IDrawable
{
	void Draw();
}

public class AnimatedShape : IDrawable, IMovable
{
	public void Draw() => Console.WriteLine("Drawing");
	public void Move() => Console.WriteLine("Moving");
}
```

---

## 3. Explicit Interface Implementation

When two interfaces have same method name, implement explicitly.

```csharp
public interface IAnimal
{
	void Speak();
}

public interface IRobot
{
	void Speak();
}

public class Hybrid : IAnimal, IRobot
{
	// Explicit: Called via interface reference
	void IAnimal.Speak() => Console.WriteLine("Woof");

	void IRobot.Speak() => Console.WriteLine("Beep boop");
}

// Usage
Hybrid h = new Hybrid();
// h.Speak();  // Ambiguous – which interface?

var animal = (IAnimal)h;
animal.Speak();  // Calls IAnimal.Speak() – "Woof"

var robot = (IRobot)h;
robot.Speak();  // Calls IRobot.Speak() – "Beep boop"
```

**Time Complexity:** O(1)

---

## 4. Default Interface Methods (C# 8.0+)

### Providing Implementation in Interface

```csharp
public interface ILogger
{
	void Log(string message);  // Abstract (no body)

	void LogError(string error)  // Default – has implementation
	{
		Log($"ERROR: {error}");
	}
}

public class ConsoleLogger : ILogger
{
	public void Log(string message) => Console.WriteLine(message);

	// LogError inherited from interface – no need to implement
}

var logger = new ConsoleLogger();
logger.LogError("Something failed");  // Calls default implementation
```

**Benefits:**
- Add methods to interface without breaking implementers
- Provide common utility methods
- Gradual evolution of interfaces

**Time Complexity:** O(1)

### Polymorphic Default Methods

```csharp
public interface IShape
{
	void Draw();

	void DrawTwice()  // Default implementation
	{
		Draw();
		Draw();
	}
}

public class Circle : IShape
{
	public void Draw() => Console.WriteLine("●");
}

IShape shape = new Circle();
shape.DrawTwice();  // ●●
```

---

## 5. Interface Inheritance

Interfaces can inherit from other interfaces.

```csharp
public interface IAnimal
{
	void Eat();
}

public interface IPredator : IAnimal
{
	void Hunt();  // Plus inherited Eat()
}

public class Lion : IPredator
{
	public void Eat() => Console.WriteLine("Eating");
	public void Hunt() => Console.WriteLine("Hunting");
}
```

**Time Complexity:** O(1)

---

## 6. Static Members in Interfaces (C# 11+)

```csharp
public interface IService
{
	static abstract string ServiceName { get; }

	static void Configure() => Console.WriteLine("Configured");
}

public class EmailService : IService
{
	public static string ServiceName => "Email Service";

	public static void Configure() => Console.WriteLine("Email configured");
}

// Called on type, not instance
EmailService.Configure();
```

---

## 7. Practical Patterns

### Dependency Injection Pattern

```csharp
public interface IRepository
{
	User GetUser(int id);
	void SaveUser(User user);
}

public class UserService
{
	private readonly IRepository _repo;

	public UserService(IRepository repo)  // Inject dependency
	{
		_repo = repo;
	}

	public void UpdateUser(int id, string name)
	{
		var user = _repo.GetUser(id);
		user.Name = name;
		_repo.SaveUser(user);
	}
}

// Usage
IRepository repo = new DatabaseRepository();
var service = new UserService(repo);  // Inject
```

**Benefit:** Loose coupling; easy to switch implementations

### Strategy Pattern

```csharp
public interface ISortStrategy
{
	void Sort(int[] arr);
}

public class QuickSortStrategy : ISortStrategy
{
	public void Sort(int[] arr) { /* quick sort */ }
}

public class Sorter
{
	private readonly ISortStrategy _strategy;

	public Sorter(ISortStrategy strategy)
	{
		_strategy = strategy;
	}

	public void SortArray(int[] arr) => _strategy.Sort(arr);
}
```

---

## 8. Abstract Class vs Interface Example

### Complex Scenario: Logger Hierarchy

**Using Abstract Class:**
```csharp
public abstract class Logger
{
	public abstract void Write(string message);

	public void Log(string message)  // Shared behavior
	{
		Write($"[{DateTime.Now:HH:mm:ss}] {message}");
	}
}

public class FileLogger : Logger
{
	public override void Write(string message) { /* file I/O */ }
}
```

**Using Interface:** (when no shared code needed)
```csharp
public interface ILogger
{
	void Log(string message);
}
```

### Combined Approach:
```csharp
public abstract class BaseLogger : ILogger  // Abstract + Interface
{
	public abstract void Write(string message);

	public void Log(string message)
	{
		Write($"[{DateTime.Now}] {message}");
	}
}
```

---

## 9. Constraints in Generic Interfaces

```csharp
public interface IRepository<T> where T : IEntity
{
	T GetById(int id);
	void Save(T entity);
}

public class UserRepository : IRepository<User>
{
	// User must implement IEntity
	public User GetById(int id) { /* ... */ }
	public void Save(User user) { /* ... */ }
}
```

**Time Complexity:** O(1)

---

## 10. Interface Segregation Principle

"Don't force implementations to depend on methods they don't use."

### Bad: Bloated Interface
```csharp
public interface IWorker
{
	void Work();
	void Eat();
	void Sleep();
}

public class Robot : IWorker
{
	public void Work() { }
	public void Eat() { }    // Robots don't eat!
	public void Sleep() { }  // Robots don't sleep!
}
```

### Good: Segregated Interfaces
```csharp
public interface IWorker
{
	void Work();
}

public interface IAnimal
{
	void Eat();
	void Sleep();
}

public class Robot : IWorker
{
	public void Work() { }  // Only what's needed
}

public class Human : IWorker, IAnimal
{
	public void Work() { }
	public void Eat() { }
	public void Sleep() { }
}
```

---

## 11. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Method call via interface | O(1) | VTable lookup (indirect) |
| Explicit implementation | O(1) | Compile-time resolution |
| Default interface method | O(1) | No runtime cost |
| Interface cast | O(1) | Type check + cast |
| Multiple interface inheritance | O(1) | Resolved at compile-time |

---

## 12. Interview Tips

1. **Interface vs Abstract:** Interfaces for contracts (unrelated types); Abstract for "is-a" with shared code.

2. **Default Methods:** Added in C# 8.0 for backward compatibility; allows interface evolution without breaking implementers.

3. **Explicit Implementation:** Use when interface methods overlap (same name, different logic) to avoid ambiguity.

4. **Polymorphism:** Both interfaces and abstract classes enable, but interfaces are more flexible (multiple inheritance).

5. **Dependency Injection:** Depend on interfaces, not concrete types → loose coupling.

6. **Interface Segregation:** Many client-specific interfaces > one general interface.

7. **Duck Typing:** Interfaces enable "if it quacks like a duck" behavior (structural typing).

---

## References
- [Interfaces](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces)
- [Abstract Classes](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
- [Default Interface Members (C# 8.0)](https://devblogs.microsoft.com/dotnet/default-interface-members-in-csharp-8-0/)
- [Static Abstract Members (C# 11)](https://devblogs.microsoft.com/dotnet/static-abstract-members-in-interfaces/)
- [Explicit Interface Implementation](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/interfaces/explicit-interface-implementation)
