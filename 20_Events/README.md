# 20_Events

Run with `dotnet run --project 20_Events\20_Events.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Events
- An event lets a publisher notify subscribers while preventing outsiders from raising it.
- Subscribe with += and unsubscribe with -=; keep a handler reference when you need to unsubscribe a lambda.
- Example (the runnable demo):
```csharp
var counter = new Counter(); counter.Changed += value => Console.WriteLine($"Count: {value}"); counter.Increment();
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Counter { public event Action<int>? Changed; private int count; public void Increment() => Changed?.Invoke(++count); }
```

## EventHandler
- EventHandler<TEventArgs> follows the conventional sender plus event-data pattern.
- A publisher typically raises the event with this as sender; use immutable event data so consumers cannot alter the notification.
- Example (the runnable demo):
```csharp
var alarm = new Alarm(); alarm.Rang += (_, args) => Console.WriteLine(args.Message); alarm.Ring();
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Alarm { public event EventHandler<MessageEventArgs>? Rang; public void Ring() => Rang?.Invoke(this, new MessageEventArgs("Time is up")); } private sealed class MessageEventArgs(string message) : EventArgs { public string Message { get; } = message; }
```

