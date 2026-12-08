# 18_Collections_PriorityQueues

Run with `dotnet run --project 18_Collections_PriorityQueues\18_Collections_PriorityQueues.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## PriorityQueues
- PriorityQueue<TElement,TPriority> dequeues the lowest priority first by default.
- The heap does not guarantee FIFO among equal priorities; attach a sequence number if stable ties matter.
- Example (the runnable demo):
```csharp
var tasks = new PriorityQueue<string, int>(); tasks.Enqueue("later", 10); tasks.Enqueue("urgent", 1); Console.WriteLine(tasks.Dequeue());
```

## Scheduling
- A priority queue can order work by deadline, cost, or distance.
- Enqueue/Dequeue are logarithmic; use TryDequeue when the queue might be empty.
- Example (the runnable demo):
```csharp
var jobs = new PriorityQueue<string, DateTime>(); jobs.Enqueue("tomorrow", new DateTime(2030, 1, 2)); jobs.Enqueue("today", new DateTime(2030, 1, 1)); while (jobs.TryDequeue(out string? job, out _)) Console.WriteLine(job);
```

