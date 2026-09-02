# Project 08: Inheritance & Polymorphism

## Overview
Inheritance enables code reuse and hierarchies; Polymorphism allows treating objects by their base type. Covered: virtual methods, override, sealed classes/methods, base keyword, method overloading vs overriding, and practical design patterns.

---

## 1. Inheritance Basics

### What is Inheritance?
A derived class inherits members (fields, methods, properties) from a base class.

```csharp
public class Vehicle
{
	public string Make { get; set; }
	public int Year { get; set; }

	public virtual void Start() => Console.WriteLine("Engine started");
}

public class Car : Vehicle
{
	public int NumDoors { get; set; }

	public override void Start()
	{
		Console.WriteLine("Car engine rumbles to life");
	}
}

var car = new Car { Make = "Toyota", Year = 2023, NumDoors = 4 };
car.Start();  // Calls overridden method
```

**Time Complexity:** O(1) for member access; O(1) for method call

### Single Inheritance
C# supports single inheritance only (one base class). For multiple behaviors, use interfaces.

```csharp
public class Dog : Animal { }      // OK – single inheritance

// public class Dog : Animal, Pet { }  // Error – multiple class inheritance
```

---

## 2. Virtual Methods & Override

### Virtual Method
Marked `virtual`, can be overridden in subclasses. Enables dynamic dispatch (polymorphism).

```csharp
public class Shape
{
	public virtual double Area()
	{
		return 0;
	}
}

public class Circle : Shape
{
	public double Radius { get; set; }

	public override double Area() => Math.PI * Radius * Radius;
}

public class Rectangle : Shape
{
	public double Width { get; set; }
	public double Height { get; set; }

	public override double Area() => Width * Height;
}
```

**Time Complexity:** O(1) for virtual method call (VTable lookup via pointer)

### Override vs Shadowing

```csharp
// Correct: Override (polymorphic)
public class Dog : Animal
{
	public override void MakeSound() => Console.WriteLine("Woof");
}

// Wrong: Shadowing (non-polymorphic, confusing)
public class Cat : Animal
{
	public new void MakeSound() => Console.WriteLine("Meow");  // 'new' hides base
}

Animal a = new Cat();
a.MakeSound();  // Calls Animal's MakeSound, NOT Cat's (shadowing issue)
```

**Best Practice:** Always use `override`, never `new` for polymorphism.

---

## 3. Sealed Classes & Methods

### Sealed Class
Prevents inheritance (no subclasses allowed).

```csharp
public sealed class FinalClass
{
	public void Method() { }
}

// public class Derived : FinalClass { }  // Error – sealed class
```

**Why seal?**
- **Prevent unintended subclassing**
- **Performance:** Compiler may inline virtual calls (no override possible)
- **Security:** Enforce design contracts

### Sealed Override
Prevents further overrides in derived-derived classes.

```csharp
public class Animal
{
	public virtual void Speak() { }
}

public class Dog : Animal
{
	public sealed override void Speak()  // Sealed – subclasses cannot override
	{
		Console.WriteLine("Woof");
	}
}

public class GoldenRetriever : Dog
{
	// public override void Speak() { }  // Error – sealed method
}
```

---

## 4. Base Keyword

Call base class members from derived class.

```csharp
public class BaseClass
{
	public virtual void DoWork()
	{
		Console.WriteLine("Base work");
	}
}

public class DerivedClass : BaseClass
{
	public override void DoWork()
	{
		base.DoWork();  // Call base implementation
		Console.WriteLine("Derived work");
	}
}

var obj = new DerivedClass();
obj.DoWork();
// Output:
// Base work
// Derived work
```

**Time Complexity:** O(1)

### Base Constructor Call

```csharp
public class Animal
{
	public string Name { get; set; }

	public Animal(string name) => Name = name;
}

public class Dog : Animal
{
	public string Breed { get; set; }

	public Dog(string name, string breed) : base(name)
	{
		Breed = breed;
	}
}

var dog = new Dog("Rex", "Labrador");
```

---

## 5. Method Overloading vs Overriding

### Method Overloading
Same method name, different parameters. Resolved at **compile-time** (static dispatch).

```csharp
public class Calculator
{
	public int Add(int a, int b) => a + b;

	public double Add(double a, double b) => a + b;

	public int Add(int a, int b, int c) => a + b + c;
}

var calc = new Calculator();
int x = calc.Add(5, 3);           // Calls int version
double y = calc.Add(5.5, 3.2);    // Calls double version
int z = calc.Add(1, 2, 3);        // Calls 3-param version
```

**Characteristics:**
- Different parameter count or type
- Resolved at compile-time (compiler chooses which overload)
- **Time Complexity:** O(1) – direct call
- No VTable lookup needed

### Method Overriding
Same signature, different behavior in subclass. Resolved at **runtime** (dynamic dispatch).

