using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Events
{
    /// <summary>
    /// Project 20: Events
    /// 
    /// Demonstrates events with:
    /// - Event definitions and EventArgs
    /// - Publisher-Subscriber pattern
    /// - Standard EventHandler<TEventArgs> pattern
    /// - Custom event implementations
    /// - Real-world applications (UI, lifecycle, timers)
    /// - Memory leak prevention
    /// - Thread-safe events
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 20: Events ===\n");

            // Uncomment to run individual demonstrations:
            // RunBasicEventDemo();
            // RunEventArgsDemo();
            // RunPublisherSubscriberDemo();
            // RunMultipleSubscribersDemo();
            // RunButtonClickDemo();
            // RunFileProcessorDemo();
            // RunStockMarketDemo();
            // RunApplicationLifecycleDemo();
            // RunUnsubscriptionDemo();
            // RunCustomEventArgsDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates basic event definition and usage
        /// </summary>
        static void RunBasicEventDemo()
        {
            Console.WriteLine("--- Basic Event Definition ---\n");

            var door = new Door();

            Console.WriteLine("Assigning event handler...");
            door.OnOpened += () => Console.WriteLine("  ▶ Door opened!");

            Console.WriteLine("Calling door.Open()...");
            door.Open();

            Console.WriteLine("\nAttempting to reassign event (not allowed):");
            Console.WriteLine("  ❌ door.OnOpened = () => ... would be compile error");
            Console.WriteLine("  ✓ Only += and -= allowed");
        }

        /// <summary>
        /// Demonstrates EventArgs for passing event data
        /// </summary>
        static void RunEventArgsDemo()
        {
            Console.WriteLine("--- Event with EventArgs ---\n");

            var button = new Button("OK Button");

            Console.WriteLine("Subscribing to button click event...");
            button.OnClicked += (sender, args) =>
            {
                Console.WriteLine($"  ▶ Button '{((Button)sender).Name}' clicked");
                Console.WriteLine($"    Click count: {args.ClickCount}");
                Console.WriteLine($"    Time: {args.ClickTime:HH:mm:ss.fff}");
            };

            Console.WriteLine("\nSimulating button clicks:");
            button.Click();
            System.Threading.Thread.Sleep(500);
            button.Click();
            System.Threading.Thread.Sleep(500);
            button.Click();
        }

        /// <summary>
        /// Demonstrates Publisher-Subscriber pattern
        /// </summary>
        static void RunPublisherSubscriberDemo()
        {
            Console.WriteLine("--- Publisher-Subscriber Pattern ---\n");

            var publisher = new Publisher("NewsAgency");

            var subscriber1 = new Subscriber("NewsOutlet A");
            var subscriber2 = new Subscriber("NewsOutlet B");

            Console.WriteLine("Subscribers signing up:");
            publisher.OnNewsPublished += subscriber1.OnNewsReceived;
            publisher.OnNewsPublished += subscriber2.OnNewsReceived;

            Console.WriteLine("\nPublishing news:");
            publisher.PublishNews("Breaking: Major Technology Achievement!");

            Console.WriteLine("\nUnsubscribing subscriber 1:");
            publisher.OnNewsPublished -= subscriber1.OnNewsReceived;

            Console.WriteLine("Publishing more news:");
            publisher.PublishNews("Update: Stock market rises 2%");
        }

        /// <summary>
        /// Demonstrates multiple subscribers to same event
        /// </summary>
        static void RunMultipleSubscribersDemo()
        {
            Console.WriteLine("--- Multiple Subscribers ---\n");

            var notifier = new Notifier();

            Console.WriteLine("Subscribing multiple handlers:");
            notifier.OnEvent += () => Console.WriteLine("  ▶ Handler 1 called");
            notifier.OnEvent += () => Console.WriteLine("  ▶ Handler 2 called");
            notifier.OnEvent += () => Console.WriteLine("  ▶ Handler 3 called");

            Console.WriteLine("\nRaising event (all handlers called in order):");
            notifier.RaiseEvent();

            Console.WriteLine($"\nSubscriber count: 3");
        }

        /// <summary>
        /// Demonstrates button click event
        /// </summary>
        static void RunButtonClickDemo()
        {
            Console.WriteLine("--- Button Click Event ---\n");

            var button = new Button("Submit");

            Console.WriteLine("Setting up event handlers:");
            button.OnClicked += (sender, args) =>
                Console.WriteLine($"  ▶ {((Button)sender).Name} button clicked (#{args.ClickCount})");

            button.OnClicked += (sender, args) =>
                Console.WriteLine($"    Timestamp: {args.ClickTime:HH:mm:ss}");

            Console.WriteLine("\nClicking button multiple times:");
            for (int i = 0; i < 3; i++)
            {
                button.Click();
                System.Threading.Thread.Sleep(200);
            }
        }

        /// <summary>
        /// Demonstrates file processor events
        /// </summary>
        static void RunFileProcessorDemo()
        {
            Console.WriteLine("--- File Processing Events ---\n");

            var processor = new FileProcessor();

            Console.WriteLine("Setting up file processing callbacks...");
            processor.OnFileSelected += (sender, args) =>
            {
                Console.WriteLine($"  ▶ File selected: {args.FileName}");
                Console.WriteLine($"    Size: {args.FileSizeBytes} bytes");
            };

            processor.OnProcessingStarted += (sender, args) =>
                Console.WriteLine($"  ▶ Processing started for: {args.FileName}");

            processor.OnProcessingComplete += (sender, args) =>
            {
                Console.WriteLine($"  ▶ Processing complete!");
                Console.WriteLine($"    Lines processed: {args.LinesProcessed}");
                Console.WriteLine($"    Time: {args.ProcessingTime.TotalMilliseconds:F0}ms");
            };

            Console.WriteLine("\nProcessing file:");
            processor.ProcessFile("sample.txt", 1000);
        }

        /// <summary>
        /// Demonstrates stock market with price change events
        /// </summary>
        static void RunStockMarketDemo()
        {
            Console.WriteLine("--- Stock Market Price Alerts ---\n");

            var market = new StockMarket();
            var trader1 = new Trader("Alice");
            var trader2 = new Trader("Bob");

            Console.WriteLine("Traders subscribing to market...");
            market.OnPriceChanged += trader1.OnPriceAlert;
            market.OnPriceChanged += trader2.OnPriceAlert;

            Console.WriteLine("\nSimulating price changes:");
            market.SetPrice("AAPL", 150.00m);
            market.SetPrice("GOOGL", 2800.50m);
            market.SetPrice("AAPL", 152.75m);

            Console.WriteLine("\nTrader Alice unsubscribes:");
            market.OnPriceChanged -= trader1.OnPriceAlert;

            Console.WriteLine("More price changes (only Bob sees):");
            market.SetPrice("MSFT", 300.00m);
        }

        /// <summary>
        /// Demonstrates application lifecycle events
        /// </summary>
        static void RunApplicationLifecycleDemo()
        {
            Console.WriteLine("--- Application Lifecycle Events ---\n");

            var app = new Application("MyApp");

            Console.WriteLine("Setting up lifecycle handlers...");
            app.OnStarting += (sender, args) =>
            {
                Console.WriteLine($"  ✓ Application starting...");
                Console.WriteLine($"    Config path: {args.ConfigPath}");
            };

            app.OnStopping += (sender, args) =>
            {
                Console.WriteLine($"  ✓ Application stopping...");
                Console.WriteLine($"    Uptime: {args.UpTime.TotalSeconds:F1} seconds");
            };

            Console.WriteLine("\nStarting application...");
            app.Start("/etc/config.json");

            System.Threading.Thread.Sleep(2000);

            Console.WriteLine("Stopping application...");
            app.Stop();
        }

        /// <summary>
        /// Demonstrates proper unsubscription to prevent memory leaks
        /// </summary>
        static void RunUnsubscriptionDemo()
        {
            Console.WriteLine("--- Event Unsubscription (Memory Leak Prevention) ---\n");

            var source = new EventSource();

            Console.WriteLine("Creating subscriber and subscribing...");
            var subscriber = new EventSubscriber("Subscriber1");
            source.OnEvent += subscriber.OnEventReceived;
            Console.WriteLine($"  Subscriber count: 1");

            Console.WriteLine("\nRaising event (subscriber notified):");
            source.RaiseEvent("Test message");

            Console.WriteLine("\nUnsubscribing:");
            source.OnEvent -= subscriber.OnEventReceived;
            Console.WriteLine($"  Subscriber count: 0");

            Console.WriteLine("Raising event again (no notification):");
            source.RaiseEvent("Test message 2");

            Console.WriteLine("\n✓ Best practice: Always unsubscribe to allow GC");
        }

        /// <summary>
        /// Demonstrates custom EventArgs classes
        /// </summary>
        static void RunCustomEventArgsDemo()
        {
            Console.WriteLine("--- Custom EventArgs Classes ---\n");

            var login = new LoginManager();

            Console.WriteLine("Setting up login event handler...");
            login.OnLoginAttempt += (sender, args) =>
            {
                Console.WriteLine($"  ▶ Login attempt recorded");
                Console.WriteLine($"    Username: {args.Username}");
                Console.WriteLine($"    Time: {args.AttemptTime:HH:mm:ss}");
                Console.WriteLine($"    Successful: {args.Success}");
                if (!args.Success)
                    Console.WriteLine($"    Reason: {args.FailureReason}");
            };

            Console.WriteLine("\nSimulating login attempts:");
            login.AttemptLogin("alice", "password123", true);
            System.Threading.Thread.Sleep(500);
            login.AttemptLogin("bob", "wrong", false);
            System.Threading.Thread.Sleep(500);
            login.AttemptLogin("charlie", "secret", true);
        }
    }

    // Event definition examples

    /// <summary>
    /// Simple event without arguments
    /// </summary>
    public class Door
    {
        public event Action OnOpened;

        public void Open()
        {
            OnOpened?.Invoke();
        }
    }

    /// <summary>
    /// Standard EventHandler pattern with custom EventArgs
    /// </summary>
    public class ButtonClickedEventArgs : EventArgs
    {
        public int ClickCount { get; set; }
        public DateTime ClickTime { get; set; }
    }

    public class Button
    {
        public string Name { get; set; }
        private int clickCount = 0;

        public event EventHandler<ButtonClickedEventArgs> OnClicked;

        public Button(string name) => Name = name;

        public void Click()
        {
            clickCount++;
            OnClicked?.Invoke(this, new ButtonClickedEventArgs
            {
                ClickCount = clickCount,
                ClickTime = DateTime.Now
            });
        }
    }

    /// <summary>
    /// Publisher in Publisher-Subscriber pattern
    /// </summary>
    public class Publisher
    {
        public string Name { get; set; }
        public event EventHandler<NewsEventArgs> OnNewsPublished;

        public Publisher(string name) => Name = name;

        public void PublishNews(string message)
        {
            OnNewsPublished?.Invoke(this, new NewsEventArgs { Message = message });
        }
    }

    public class NewsEventArgs : EventArgs
    {
        public string Message { get; set; }
    }

    /// <summary>
    /// Subscriber in Publisher-Subscriber pattern
    /// </summary>
    public class Subscriber
    {
        public string Name { get; set; }

        public Subscriber(string name) => Name = name;

        public void OnNewsReceived(object sender, NewsEventArgs args)
        {
            Console.WriteLine($"  ▶ {Name} received: {args.Message}");
        }
    }

    public class EventSource
    {
        public event EventHandler<MessageEventArgs> OnEvent;

        public void RaiseEvent(string message)
        {
            OnEvent?.Invoke(this, new MessageEventArgs { Message = message });
        }
    }

    public class MessageEventArgs : EventArgs
    {
        public string Message { get; set; }
    }

    /// <summary>
    /// Event subscriber
    /// </summary>
    public class EventSubscriber
    {
        public string Name { get; set; }

        public EventSubscriber(string name) => Name = name;

        public void OnEventReceived(object sender, MessageEventArgs args)
        {
            Console.WriteLine($"  ▶ {Name} received: {args.Message}");
        }
    }

    /// <summary>
    /// Generic notifier
    /// </summary>
    public class Notifier
    {
        public event Action OnEvent;

        public void RaiseEvent()
        {
            OnEvent?.Invoke();
        }
    }

    /// <summary>
    /// File processor with multiple events
    /// </summary>
    public class FileSelectedEventArgs : EventArgs
    {
        public string FileName { get; set; }
        public long FileSizeBytes { get; set; }
    }

    public class ProcessingEventArgs : EventArgs
    {
        public string FileName { get; set; }
    }

    public class ProcessingCompleteEventArgs : EventArgs
    {
        public string FileName { get; set; }
        public int LinesProcessed { get; set; }
        public TimeSpan ProcessingTime { get; set; }
    }

    public class FileProcessor
    {
        public event EventHandler<FileSelectedEventArgs> OnFileSelected;
        public event EventHandler<ProcessingEventArgs> OnProcessingStarted;
        public event EventHandler<ProcessingCompleteEventArgs> OnProcessingComplete;

        public void ProcessFile(string filename, int fileSize)
        {
            OnFileSelected?.Invoke(this, new FileSelectedEventArgs
            {
                FileName = filename,
                FileSizeBytes = fileSize
            });

            OnProcessingStarted?.Invoke(this, new ProcessingEventArgs
            {
                FileName = filename
            });

            var sw = Stopwatch.StartNew();
            System.Threading.Thread.Sleep(300);  // Simulate work
            sw.Stop();

            OnProcessingComplete?.Invoke(this, new ProcessingCompleteEventArgs
            {
                FileName = filename,
                LinesProcessed = 1000,
                ProcessingTime = sw.Elapsed
            });
        }
    }

    /// <summary>
    /// Stock market with price alerts
    /// </summary>
    public class PriceChangedEventArgs : EventArgs
    {
        public string Symbol { get; set; }
        public decimal OldPrice { get; set; }
        public decimal NewPrice { get; set; }
    }

    public class StockMarket
    {
        public event EventHandler<PriceChangedEventArgs> OnPriceChanged;
        private Dictionary<string, decimal> prices = new();

        public void SetPrice(string symbol, decimal price)
        {
            if (prices.ContainsKey(symbol))
            {
                decimal oldPrice = prices[symbol];
                prices[symbol] = price;

                OnPriceChanged?.Invoke(this, new PriceChangedEventArgs
                {
                    Symbol = symbol,
                    OldPrice = oldPrice,
                    NewPrice = price
                });
            }
            else
            {
                prices[symbol] = price;
            }
        }
    }

    public class Trader
    {
        public string Name { get; set; }

        public Trader(string name) => Name = name;

        public void OnPriceAlert(object sender, PriceChangedEventArgs args)
        {
            decimal change = args.NewPrice - args.OldPrice;
            string direction = change > 0 ? "↑" : "↓";
            Console.WriteLine($"  ▶ {Name}: {args.Symbol} {direction} {Math.Abs(change):F2}");
        }
    }

    /// <summary>
    /// Application lifecycle events
    /// </summary>
    public class ApplicationStartingEventArgs : EventArgs
    {
        public string ConfigPath { get; set; }
    }

    public class ApplicationStoppingEventArgs : EventArgs
    {
        public TimeSpan UpTime { get; set; }
    }

    public class Application
    {
        public string Name { get; set; }
        private DateTime startTime;

        public event EventHandler<ApplicationStartingEventArgs> OnStarting;
        public event EventHandler<ApplicationStoppingEventArgs> OnStopping;

        public Application(string name) => Name = name;

        public void Start(string configPath)
        {
            startTime = DateTime.Now;
            OnStarting?.Invoke(this, new ApplicationStartingEventArgs { ConfigPath = configPath });
        }

        public void Stop()
        {
            OnStopping?.Invoke(this, new ApplicationStoppingEventArgs
            {
                UpTime = DateTime.Now - startTime
            });
        }
    }

    /// <summary>
    /// Login manager with custom EventArgs
    /// </summary>
    public class LoginAttemptEventArgs : EventArgs
    {
        public string Username { get; set; }
        public DateTime AttemptTime { get; set; }
        public bool Success { get; set; }
        public string FailureReason { get; set; }
    }

    public class LoginManager
    {
        public event EventHandler<LoginAttemptEventArgs> OnLoginAttempt;

        public void AttemptLogin(string username, string password, bool shouldSucceed)
        {
            OnLoginAttempt?.Invoke(this, new LoginAttemptEventArgs
            {
                Username = username,
                AttemptTime = DateTime.Now,
                Success = shouldSucceed,
                FailureReason = shouldSucceed ? null : "Invalid credentials"
            });
        }
    }
}
