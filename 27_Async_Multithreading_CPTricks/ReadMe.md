# 27_Async_Multithreading_CPTricks

Run with `dotnet run --project 27_Async_Multithreading_CPTricks\27_Async_Multithreading_CPTricks.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## AsyncTasks
- async/await suspends without blocking a thread during I/O; Task<T> represents a future result.
- Avoid async void except for event handlers; propagate Task and await it so errors can be observed.
- Example (the runnable demo):
```csharp
int result = await ComputeAsync(); Console.WriteLine(result);
```

- Supporting declarations in the same demo class:
```csharp
private static async Task<int> ComputeAsync() { await Task.Delay(10); return 42; }
```

## ThreadsCancellation
- CancellationToken lets callers request cooperative cancellation; tasks must check or pass the token.
- Task.Run moves CPU work to the thread pool; use Interlocked for simple shared counters and locks for compound state.
- Example (the runnable demo):
```csharp
using var source = new CancellationTokenSource(); source.Cancel(); try { await Task.Run(() => { source.Token.ThrowIfCancellationRequested(); return 1; }, source.Token); } catch (OperationCanceledException) { Console.WriteLine("Cancelled"); }
```

## CPTricks
- The demo uses `Parallel.ForEach` with `Interlocked.Add` to combine independent squares safely; this is a concurrency example, not a fast-input or allocation-reduction benchmark.
- Parallel work has scheduling overhead, so it only helps sufficiently large, independent CPU-heavy operations; avoid blocking on asynchronous tasks.
- Example (the runnable demo):
```csharp
int[] values = [1, 2, 3]; long total = 0; Parallel.ForEach(values, value => Interlocked.Add(ref total, value * value)); Console.WriteLine(total);
```

## ConcurrentTasks
- Start independent tasks before awaiting either of them. `Task.WhenAll` returns a task that completes after all tasks complete, or faults if any task fails.
- Returned results follow input task order even if tasks finish in another order. The runnable demo starts delayed tasks for 10 and 20, then prints their sum, 30.
- `Task.Delay` simulates an asynchronous wait; it doesn't create a thread per delay. Use `Task.Run` for CPU-bound work rather than wrapping already asynchronous I/O in it.

