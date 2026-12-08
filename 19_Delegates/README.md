# 19_Delegates

Run with `dotnet run --project 19_Delegates\19_Delegates.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Delegates
- A delegate stores a type-safe reference to a method with a matching signature.
- Multicast delegates invoke handlers in order, but only the last return value is available; events are better for notifications.
- Example (the runnable demo):
```csharp
Transformer twice = value => value * 2; Console.WriteLine(twice(7));
```

- Supporting declarations in the same demo class:
```csharp
private delegate int Transformer(int value);
```

## FuncActionPredicate
- Func returns a value, Action returns void, and Predicate<T> returns bool.
- Lambdas can capture local variables; avoid accidentally capturing changing loop variables in deferred work.
- Example (the runnable demo):
```csharp
Func<int, int> square = value => value * value; Action<int> print = Console.WriteLine; Predicate<int> even = value => value % 2 == 0; if (even(4)) print(square(4));
```

