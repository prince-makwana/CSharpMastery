# 08_OOPs_Inheritance_Polymorphism

Run with `dotnet run --project 08_OOPs_Inheritance_Polymorphism\08_OOPs_Inheritance_Polymorphism.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Inheritance
- A derived class inherits accessible members of a base class and represents an is-a relationship.
- Use base(...) to initialize base state; favor composition when no genuine is-a relationship exists.
- Example (the runnable demo):
```csharp
var cat = new Cat(); Console.WriteLine(cat.Name);
```

- Supporting declarations in the same demo class:
```csharp
private class Animal(string name) { public string Name { get; } = name; } private sealed class Cat() : Animal("Cat");
```

## Polymorphism
- A virtual or abstract member can be overridden; calls through a base reference dispatch to the derived implementation.
- Use override rather than new to change virtual behavior; new only hides a member at compile time.
- Example (the runnable demo):
```csharp
Animal animal = new Dog(); Console.WriteLine(animal.Speak());
```

- Supporting declarations in the same demo class:
```csharp
private abstract class Animal { public abstract string Speak(); } private sealed class Dog : Animal { public override string Speak() => "Woof"; }
```

