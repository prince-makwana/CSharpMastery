using System.Diagnostics;

internal class Program
{
    // ============ Type Definitions ============

    /// <summary>
    /// Reference type (class) allocated on heap.
    /// Assignment copies reference only.
    /// </summary>
    class PersonClass
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        // Default constructor
        public PersonClass() { }

        // Parameterized constructor
        public PersonClass(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString() => $"{Name}, {Age}";
    }

    /// <summary>
    /// Value type (struct) allocated on stack.
    /// Assignment copies all bytes (O(m) where m = size).
    /// </summary>
    struct PointStruct
    {
        public int X { get; set; }
        public int Y { get; set; }

        public PointStruct(int x, int y) => (X, Y) = (x, y);

        public override string ToString() => $"({X}, {Y})";
    }

    /// <summary>
    /// Readonly struct – immutable value type.
    /// Compiler prevents field modifications after construction.
    /// </summary>
    readonly struct Vector
    {
        public double X { get; }
        public double Y { get; }

        public Vector(double x, double y) => (X, Y) = (x, y);

        // Method cannot modify readonly fields
        public double Magnitude() => Math.Sqrt(X * X + Y * Y);

        public override string ToString() => $"Vector({X:F2}, {Y:F2})";
    }

    /// <summary>
    /// Struct with explicit parameterless constructor.
    /// Auto-initializes all fields to 0/false/null.
    /// </summary>
    struct Color
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        // Parameterless constructor (C# 10+)
        public Color() => (R, G, B) = (255, 255, 255);  // Default: white

        public Color(byte r, byte g, byte b) => (R, G, B) = (r, g, b);

