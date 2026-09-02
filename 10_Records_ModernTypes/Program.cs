using System.Collections.Generic;

internal class Program
{
    // ============ Record Definitions ============

    /// <summary>
    /// Basic record class using primary constructor syntax.
    /// Immutable by default (init-only properties).
    /// Value-based equality.
    /// </summary>
    public record Person(string Name, int Age);

    /// <summary>
    /// Record with additional members.
    /// </summary>
    public record Employee(string Name, int Age, string Department)
    {
        public bool IsManager => Department == "Management";

        public override string ToString() => $"{Name} ({Department})";
    }

    /// <summary>
    /// Record struct (value type, C# 10+).
    /// </summary>
    public record struct Point(double X, double Y);

    /// <summary>
    /// Record with custom logic (cannot have custom constructor with same signature).
    /// </summary>
    public record Product(string Name, decimal Price)
    {
        // Validation done via init-only property
        public decimal Price { get; init; } = Price >= 0 ? Price : throw new ArgumentException("Price must be non-negative");
    }

    /// <summary>
    /// Derived record inheriting from base record.
    /// </summary>
    public record Manager(string Name, int Age, string Department, int TeamSize)
        : Employee(Name, Age, Department)
    {
    }

    /// <summary>
    /// Record for domain model example.
    /// </summary>
    public record Order(int OrderId, string CustomerId, decimal Amount, OrderStatus Status)
    {
        public bool IsFulfilled => Status == OrderStatus.Completed;
    }

    public enum OrderStatus
    {
        Pending,
        Processing,
        Completed,
        Cancelled
    }

    /// <summary>
    /// Traditional class for comparison.
    /// Uses reference equality by default.
    /// </summary>
    public class PersonClass
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public override string ToString() => $"{Name}, {Age}";
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates record creation and built-in ToString().
    /// Time Complexity: O(1)
    /// </summary>
    static void RunBasicRecordDemo()
    {
        Console.WriteLine("\n=== Basic Record Demo ===\n");

        var person = new Person("Alice", 30);
        Console.WriteLine($"person = new Person(\"Alice\", 30)");
        Console.WriteLine($"ToString(): {person}");
        Console.WriteLine();

        var emp = new Employee("Bob", 25, "Engineering");
        Console.WriteLine($"emp = new Employee(\"Bob\", 25, \"Engineering\")");
        Console.WriteLine($"ToString(): {emp}");
        Console.WriteLine($"emp.IsManager: {emp.IsManager}\n");
    }

