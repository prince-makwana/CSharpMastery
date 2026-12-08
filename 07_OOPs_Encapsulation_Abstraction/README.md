# 07_OOPs_Encapsulation_Abstraction

Run with `dotnet run --project 07_OOPs_Encapsulation_Abstraction\07_OOPs_Encapsulation_Abstraction.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Encapsulation
- Keep mutable state private and expose operations that enforce invariants.
- A private setter or method prevents callers from bypassing checks; throw ArgumentOutOfRangeException for invalid arguments.
- Example (the runnable demo):
```csharp
var wallet = new Wallet(); wallet.Deposit(10); Console.WriteLine(wallet.Balance);
```

- Supporting declarations in the same demo class:
```csharp
private sealed class Wallet { public decimal Balance { get; private set; } public void Deposit(decimal amount) { if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount)); Balance += amount; } }
```

## Abstraction
- An abstraction exposes what an object does while hiding implementation details.
- Depend on a contract instead of a concrete implementation so callers do not need to know how output is produced.
- Example (the runnable demo):
```csharp
IMessage message = new Greeting(); Console.WriteLine(message.Text());
```

- Supporting declarations in the same demo class:
```csharp
private interface IMessage { string Text(); } private sealed class Greeting : IMessage { public string Text() => "Hello"; }
```