        public override string ToString() => $"RGB({R}, {G}, {B})";
    }

    /// <summary>
    /// Counter class with static members.
    /// Static field shared by all instances.
    /// Static constructor runs once per type.
    /// </summary>
    class Counter
    {
        private static int _totalCount = 0;  // Shared across all instances
        private int _instanceId;

        static Counter()
        {
            // Static constructor – runs once
            Console.WriteLine("  [Static Constructor] Counter type initialized");
        }

        // Instance constructor
        public Counter()
        {
            _totalCount++;
            _instanceId = _totalCount;
        }

        public int InstanceId => _instanceId;
        public static int TotalCount => _totalCount;

        public override string ToString() => $"Counter#{_instanceId}";
    }

    /// <summary>
    /// Mutable struct – shows copy-on-assignment behavior.
    /// Each assignment copies entire struct.
    /// </summary>
    struct MutablePosition
    {
        public int X { get; set; }
        public int Y { get; set; }

        public MutablePosition(int x, int y) => (X, Y) = (x, y);

        public void MoveBy(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }

        public override string ToString() => $"({X}, {Y})";
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates class reference semantics.
    /// Time Complexity: O(1) for reference copy
    /// </summary>
    static void RunClassReferenceSemanticsDemo()
    {
        Console.WriteLine("\n=== Class Reference Semantics Demo ===\n");

        Console.WriteLine("--- Creating and Assigning Classes ---");
        var p1 = new PersonClass("Alice", 30);
        Console.WriteLine($"p1 = new PersonClass(\"Alice\", 30): {p1}");

        var p2 = p1;  // Copy reference, not value
        Console.WriteLine($"p2 = p1 (assigns reference only)");

        // Modify through p2
        p2.Name = "Bob";
        Console.WriteLine($"p2.Name = \"Bob\"");
        Console.WriteLine($"p1.Name = {p1.Name}  (also changed! Same object)");
        Console.WriteLine($"p1 == p2: {p1 == p2}  (same reference)");
        Console.WriteLine($"object.ReferenceEquals(p1, p2): {object.ReferenceEquals(p1, p2)}\n");

        Console.WriteLine("--- Independent Copies ---");
        var p3 = new PersonClass("Charlie", 35);
        var p4 = new PersonClass("Charlie", 35);
        Console.WriteLine($"p3.Equals(p4): {p3.Equals(p4)}  (different objects, default equality)");
        Console.WriteLine($"object.ReferenceEquals(p3, p4): {object.ReferenceEquals(p3, p4)}\n");

        Console.WriteLine("--- Null Assignment ---");
        PersonClass? nullPerson = null;
        Console.WriteLine($"nullPerson = null: {nullPerson?.ToString() ?? "null"}\n");
    }

    /// <summary>
    /// Demonstrates struct value semantics.
    /// Time Complexity: O(m) for value copy, m = struct size
    /// </summary>
    static void RunStructValueSemanticsDemo()
    {
        Console.WriteLine("\n=== Struct Value Semantics Demo ===\n");

        Console.WriteLine("--- Creating and Assigning Structs ---");
        var pt1 = new PointStruct(10, 20);
        Console.WriteLine($"pt1 = new PointStruct(10, 20): {pt1}");

        var pt2 = pt1;  // Copy entire struct value
        Console.WriteLine($"pt2 = pt1 (copies all bytes)");

        // Modify pt2
        pt2.X = 100;
        Console.WriteLine($"pt2.X = 100");
        Console.WriteLine($"pt1.X = {pt1.X}  (unchanged! Independent copy)");
        Console.WriteLine($"pt1.Equals(pt2): {pt1.Equals(pt2)} (value equality)\n");

        Console.WriteLine("--- Assignment Performance ---");
        Console.WriteLine("Note: Struct assignment is O(m) where m = struct size");
        Console.WriteLine("For small structs (< 128 bytes), stack allocation is faster than heap GC\n");
    }

    /// <summary>
    /// Demonstrates readonly struct immutability.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunReadonlyStructDemo()
    {
        Console.WriteLine("\n=== Readonly Struct Demo ===\n");

        var vec1 = new Vector(3.0, 4.0);
        Console.WriteLine($"vec1 = new Vector(3.0, 4.0): {vec1}");

        double mag = vec1.Magnitude();
        Console.WriteLine($"vec1.Magnitude() = {mag}  (3-4-5 triangle)\n");

        Console.WriteLine("--- Immutability Guarantee ---");
        Console.WriteLine("readonly struct Vector { public double X { get; } }");
        Console.WriteLine("Fields are readonly (init-only properties)");
        // vec1.X = 5.0;  // Compiler error
        Console.WriteLine("Attempting to modify would cause compiler error\n");

        Console.WriteLine("--- Performance Benefit ---");
        Console.WriteLine("readonly structs can be passed by reference internally");
        Console.WriteLine("Avoids stack copying in method calls\n");

        // Value equality
        var vec2 = new Vector(3.0, 4.0);
        Console.WriteLine($"vec1.Equals(vec2): {vec1.Equals(vec2)}  (value equality)\n");
    }

    /// <summary>
    /// Demonstrates constructors: instance, parameterless, and field initializers.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunConstructorsDemo()
    {
        Console.WriteLine("\n=== Constructors Demo ===\n");

        Console.WriteLine("--- Default (Parameterless) Constructor ---");
        var p1 = new PersonClass();
        Console.WriteLine($"new PersonClass(): Name=\"{p1.Name}\", Age={p1.Age}");
        Console.WriteLine("(Default ctor leaves fields uninitialized)\n");

        Console.WriteLine("--- Parameterized Constructor ---");
        var p2 = new PersonClass("Diana", 28);
        Console.WriteLine($"new PersonClass(\"Diana\", 28): {p2}\n");

        Console.WriteLine("--- Struct Field Initializer ---");
        var c1 = new Color();
        Console.WriteLine($"new Color(): {c1}  (default ctor sets RGB to 255,255,255 - white)");

        var c2 = new Color(255, 0, 0);
        Console.WriteLine($"new Color(255, 0, 0): {c2}  (red)\n");

        Console.WriteLine("--- Constructor Chaining (this) ---");
        // Not shown in this example, but mentioned in README
        Console.WriteLine("Constructors can call other constructors via 'this(args)'\n");
    }

    /// <summary>
    /// Demonstrates static members: fields, methods, constructors.
    /// Time Complexity: O(1) access; O(c) for static ctor
    /// </summary>
    static void RunStaticMembersDemo()
    {
        Console.WriteLine("\n=== Static Members Demo ===\n");

        Console.WriteLine("--- Static Constructor ---");
        Console.WriteLine("Creating first Counter instance...");
        var c1 = new Counter();
        Console.WriteLine($"Created: {c1}\n");

        Console.WriteLine("--- Static Field (Shared) ---");
        Console.WriteLine($"Counter.TotalCount: {Counter.TotalCount}  (shared across all instances)");

        var c2 = new Counter();
        Console.WriteLine($"Created: {c2}");
        Console.WriteLine($"Counter.TotalCount: {Counter.TotalCount}  (incremented)\n");

        var c3 = new Counter();
        Console.WriteLine($"Created: {c3}");
        Console.WriteLine($"Counter.TotalCount: {Counter.TotalCount}\n");

        Console.WriteLine("--- Accessing Static Members ---");
        Console.WriteLine($"Counter.TotalCount (via type): {Counter.TotalCount}");
        // Can also access via instance (not recommended)
        Console.WriteLine($"c1.InstanceId (via instance): {c1.InstanceId}\n");
    }

    /// <summary>
    /// Demonstrates mutable struct behavior and copy-on-assignment.
    /// Time Complexity: O(m) for assignment
    /// </summary>
    static void RunMutableStructDemo()
    {
        Console.WriteLine("\n=== Mutable Struct Demo (Copy on Assignment) ===\n");

        MutablePosition pos1 = new MutablePosition(0, 0);
        Console.WriteLine($"pos1 = {pos1}");

        // Assignment copies entire struct
        MutablePosition pos2 = pos1;
        Console.WriteLine($"pos2 = pos1 (copies all bytes)");

        // Modify pos2
        pos2.MoveBy(10, 20);
        Console.WriteLine($"pos2.MoveBy(10, 20): pos2 = {pos2}");
        Console.WriteLine($"pos1 = {pos1}  (unchanged)\n");

        Console.WriteLine("--- Gotcha: Struct in Array ---");
        var positions = new MutablePosition[1];
        positions[0] = new MutablePosition(5, 5);
        Console.WriteLine($"positions[0] = {positions[0]}");

        // This modifies the array element, not original
        positions[0].MoveBy(10, 10);
        Console.WriteLine($"After Move via array: positions[0] = {positions[0]}\n");

        Console.WriteLine("--- Performance Note ---");
        Console.WriteLine("Mutable structs cause confusion (copies on assignment)");
        Console.WriteLine("Best practice: Keep structs either immutable OR small\n");
    }

    /// <summary>
    /// Demonstrates struct vs class allocation and GC pressure.
    /// Time Complexity: O(1) for creation, O(n) for GC
    /// </summary>
    static void RunAllocationComparisonDemo()
    {
        Console.WriteLine("\n=== Class vs Struct Allocation Demo ===\n");

        const int iterations = 100000;

        // Class allocation (heap)
        Console.WriteLine("--- Class Allocation (Heap) ---");
        var sw1 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var p = new PersonClass("Test", 25);
            _ = p.Name;  // Access to prevent optimization
        }
        sw1.Stop();
        Console.WriteLine($"Created {iterations} class instances: {sw1.ElapsedMilliseconds}ms");
        Console.WriteLine("(Includes heap allocation + future GC)\n");

        // Struct allocation (stack)
        Console.WriteLine("--- Struct Allocation (Stack) ---");
        var sw2 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var pt = new PointStruct(10, 20);
            _ = pt.X;  // Access
        }
        sw2.Stop();
        Console.WriteLine($"Created {iterations} struct instances: {sw2.ElapsedMilliseconds}ms");
        Console.WriteLine("(Stack allocation only, no GC)\n");

        Console.WriteLine($"Ratio: Class is {sw1.ElapsedMilliseconds / (double)sw2.ElapsedMilliseconds:F1}x slower");
        Console.WriteLine("(Class overhead from heap allocation + GC pressure)\n");
    }

    /// <summary>
    /// Demonstrates primary constructors (C# 12+).
    /// Time Complexity: O(1)
    /// </summary>
    static void RunPrimaryConstructorDemo()
    {
        Console.WriteLine("\n=== Primary Constructor Demo (C# 12+) ===\n");

        Console.WriteLine("--- Syntax ---");
        Console.WriteLine("public class Employee(string name, int salary)");
        Console.WriteLine("{");
        Console.WriteLine("    public string Name { get; } = name;  // Captured parameter");
        Console.WriteLine("    public int Salary { get; } = salary;");
        Console.WriteLine("}\n");

        var emp1 = new Employee("Eve", 80000);
        Console.WriteLine($"emp1 = new Employee(\"Eve\", 80000)");
        Console.WriteLine($"emp1.Name: {emp1.Name}, emp1.Salary: {emp1.Salary}\n");

        Console.WriteLine("--- Benefits ---");
        Console.WriteLine("• Parameters in scope throughout class (captured)");
        Console.WriteLine("• Reduces boilerplate (no field declarations)");
        Console.WriteLine("• Automatic property initialization\n");
    }

    /// <summary>
    /// Demonstrates required properties (C# 11+).
    /// Time Complexity: O(1)
    /// </summary>
    static void RunRequiredPropertiesDemo()
    {
        Console.WriteLine("\n=== Required Properties Demo (C# 11+) ===\n");

        Console.WriteLine("--- Enforced Initialization ---");
        // Must initialize required properties
        var emp = new Employee("Frank", 90000);
        Console.WriteLine($"emp = new Employee(\"Frank\", 90000)");
        Console.WriteLine($"emp.Name: {emp.Name}, emp.Salary: {emp.Salary}\n");

        // This would not compile:
        // var incomplete = new Employee { Salary = 50000 };  // Error: missing required Name

        Console.WriteLine("--- Use Case ---");
        Console.WriteLine("Ensures objects initialized with required fields");
        Console.WriteLine("Prevents incomplete object construction\n");
    }

    // ============ Helper Types ============

    /// <summary>
    /// Employee class using primary constructor (C# 12+).
    /// </summary>
    public class Employee(string name, int salary)
    {
        public string Name { get; } = name;
        public int Salary { get; } = salary;

        public override string ToString() => $"{Name}: ${Salary}";
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 06: Classes & Objects & Structs             ║");
        Console.WriteLine("║  Stack vs Heap, Constructors, Readonly, Static      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunClassReferenceSemanticsDemo();
        // RunStructValueSemanticsDemo();
        // RunReadonlyStructDemo();
        // RunConstructorsDemo();
        // RunStaticMembersDemo();
        // RunMutableStructDemo();
        // RunAllocationComparisonDemo();
        // RunPrimaryConstructorDemo();
        // RunRequiredPropertiesDemo();

        // Run all demonstrations
        RunClassReferenceSemanticsDemo();
        RunStructValueSemanticsDemo();
        RunReadonlyStructDemo();
        RunConstructorsDemo();
        RunStaticMembersDemo();
        RunMutableStructDemo();
        RunAllocationComparisonDemo();
        RunPrimaryConstructorDemo();
        RunRequiredPropertiesDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 06 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
