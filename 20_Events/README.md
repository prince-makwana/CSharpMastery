# Project 20: Events

## Overview
Events implement the Publisher-Subscriber pattern, enabling decoupled communication between objects. This project covers event definitions, EventHandler<TEventArgs>, custom EventArgs, event best practices, and real-world applications. Essential for UI frameworks (WinForms, WPF), reactive systems, and loosely-coupled architectures.

---

## 1. Events Basics

### What is an Event?
An event is a wrapper around a delegate that prevents external code from reassigning or clearing the delegate chain. It enables safe, restricted access to the underlying delegate.

```csharp
public class Button
{
	// Define delegate type (usually EventHandler)
	public delegate void ClickDelegate();

	// Wrap in event (subscribers can only += and -=)
	public event ClickDelegate OnClick;

	public void Click()
	{
		// Internal code can invoke
		OnClick?.Invoke();
	}
}

// Usage
var btn = new Button();
btn.OnClick += () => Console.WriteLine("Clicked!");
btn.Click();  // Invokes event

// ❌ Can't reassign (syntax error)
// btn.OnClick = () => Console.WriteLine("New handler");
```

**Event Characteristics:**
- Encapsulation: External code can only += and -=
- Safety: Prevents accidental overwrites of handler chain
- Semantics: Clear intent: "something happened"

**Time Complexity:**
- Subscribe (+=): O(1)
- Unsubscribe (-=): O(n) worst case (linear search)
- Raise (Invoke): O(n) where n = subscribers

---

## 2. Standard EventHandler Pattern

### EventHandler<TEventArgs>

```csharp
// Define custom EventArgs
public class ButtonClickedEventArgs : EventArgs
{
	public DateTime ClickTime { get; set; }
	public int ClickCount { get; set; }
}

public class Button
{
	// Standard pattern: EventHandler<TEventArgs>
	public event EventHandler<ButtonClickedEventArgs> Click;

	private int clickCount = 0;

	public void OnClick()
	{
		clickCount++;

		// Raise event with EventArgs
		Click?.Invoke(this, new ButtonClickedEventArgs
		{
			ClickTime = DateTime.Now,
			ClickCount = clickCount
		});
	}
}

// Usage
var btn = new Button();
btn.Click += (sender, args) =>
{
	Console.WriteLine($"Button clicked at {args.ClickTime}");
	Console.WriteLine($"Total clicks: {args.ClickCount}");
};

btn.OnClick();
btn.OnClick();
```

**Standard Signature:**
```csharp
public delegate void EventHandler<TEventArgs>(object sender, TEventArgs e) where TEventArgs : EventArgs;
```

---

## 3. Custom EventArgs

### Basic Custom EventArgs

```csharp
public class FileProcessedEventArgs : EventArgs
{
	public string FileName { get; set; }
	public int LinesProcessed { get; set; }
	public TimeSpan ProcessingTime { get; set; }
}

public class FileProcessor
{
	public event EventHandler<FileProcessedEventArgs> OnFileProcessed;

	public void ProcessFile(string filename)
	{
		var sw = System.Diagnostics.Stopwatch.StartNew();

		// Simulate processing
		int linesProcessed = System.IO.File.ReadAllLines(filename).Length;

		sw.Stop();

		OnFileProcessed?.Invoke(
			this,
			new FileProcessedEventArgs
			{
				FileName = filename,
				LinesProcessed = linesProcessed,
				ProcessingTime = sw.Elapsed
			}
		);
	}
}
```

### EventArgs with Validation

```csharp
public class DataChangedEventArgs : EventArgs
{
	private string data;

	public string Data
	{
		get => data;
		set => data = value ?? throw new ArgumentNullException(nameof(value));
	}

	public bool WasSuccessful { get; set; }
	public string ErrorMessage { get; set; }
}
```

---

## 4. Publisher-Subscriber Pattern

### Complete Example

