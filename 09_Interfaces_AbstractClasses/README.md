# 09_Interfaces_AbstractClasses

Run with `dotnet run --project 09_Interfaces_AbstractClasses\09_Interfaces_AbstractClasses.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Interfaces
- An interface describes a capability that unrelated classes can implement.
- A class can implement multiple interfaces; code against the interface for replaceable behavior.
- Example (the runnable demo):
```csharp
IPrintable document = new Receipt(); document.Print();
```

- Supporting declarations in the same demo class:
```csharp
private interface IPrintable { void Print(); } private sealed class Receipt : IPrintable { public void Print() => Console.WriteLine("Receipt"); }
```

## AbstractClasses
- An abstract class cannot be instantiated and may share state and implemented methods with subclasses.
- Choose it when implementations share a meaningful base; abstract members require derived implementations.
- Example (the runnable demo):
```csharp
Shape shape = new Square(3); Console.WriteLine(shape.Area());
```

- Supporting declarations in the same demo class:
```csharp
private abstract class Shape { public abstract double Area(); } private sealed class Square(double side) : Shape { public override double Area() => side * side; }
```

