# 26_Reflection_Attributes

Run with `dotnet run --project 26_Reflection_Attributes\26_Reflection_Attributes.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Reflection
- Reflection inspects runtime Type metadata such as properties, methods, and constructors.
- nameof and typeof are checked by the compiler; use reflection when the type or member is only known at runtime.
- Example (the runnable demo):
```csharp
Type type = typeof(Sample); foreach (var property in type.GetProperties()) Console.WriteLine(property.Name);
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Sample { public int Value { get; init; } }
```

## Attributes
- Attributes attach declarative metadata to code; reflection reads them at runtime.
- Define an Attribute subclass and specify its targets; attributes do nothing automatically without code that consumes them.
- Example (the runnable demo):
```csharp
var label = Attribute.GetCustomAttribute(typeof(Sample), typeof(LabelAttribute)) as LabelAttribute; Console.WriteLine(label?.Text);
```

- Supporting declarations in the same demo class:
```csharp
[AttributeUsage(AttributeTargets.Class)] private sealed class LabelAttribute(string text) : Attribute { public string Text { get; } = text; } [Label("Example")] private sealed class Sample;
```