```csharp
public class Animal
{
	public virtual void Speak() => Console.WriteLine("Generic sound");
}

public class Dog : Animal
{
	public override void Speak() => Console.WriteLine("Woof!");
}

Animal a = new Dog();
a.Speak();  // Calls Dog.Speak() – determined at runtime
```

**Characteristics:**
- Same method signature
- Resolved at runtime (VTable lookup)
- **Time Complexity:** O(1) – VTable lookup
- Enables polymorphism

### Key Difference

```csharp
// Overload: Same name, different parameters
Add(5, 3)
Add(5.5, 3.2)

// Override: Same signature, different body in subclass
class Animal { virtual void Speak() }
class Dog : Animal { override void Speak() }
```

---

## 6. Object Hierarchy & Polymorphism

### Common Base Pattern

```csharp
public abstract class PaymentMethod
{
	public abstract void Process(decimal amount);
}

public class CreditCard : PaymentMethod
{
	public override void Process(decimal amount) => Console.WriteLine($"CC: ${amount}");
}

public class PayPal : PaymentMethod
{
	public override void Process(decimal amount) => Console.WriteLine($"PayPal: ${amount}");
}

// Polymorphic collection
var methods = new PaymentMethod[]
{
	new CreditCard(),
	new PayPal(),
};

foreach (var method in methods)
{
	method.Process(100);  // Dynamic dispatch – calls correct override
}
```

**Time Complexity:** O(n) where n = number of items

---

## 7. Protected Members

Accessible in derived classes but not externally.

```csharp
public class Parent
{
	protected void ProtectedMethod()  // Visible to subclasses
	{
		Console.WriteLine("Protected");
	}

	private void PrivateMethod()  // NOT visible to subclasses
	{
		Console.WriteLine("Private");
	}
}

public class Child : Parent
{
	public void Demo()
	{
		ProtectedMethod();  // OK – accessible via inheritance
		// PrivateMethod();  // Error – private not inherited
	}
}
```

---

## 8. Modern C# Inheritance Features

### Records & Inheritance
Records support inheritance with copy semantics preserved.

```csharp
public record Animal(string Name);

public record Dog(string Name, string Breed) : Animal(Name)
{
}

var dog = new Dog("Rex", "Labrador");
var dog2 = dog with { Breed = "Golden Retriever" };
```

### Hierarchies & init-only Properties

```csharp
public class Vehicle
{
	public string Make { get; init; }
	public int Year { get; init; }
}

public class Car : Vehicle
{
	public int NumDoors { get; init; }
}

var car = new Car { Make = "Toyota", Year = 2023, NumDoors = 4 };
// car.Make = "Honda";  // Error – init-only
```

---

## 9. Practical Patterns

### Template Method Pattern
Base class defines skeleton; subclasses specialize.

```csharp
public abstract class DataExporter
{
	public void Export()  // Template method (invariant)
	{
		ValidateData();   // May be abstract
		FormatData();     // May be abstract
		WriteFile();      // May be abstract
	}

	protected abstract void ValidateData();
	protected abstract void FormatData();
	protected abstract void WriteFile();
}
```

### Strategy via Inheritance
Multiple strategies inherit common interface/base.

```csharp
public abstract class SortAlgorithm
{
	public abstract void Sort(int[] arr);
}

public class QuickSort : SortAlgorithm
{
	public override void Sort(int[] arr) { /* quicksort logic */ }
}

public class MergeSort : SortAlgorithm
{
	public override void Sort(int[] arr) { /* mergesort logic */ }
}
```

---

## 10. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Member access (inherited) | O(1) | Direct memory/field access |
| Virtual method call | O(1) | VTable pointer lookup |
| Overloaded method | O(1) | Compile-time resolution |
| Base constructor | O(1) | Field initialization |
| Sealed override | O(1) | No VTable indirection in some cases |
| Object instantiation | O(1) | Single allocation + constructor |

---

## 11. Interview Tips

1. **Override vs Overload:** Override = same signature, different subclass. Overload = same name, different parameters.

2. **Virtual Dispatch Cost:** O(1) but slightly expensive than direct call. Sealed enables compiler optimization.

3. **Sealed Keyword Context:**
   - Sealed class: Prevents inheritance (security, performance)
   - Sealed override: Prevents further overrides in derived-derived classes

4. **Base Keyword:** Call base implementation to extend (not replace) behavior.

5. **Constructor Chain:** Derived ctor calls base via `:` base (args)`.

6. **Protected Access:** Only for true "is-a" relationships; consider composition otherwise.

7. **Polymorphism Benefit:** Write code for base type; works with any subclass (extensibility).

---

## References
- [Inheritance](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/oop/inheritance)
- [Polymorphism](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/oop/polymorphism)
- [Virtual, Override, and Base Keywords](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/versioning-with-the-override-and-new-keywords)
- [Sealed Classes and Members](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/abstract-and-sealed-classes-and-class-members)
