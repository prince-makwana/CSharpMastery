# 17_Collections_Stacks_Queues

Run with `dotnet run --project 17_Collections_Stacks_Queues\17_Collections_Stacks_Queues.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Stacks
- Stack<T> is last-in, first-out: Push adds, Pop removes, and Peek reads the top.
- TryPop avoids an exception on an empty stack; stacks suit undo or depth-first search.
- Example (the runnable demo):
```csharp
var history = new Stack<string>(); history.Push("first"); history.Push("second"); if (history.TryPop(out string? latest)) Console.WriteLine(latest);
```

## Queues
- Queue<T> is first-in, first-out: Enqueue adds and Dequeue removes the oldest item.
- TryDequeue handles an empty queue; queues suit work waiting to be processed.
- Example (the runnable demo):
```csharp
var work = new Queue<string>(); work.Enqueue("first"); work.Enqueue("second"); while (work.TryDequeue(out string? item)) Console.WriteLine(item);
```