```csharp
// Publisher
public class StockMarket
{
	public class PriceChangedEventArgs : EventArgs
	{
		public string Symbol { get; set; }
		public decimal OldPrice { get; set; }
		public decimal NewPrice { get; set; }
	}

	public event EventHandler<PriceChangedEventArgs> OnPriceChanged;
	private Dictionary<string, decimal> prices = new();

	public void SetPrice(string symbol, decimal price)
	{
		if (prices.ContainsKey(symbol))
		{
			decimal oldPrice = prices[symbol];
			prices[symbol] = price;

			// Publish event
			OnPriceChanged?.Invoke(this, new PriceChangedEventArgs
			{
				Symbol = symbol,
				OldPrice = oldPrice,
				NewPrice = price
			});
		}
	}
}

// Subscriber
public class Trader
{
	private string name;

	public Trader(string name) => this.name = name;

	public void OnMarketPriceChanged(object sender, StockMarket.PriceChangedEventArgs e)
	{
		Console.WriteLine($"{name}: {e.Symbol} changed from {e.OldPrice} to {e.NewPrice}");
	}
}

// Usage
var market = new StockMarket();
var trader1 = new Trader("Alice");
var trader2 = new Trader("Bob");

market.OnPriceChanged += trader1.OnMarketPriceChanged;  // Subscribe
market.OnPriceChanged += trader2.OnMarketPriceChanged;  // Subscribe

market.SetPrice("AAPL", 150m);  // Both traders are notified
market.SetPrice("MSFT", 300m);  // Both traders are notified

market.OnPriceChanged -= trader1.OnMarketPriceChanged;  // Unsubscribe
market.SetPrice("AAPL", 155m);  // Only trader2 notified
```

---

## 5. Event Best Practices

### Naming Conventions

```csharp
// ✓ Good: OnXxx for events (On + past verb)
public event EventHandler<DataLoadedEventArgs> OnDataLoaded;
public event EventHandler<ErrorOccurredEventArgs> OnErrorOccurred;

// ❌ Avoid: Verb patterns
public event EventHandler<DataLoadedEventArgs> DataLoaded;  // Less clear
```

### Always Check Before Raising

```csharp
// ✓ Good: Null-conditional operator
OnEvent?.Invoke(this, args);

// ❌ Bad: Can throw NullReferenceException
OnEvent.Invoke(this, args);  // Throws if no subscribers
```

### Provide Origin Information

```csharp
// ✓ Good: EventArgs includes context
public class UserLoginEventArgs : EventArgs
{
	public string Username { get; set; }
	public DateTime LoginTime { get; set; }
	public string IPAddress { get; set; }
}

// ✓ Good: Sender parameter provides source information
OnUserLoggedIn?.Invoke(this, new UserLoginEventArgs { ... });
```

### Thread-Safe Events (if needed)

```csharp
private object lockObject = new();

public void RaiseEvent()
{
	lock (lockObject)
	{
		OnEvent?.Invoke(this, args);
	}
}
```

---

## 6. Real-World Applications

### Application Lifecycle Events

```csharp
public class Application
{
	public class ApplicationStartingEventArgs : EventArgs
	{
		public string ConfigPath { get; set; }
	}

	public class ApplicationStoppingEventArgs : EventArgs
	{
		public TimeSpan UpTime { get; set; }
	}

	public event EventHandler<ApplicationStartingEventArgs> OnStarting;
	public event EventHandler<ApplicationStoppingEventArgs> OnStopping;

	private DateTime startTime;

	public void Start(string configPath)
	{
		startTime = DateTime.Now;
		OnStarting?.Invoke(this, new ApplicationStartingEventArgs { ConfigPath = configPath });
		Console.WriteLine("Application started");
	}

	public void Stop()
	{
		OnStopping?.Invoke(this, new ApplicationStoppingEventArgs { UpTime = DateTime.Now - startTime });
		Console.WriteLine("Application stopped");
	}
}
```

### Timer Events

```csharp
public class Timer
{
	public class TimerElapsedEventArgs : EventArgs
	{
		public int Count { get; set; }
		public DateTime ElapsedTime { get; set; }
	}

	public event EventHandler<TimerElapsedEventArgs> OnTick;

	public void Start(int intervalMs)
	{
		var timer = new System.Timers.Timer(intervalMs);
		int count = 0;

		timer.Elapsed += (sender, e) =>
		{
			count++;
			OnTick?.Invoke(this, new TimerElapsedEventArgs
			{
				Count = count,
				ElapsedTime = (DateTime)e.SignalTime
			});
		};

		timer.Start();
	}
}
```