    /// <summary>
    /// Demonstrates value-based equality in records.
    /// Time Complexity: O(k) where k = properties
    /// </summary>
    static void RunValueEqualityDemo()
    {
        Console.WriteLine("\n=== Value-Based Equality Demo ===\n");

        var p1 = new Person("Alice", 30);
        var p2 = new Person("Alice", 30);
        var p3 = new Person("Bob", 30);

        Console.WriteLine("--- Record Equality (by value) ---");
        Console.WriteLine($"p1: {p1}");
        Console.WriteLine($"p2: {p2}");
        Console.WriteLine($"p3: {p3}\n");

        Console.WriteLine($"p1 == p2: {p1 == p2}  (same values → true)");
        Console.WriteLine($"p1 == p3: {p1 == p3}  (different Name → false)");
        Console.WriteLine($"ReferenceEquals(p1, p2): {object.ReferenceEquals(p1, p2)}  (different objects)\n");

        // Compare with classes
        Console.WriteLine("--- Class Equality (by reference) ---");
        var pc1 = new PersonClass { Name = "Alice", Age = 30 };
        var pc2 = new PersonClass { Name = "Alice", Age = 30 };

        Console.WriteLine($"pc1 == pc2: {pc1 == pc2}  (different objects → false)");
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates with expression for non-destructive mutation.
    /// Time Complexity: O(k) where k = properties
    /// </summary>
    static void RunWithExpressionDemo()
    {
        Console.WriteLine("\n=== With Expression Demo ===\n");

        var original = new Person("Alice", 30);
        Console.WriteLine($"original: {original}\n");

        // Create copy with one property changed
        var updated = original with { Age = 31 };
        Console.WriteLine("updated = original with { Age = 31 }");
        Console.WriteLine($"updated: {updated}");
        Console.WriteLine($"original: {original}  (unchanged)\n");

        // Multiple properties
        var modified = updated with { Name = "Alice Smith", Age = 32 };
        Console.WriteLine("modified = updated with { Name = \"Alice Smith\", Age = 32 }");
        Console.WriteLine($"modified: {modified}\n");

        Console.WriteLine("--- With Expression Benefits ---");
        Console.WriteLine("✓ Create modified copies without manual assignment");
        Console.WriteLine("✓ Immutability preserved (original unchanged)");
        Console.WriteLine("✓ Cleaner than constructor calls\n");
    }

    /// <summary>
    /// Demonstrates record deconstruction.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunDeconstructionDemo()
    {
        Console.WriteLine("\n=== Record Deconstruction Demo ===\n");

        var person = new Person("Charlie", 35);

        Console.WriteLine("--- Full Deconstruction ---");
        (string name, int age) = person;
        Console.WriteLine($"(string name, int age) = person");
        Console.WriteLine($"name: {name}, age: {age}\n");

        var emp = new Employee("Diana", 28, "Sales");
        Console.WriteLine("--- Multiple Property Deconstruction ---");
        (string empName, int empAge, string dept) = emp;
        Console.WriteLine($"(string empName, int empAge, string dept) = emp");
        Console.WriteLine($"empName: {empName}, empAge: {empAge}, dept: {dept}\n");

        Console.WriteLine("--- With Discard (_) ---");
        (string n, _) = person;  // Ignore age
        Console.WriteLine($"(string n, _) = person  (ignore age)");
        Console.WriteLine($"n: {n}\n");
    }

    /// <summary>
    /// Demonstrates record structs (value types, C# 10+).
    /// Time Complexity: O(1) for creation
    /// </summary>
    static void RunRecordStructDemo()
    {
        Console.WriteLine("\n=== Record Struct Demo (C# 10+) ===\n");

        var pt1 = new Point(3.0, 4.0);
        var pt2 = new Point(3.0, 4.0);

        Console.WriteLine($"pt1: {pt1}");
        Console.WriteLine($"pt2: {pt2}");
        Console.WriteLine($"pt1 == pt2: {pt1 == pt2}  (value equality)\n");

        Console.WriteLine("--- Record Struct Advantages ---");
        Console.WriteLine("✓ Value type (stack allocation, no GC)");
        Console.WriteLine("✓ Value-based equality (like record class)");
        Console.WriteLine("✓ Immutable by default");
        Console.WriteLine("✓ Better for small, immutable data\n");

        // With expression
        var updated = pt1 with { X = 5.0 };
        Console.WriteLine($"updated = pt1 with {{ X = 5.0 }}");
        Console.WriteLine($"updated: {updated}\n");
    }

    /// <summary>
    /// Demonstrates record inheritance.
    /// Time Complexity: O(k)
    /// </summary>
    static void RunRecordInheritanceDemo()
    {
        Console.WriteLine("\n=== Record Inheritance Demo ===\n");

        var manager = new Manager("Eve", 40, "Engineering", 5);
        Console.WriteLine($"manager: {manager}");
        Console.WriteLine($"  Name: {manager.Name}  (inherited)");
        Console.WriteLine($"  Department: {manager.Department}  (inherited)");
        Console.WriteLine($"  TeamSize: {manager.TeamSize}  (own)\n");

        var manager2 = new Manager("Eve", 40, "Engineering", 5);
        Console.WriteLine("--- Inheritance Equality ---");
        Console.WriteLine($"manager == manager2: {manager == manager2}");
        Console.WriteLine("(All properties including inherited ones are compared)\n");
    }

    /// <summary>
    /// Demonstrates pattern matching with records.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunPatternMatchingDemo()
    {
        Console.WriteLine("\n=== Pattern Matching with Records Demo ===\n");

        var order1 = new Order(1, "CUST001", 100m, OrderStatus.Completed);
        var order2 = new Order(2, "CUST002", 50m, OrderStatus.Pending);
        var order3 = new Order(3, "CUST003", 0m, OrderStatus.Cancelled);

        Console.WriteLine("--- Switch Expression Pattern Matching ---");
        Console.WriteLine($"order1: {order1}");
        string status1 = order1 switch
        {
            Order(_, _, _, OrderStatus.Completed) => "✓ Fulfilled",
            Order(_, _, _, OrderStatus.Pending) => "⏳ Waiting",
            Order(_, _, _, OrderStatus.Cancelled) => "✗ Cancelled",
            _ => "Unknown"
        };
        Console.WriteLine($"Status: {status1}\n");

        Console.WriteLine($"order2: {order2}");
        string status2 = order2 switch
        {
            Order(_, _, _, OrderStatus.Completed) => "✓ Fulfilled",
            Order(_, _, _, OrderStatus.Pending) => "⏳ Waiting",
            _ => "Unknown"
        };
        Console.WriteLine($"Status: {status2}\n");

        Console.WriteLine("--- Positional Pattern Matching ---");
        string TypedStatus(Order order) => order switch
        {
            (1, _, >= 100m, _) => "High-value completed",
            (_, "CUST001", _, _) => "Known customer",
            (_, _, 0m, _) => "Free order",
            _ => "Regular order"
        };

        Console.WriteLine($"order1 classification: {TypedStatus(order1)}");
        Console.WriteLine($"order3 classification: {TypedStatus(order3)}\n");
    }

    /// <summary>
    /// Demonstrates records in collections.
    /// Time Complexity: O(n)
    /// </summary>
    static void RunRecordsInCollectionsDemo()
    {
        Console.WriteLine("\n=== Records in Collections Demo ===\n");

        var employees = new List<Employee>
        {
            new("Alice", 30, "Engineering"),
            new("Bob", 25, "Sales"),
            new("Charlie", 35, "Engineering"),
            new("Diana", 28, "Sales")
        };

        Console.WriteLine("--- List of Records ---");
        foreach (var emp in employees)
        {
            Console.WriteLine($"  {emp}");
        }
        Console.WriteLine();

        // HashSet uses GetHashCode() and Equals()
        var uniqueEmps = new HashSet<Employee>
        {
            new("Alice", 30, "Engineering"),
            new("Alice", 30, "Engineering"),  // Duplicate
            new("Bob", 25, "Sales")
        };

        Console.WriteLine("--- HashSet Deduplication (via Value Equality) ---");
        Console.WriteLine($"Added 3 employees, 1 duplicate");
        Console.WriteLine($"HashSet count: {uniqueEmps.Count}  (duplicates removed)\n");

        // Dictionary value lookup
        var empDict = new Dictionary<int, Employee>
        {
            { 1, new("Alice", 30, "Engineering") },
            { 2, new("Bob", 25, "Sales") }
        };

        Console.WriteLine("--- Dictionary Lookup ---");
        var emp1 = empDict[1];
        Console.WriteLine($"empDict[1]: {emp1}\n");
    }

    /// <summary>
    /// Demonstrates record vs class for domain modeling.
    /// Time Complexity: O(1-k)
    /// </summary>
    static void RunDomainModelingDemo()
    {
        Console.WriteLine("\n=== Domain Modeling Demo ===\n");

        var order = new Order(101, "CUST789", 250.00m, OrderStatus.Processing);
        Console.WriteLine($"Order: {order}");
        Console.WriteLine($"Order.IsFulfilled: {order.IsFulfilled}\n");

        // Non-destructive update
        var completedOrder = order with { Status = OrderStatus.Completed };
        Console.WriteLine("Completed order:");
        Console.WriteLine(completedOrder);
        Console.WriteLine($"Original order unchanged: {order}\n");

        // Collections
        var orders = new List<Order>
        {
            new(1, "CUST001", 100m, OrderStatus.Completed),
            new(2, "CUST002", 200m, OrderStatus.Pending)
        };

        var pendingCount = orders.FindAll(o => o.Status == OrderStatus.Pending).Count;
        Console.WriteLine($"Pending orders: {pendingCount}\n");

        Console.WriteLine("--- Records for DTOs/Domain Models ---");
        Console.WriteLine("✓ Concise syntax");
        Console.WriteLine("✓ Immutable (safe defaults)");
        Console.WriteLine("✓ Value equality (meaningful comparisons)");
        Console.WriteLine("✓ ToString() for logging");
        Console.WriteLine("✓ With expression for updates\n");
    }

    /// <summary>
    /// Demonstrates primary constructor feature (C# 12+).
    /// Time Complexity: O(1)
    /// </summary>
    static void RunPrimaryConstructorDemo()
    {
        Console.WriteLine("\n=== Primary Constructor Demo (C# 12+) ===\n");

        Console.WriteLine("--- Record with Primary Constructor ---");
        var p = new Person("Frank", 45);
        Console.WriteLine($"person: {p}\n");

        Console.WriteLine("--- Syntax ---");
        Console.WriteLine("public record Person(string Name, int Age);");
        Console.WriteLine();
        Console.WriteLine("Parameters available throughout class:");
        Console.WriteLine("  • Auto-initialized as properties");
        Console.WriteLine("  • Available in method bodies");
        Console.WriteLine("  • Can use in initializers\n");
    }

    /// <summary>
    /// Demonstrates record equality with Hash and GetHashCode.
    /// Time Complexity: O(k)
    /// </summary>
    static void RunHashAndEqualityDemo()
    {
        Console.WriteLine("\n=== Hash Code & Equality Demo ===\n");

        var p1 = new Person("Alice", 30);
        var p2 = new Person("Alice", 30);

        Console.WriteLine("--- Equality ---");
        Console.WriteLine($"p1.Equals(p2): {p1.Equals(p2)}");
        Console.WriteLine($"p1 == p2: {p1 == p2}\n");

        Console.WriteLine("--- Hash Code ---");
        Console.WriteLine($"p1.GetHashCode(): {p1.GetHashCode()}");
        Console.WriteLine($"p2.GetHashCode(): {p2.GetHashCode()}");
        Console.WriteLine($"Hashes equal: {p1.GetHashCode() == p2.GetHashCode()}\n");

        Console.WriteLine("--- In Dictionary ---");
        var dict = new Dictionary<Person, string>();
        dict[p1] = "Alice's data";
        Console.WriteLine($"dict[p1] = \"Alice's data\"");

        // p2 has same hash and equals p1, so lookup works
        Console.WriteLine($"dict.TryGetValue(p2, out var value): {dict.TryGetValue(p2, out var value)}");
        Console.WriteLine($"value: {value}\n");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 10: Records & Modern Types                   ║");
        Console.WriteLine("║  Record Class, Record Struct, With, Primary Ctor      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunBasicRecordDemo();
        // RunValueEqualityDemo();
        // RunWithExpressionDemo();
        // RunDeconstructionDemo();
        // RunRecordStructDemo();
        // RunRecordInheritanceDemo();
        // RunPatternMatchingDemo();
        // RunRecordsInCollectionsDemo();
        // RunDomainModelingDemo();
        // RunPrimaryConstructorDemo();
        // RunHashAndEqualityDemo();

        // Run all demonstrations
        RunBasicRecordDemo();
        RunValueEqualityDemo();
        RunWithExpressionDemo();
        RunDeconstructionDemo();
        RunRecordStructDemo();
        RunRecordInheritanceDemo();
        RunPatternMatchingDemo();
        RunRecordsInCollectionsDemo();
        RunDomainModelingDemo();
        RunPrimaryConstructorDemo();
        RunHashAndEqualityDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 10 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
