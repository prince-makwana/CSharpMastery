# 06_Classes_Objects_Structs

Run with `dotnet run --project 06_Classes_Objects_Structs\06_Classes_Objects_Structs.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## ClassesObjects
- Classes are reference types: two variables can refer to the same mutable object.
- Constructors establish valid state; properties expose data. Reference equality and value equality are different concepts.
- Example (the runnable demo):
```csharp
var person = new Person("Ada"); var alias = person; alias.Name = "Grace"; Console.WriteLine(person.Name);
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Person(string name) { public string Name { get; set; } = name; }
```

## Structs
- Structs are value types and are copied on assignment.
- Prefer small immutable structs for values such as coordinates; a record struct generates value-based equality.
- Example (the runnable demo):
```csharp
var first = new Point(1, 2); var second = first with { X = 9 }; Console.WriteLine($"{first} / {second}");
```

- Supporting declarations in the same demo class:
```csharp
private readonly record struct Point(int X, int Y);
```

