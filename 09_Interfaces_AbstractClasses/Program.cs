internal class Program
{
    // ============ Interface Definitions ============

    /// <summary>
    /// Basic interface: Shape contract.
    /// </summary>
    public interface IShape
    {
        double Area { get; }
        void Draw();
    }

    /// <summary>
    /// Basic interface: Colorable contract.
    /// </summary>
    public interface IColorable
    {
        string Color { get; set; }
        void ChangeColor(string newColor);
    }

    /// <summary>
    /// Interface with default method (C# 8.0+).
    /// </summary>
    public interface ILogger
    {
        void Log(string message);

        void LogError(string error)
        {
            Log($"[ERROR] {error}");
        }

        void LogWarning(string warning)
        {
            Log($"[WARNING] {warning}");
        }
    }

    /// <summary>
    /// Interface inheriting from another.
    /// </summary>
    public interface IAnimal
    {
        void Eat();
        string Name { get; }
    }

    public interface IPredator : IAnimal
    {
        void Hunt();  // Plus inherited: Eat(), Name
    }

    /// <summary>
    /// Conflicting interface: Same method name as IAnimal.
    /// </summary>
    public interface IRobot
    {
        void Speak();
    }

    public interface IAnimalSpeaker
    {
        void Speak();
    }

    // ============ Implementations ============

    /// <summary>
    /// Concrete implementation of IShape.
    /// </summary>
    public class Circle : IShape
    {
        public double Radius { get; set; }

        public double Area => Math.PI * Radius * Radius;

        public void Draw() => Console.WriteLine("  ● Circle");
    }

    /// <summary>
    /// Multiple interface implementation.
    /// </summary>
    public class ColoredCircle : IShape, IColorable
    {
        public double Radius { get; set; }
        public string Color { get; set; } = "Red";

        public double Area => Math.PI * Radius * Radius;

        public void Draw() => Console.WriteLine($"  ● {Color} Circle");

        public void ChangeColor(string newColor) => Color = newColor;
    }

    /// <summary>
    /// Implementation with default interface methods.
    /// </summary>
    public class ConsoleLogger : ILogger
    {
        public void Log(string message) => Console.WriteLine($"  {message}");

        // LogError and LogWarning inherited with default implementations
    }

    /// <summary>
    /// Custom logger overriding default method.
    /// </summary>
    public class FileLogger : ILogger
    {
        private List<string> _logs = new();

        public void Log(string message) => _logs.Add(message);

        // Override default LogError with custom behavior
        public void LogError(string error)
        {
            _logs.Add($"*** ERROR: {error} ***");
        }

        public void GetLogs()
        {
            Console.WriteLine("  Logged messages:");
            foreach (var log in _logs)
            {
                Console.WriteLine($"    {log}");
            }
        }
    }

    /// <summary>
    /// Explicit interface implementation for conflicts.
    /// </summary>
    public class Hybrid : IRobot, IAnimalSpeaker
    {
        // Explicit: Cannot call via instance
        void IRobot.Speak() => Console.WriteLine("  Beep boop (robot)");

        void IAnimalSpeaker.Speak() => Console.WriteLine("  Woof! (animal)");

        // Public method (not via interface)
        public void PublicSpeak() => Console.WriteLine("  Hello!");
    }

    /// <summary>
    /// Interface inheritance: Lion implements IPredator.
    /// </summary>
    public class Lion : IPredator
    {
        public string Name { get; set; } = "Leo";

        public void Eat() => Console.WriteLine($"  {Name} is eating");

        public void Hunt() => Console.WriteLine($"  {Name} hunts gazelle");
    }

    // ============ Repository Pattern (Dependency Injection) ============

    public interface IRepository<T>
    {
        T GetById(int id);
        void Save(T item);
    }

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class MemoryRepository : IRepository<User>
    {
        private Dictionary<int, User> _data = new();

        public User GetById(int id) => _data.ContainsKey(id) ? _data[id] : null!;

        public void Save(User item) => _data[item.Id] = item;
    }

    public class UserService
    {
        private readonly IRepository<User> _repo;

        public UserService(IRepository<User> repo)
        {
            _repo = repo;
        }

        public void UpdateUser(int id, string name)
        {
            var user = _repo.GetById(id);
            if (user != null)
            {
                user.Name = name;
                _repo.Save(user);
            }
        }
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates basic interface implementation.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunBasicInterfaceDemo()
    {
        Console.WriteLine("\n=== Basic Interface Demo ===\n");

        IShape circle = new Circle { Radius = 5 };
        Console.WriteLine($"Circle Area: {circle.Area:F2}");
        circle.Draw();
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates multiple interface implementation.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunMultipleInterfaceDemo()
    {
        Console.WriteLine("\n=== Multiple Interface Implementation Demo ===\n");

        var colored = new ColoredCircle { Radius = 3, Color = "Blue" };
        Console.WriteLine($"Colored Circle: {colored.Color}");
        Console.WriteLine($"Area: {colored.Area:F2}");
        colored.Draw();
        Console.WriteLine();

        colored.ChangeColor("Green");
        Console.WriteLine("After ChangeColor(\"Green\"):");
        colored.Draw();
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates default interface methods (C# 8.0+).
    /// Time Complexity: O(1)
    /// </summary>
    static void RunDefaultMethodsDemo()
    {
        Console.WriteLine("\n=== Default Interface Methods Demo (C# 8.0+) ===\n");

        ILogger consoleLogger = new ConsoleLogger();
        Console.WriteLine("ConsoleLogger:");
        consoleLogger.Log("Info message");
        consoleLogger.LogError("Something failed");
        Console.WriteLine();

        var fileLogger = new FileLogger();
        Console.WriteLine("FileLogger (custom LogError):");
        fileLogger.Log("Info message");
        fileLogger.LogError("Something failed");
        fileLogger.GetLogs();
        Console.WriteLine();

        Console.WriteLine("--- Benefits of Default Methods ---");
        Console.WriteLine("✓ Add methods to interface without breaking existing implementers");
        Console.WriteLine("✓ Provide common utility implementations");
        Console.WriteLine("✓ Gradual interface evolution\n");
    }

    /// <summary>
    /// Demonstrates explicit interface implementation for conflicts.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunExplicitImplementationDemo()
    {
        Console.WriteLine("\n=== Explicit Interface Implementation Demo ===\n");

        var hybrid = new Hybrid();

        Console.WriteLine("--- Via Interface References ---");
        var robot = (IRobot)hybrid;
        robot.Speak();  // IRobot.Speak

        var animal = (IAnimalSpeaker)hybrid;
        animal.Speak();  // IAnimalSpeaker.Speak
        Console.WriteLine();

        Console.WriteLine("--- Public Method ---");
        hybrid.PublicSpeak();  // Not via interface
        Console.WriteLine();

        Console.WriteLine("--- Why Explicit Implementation? ---");
        Console.WriteLine("When two interfaces have same method name,");
        Console.WriteLine("implement explicitly to avoid ambiguity");
        Console.WriteLine("// hybrid.Speak();  Would be ambiguous!\n");
    }

    /// <summary>
    /// Demonstrates interface inheritance.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunInterfaceInheritanceDemo()
    {
        Console.WriteLine("\n=== Interface Inheritance Demo ===\n");

        IPredator lion = new Lion { Name = "Simba" };
        Console.WriteLine($"Lion: {lion.Name}");

        Console.WriteLine("Calling inherited IAnimal.Eat():");
        lion.Eat();

        Console.WriteLine("Calling IPredator.Hunt():");
        lion.Hunt();
        Console.WriteLine();

        Console.WriteLine("--- Inheritance Chain ---");
        Console.WriteLine("IPredator : IAnimal");
        Console.WriteLine("  ✓ IPredator includes all IAnimal members");
        Console.WriteLine("  ✓ IPredator adds Hunt() method\n");
    }

    /// <summary>
    /// Demonstrates dependency injection pattern.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunDependencyInjectionDemo()
    {
        Console.WriteLine("\n=== Dependency Injection Pattern Demo ===\n");

        // Create repository
        var repo = new MemoryRepository();
        repo.Save(new User { Id = 1, Name = "Alice" });
        repo.Save(new User { Id = 2, Name = "Bob" });

        // Inject repository into service
        var service = new UserService(repo);

        Console.WriteLine("--- Before Update ---");
        var user = repo.GetById(1);
        Console.WriteLine($"  User 1: {user.Name}");

        Console.WriteLine("--- After Service.UpdateUser ---");
        service.UpdateUser(1, "Alice Smith");
        user = repo.GetById(1);
        Console.WriteLine($"  User 1: {user.Name}");
        Console.WriteLine();

        Console.WriteLine("--- Benefits ---");
        Console.WriteLine("✓ Loose coupling (service depends on interface)");
        Console.WriteLine("✓ Easy to test (inject mock repository)");
        Console.WriteLine("✓ Easy to switch implementations\n");
    }

    /// <summary>
    /// Demonstrates polymorphic interface usage.
    /// Time Complexity: O(n)
    /// </summary>
    static void RunPolymorphicInterfaceDemo()
    {
        Console.WriteLine("\n=== Polymorphic Interface Usage Demo ===\n");

        IShape[] shapes = new IShape[]
        {
            new Circle { Radius = 2 },
            new ColoredCircle { Radius = 3, Color = "Red" }
        };

        Console.WriteLine("--- Call Same Method on Different Objects ---");
        double totalArea = 0;
        foreach (var shape in shapes)
        {
            shape.Draw();
            Console.WriteLine($"  Area: {shape.Area:F2}");
            totalArea += shape.Area;
        }

        Console.WriteLine($"Total Area: {totalArea:F2}\n");

        Console.WriteLine("--- Key Benefit ---");
        Console.WriteLine("Write code for interface, works with any implementation");
        Console.WriteLine("Add new shapes without changing loop code\n");
    }

    /// <summary>
    /// Demonstrates interface segregation principle.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunInterfaceSegregationDemo()
    {
        Console.WriteLine("\n=== Interface Segregation Principle Demo ===\n");

        Console.WriteLine("--- Bad: Bloated Interface ---");
        Console.WriteLine("interface IWorker");
        Console.WriteLine("{");
        Console.WriteLine("    void Work();");
        Console.WriteLine("    void Eat();      // Robots don't eat!");
        Console.WriteLine("    void Sleep();    // Robots don't sleep!");
        Console.WriteLine("}\n");

        Console.WriteLine("--- Good: Segregated Interfaces ---");
        Console.WriteLine("interface IWorker { void Work(); }");
        Console.WriteLine("interface IAnimal { void Eat(); void Sleep(); }\n");

        Console.WriteLine("public class Robot : IWorker");
        Console.WriteLine("{ public void Work() { } }  // Only needed method\n");

        Console.WriteLine("public class Human : IWorker, IAnimal");
        Console.WriteLine("{ /* implements all */ }\n");

        Console.WriteLine("--- Benefit ---");
        Console.WriteLine("✓ Clients only depend on methods they use");
        Console.WriteLine("✓ Easier to implement");
        Console.WriteLine("✓ More flexible\n");
    }

    /// <summary>
    /// Demonstrates interface vs abstract class comparison.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunInterfaceVsAbstractDemo()
    {
        Console.WriteLine("\n=== Interface vs Abstract Class Comparison ===\n");

        Console.WriteLine("--- Interface (ILogger) ---");
        Console.WriteLine("✓ Define contract only");
        Console.WriteLine("✓ Multiple implementations");
        Console.WriteLine("✓ No shared state");
        Console.WriteLine("✓ Many unrelated types can implement");
        Console.WriteLine("✓ C# 8.0+: Can have default methods\n");

        Console.WriteLine("--- Abstract Class (PredatorBase) ---");
        Console.WriteLine("✓ Define contract + shared code");
        Console.WriteLine("✓ Single inheritance");
        Console.WriteLine("✓ Can have fields/state");
        Console.WriteLine("✓ Related types hierarchy");
        Console.WriteLine("✓ Constructors, access modifiers more flexible\n");

        Console.WriteLine("--- When to Use? ---");
        Console.WriteLine("Interface: Unrelated types with same capability");
        Console.WriteLine("Abstract:  'is-a' relationship with shared behavior\n");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 09: Interfaces & Abstract Classes           ║");
        Console.WriteLine("║  Contracts, Default Methods, Explicit Impl.          ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunBasicInterfaceDemo();
        // RunMultipleInterfaceDemo();
        // RunDefaultMethodsDemo();
        // RunExplicitImplementationDemo();
        // RunInterfaceInheritanceDemo();
        // RunDependencyInjectionDemo();
        // RunPolymorphicInterfaceDemo();
        // RunInterfaceSegregationDemo();
        // RunInterfaceVsAbstractDemo();

        // Run all demonstrations
        RunBasicInterfaceDemo();
        RunMultipleInterfaceDemo();
        RunDefaultMethodsDemo();
        RunExplicitImplementationDemo();
        RunInterfaceInheritanceDemo();
        RunDependencyInjectionDemo();
        RunPolymorphicInterfaceDemo();
        RunInterfaceSegregationDemo();
        RunInterfaceVsAbstractDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 09 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