### Asynchronous Operation Completion

```csharp
public class AsyncOperation
{
	public class OperationCompletedEventArgs : EventArgs
	{
		public bool Success { get; set; }
		public object Result { get; set; }
		public Exception Exception { get; set; }
	}

	public event EventHandler<OperationCompletedEventArgs> OnCompleted;

	public async Task ExecuteAsync(Func<Task<object>> operation)
	{
		try
		{
			var result = await operation();
			OnCompleted?.Invoke(this, new OperationCompletedEventArgs
			{
				Success = true,
				Result = result
			});
		}
		catch (Exception ex)
		{
			OnCompleted?.Invoke(this, new OperationCompletedEventArgs
			{
				Success = false,
				Exception = ex
			});
		}
	}
}
```

---

## 7. Memory Leak Prevention

### Problem: Event Subscriber Memory Leaks

```csharp
// ❌ PROBLEM: Subscriber prevents garbage collection
public class Window
{
	public event EventHandler OnClose;
}

public class Window
{
	private Window mainWindow;

	public void Setup()
	{
		mainWindow = new Window();
		mainWindow.OnClose += OnMainWindowClosed;  // Event holds reference!
		// If mainWindow is cleared but event holds reference, it won't be GC'd
	}

	private void OnMainWindowClosed(object sender, EventArgs e) { }
}
```

### Solution: Unsubscribe Properly

```csharp
// ✓ GOOD: Always unsubscribe
public class Window : IDisposable
{
	private Window mainWindow;

	public void Setup()
	{
		mainWindow = new Window();
		mainWindow.OnClose += OnMainWindowClosed;
	}

	public void Dispose()
	{
		if (mainWindow != null)
			mainWindow.OnClose -= OnMainWindowClosed;  // Unsubscribe
	}
}
```

---

## 8. Event Comparison: Events vs Delegates

| Feature | Delegate | Event |
|---------|----------|-------|
| Reassign | ✓ Yes | ✗ No |
| Clear | ✓ Yes | ✗ No |
| Invoke | ✓ External | ✗ Only internal |
| += | ✓ Yes | ✓ Yes |
| -= | ✓ Yes | ✓ Yes |
| Use case | Callbacks | Publisher-Subscriber |
| Safety | Lower | Higher |

---

## 9. Interview Q&A

**Q: What's the difference between an event and a delegate?**  
A: Event is a wrapper around delegate preventing external reassignment; only += and -= allowed from outside.

**Q: Why use events instead of public delegates?**  
A: Events provide encapsulation and safety; prevent accidental handler chain overwrites.

**Q: How do you prevent event memory leaks?**  
A: Always unsubscribe when object is destroyed; implement IDisposable and call -= in Dispose().

**Q: What's the standard EventHandler signature?**  
A: `void EventHandler(object sender, EventArgs e)` where sender is the event source.

**Q: Why pass 'sender' as first parameter?**  
A: Multiple sources may raise same event type; sender identifies which object raised it.

---

## 10. Thread Safety

### Thread-Safe Event Raising

```csharp
private EventHandler<MyEventArgs> myEvent;
private readonly object lockObject = new();

public event EventHandler<MyEventArgs> MyEvent
{
	add
	{
		lock (lockObject)
			myEvent += value;
	}
	remove
	{
		lock (lockObject)
			myEvent -= value;
	}
}

public void RaiseEvent(MyEventArgs args)
{
	EventHandler<MyEventArgs> handler;
	lock (lockObject)
		handler = myEvent;

	handler?.Invoke(this, args);
}
```

---

## Key Takeaways

1. **Event** = encapsulated delegate preventing external reassignment
2. **Standard pattern:** `EventHandler<TEventArgs>` with custom EventArgs
3. **Publisher-Subscriber** = loose coupling via events
4. **Always unsubscribe** to prevent memory leaks
5. **Use ?. before Invoke** (null-conditional) to avoid exceptions
6. **Custom EventArgs** inherit from EventArgs and carry event data
7. **Thread-safe** when properties need it (use lock)
8. **Better than delegates** when you need safety and semantics
9. **Naming:** OnXxx convention for event names
10. **Dispose pattern:** Unsubscribe in Dispose() method

