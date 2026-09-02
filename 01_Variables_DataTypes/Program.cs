internal class Program
{
    /// <summary>
    /// Demonstrates value types stored on stack and reference types on heap.
    /// Key insight: value types create copies; reference types share same object.
    /// Time Complexity: All operations O(1)
    /// </summary>
    static void RunValueVsReferenceDemo()
    {
        Console.WriteLine("\n=== Value vs Reference Types Demo ===\n");

        // Value Type Demo
        Console.WriteLine("--- Value Types (Stack) ---");
        int x = 5;
        int y = x;  // y gets a COPY of 5
        y = 10;

        Console.WriteLine($"x = {x}, y = {y}");
        Console.WriteLine("Explanation: x and y are independent copies. Modifying y doesn't affect x.\n");

        // Reference Type Demo
        Console.WriteLine("--- Reference Types (Heap) ---");
        Person p1 = new Person { Name = "Alice" };
        Person p2 = p1;  // p2 points to SAME object
        p2.Name = "Bob";

        Console.WriteLine($"p1.Name = {p1.Name}, p2.Name = {p2.Name}");
        Console.WriteLine("Explanation: p1 and p2 reference the same Person object. Modifying p2 affects p1.\n");

        // Struct (Value Type) vs Class (Reference Type)
        Console.WriteLine("--- Struct (Value) vs Class (Reference) ---");
        Point point1 = new Point { X = 10, Y = 20 };
        Point point2 = point1;
        point2.X = 100;

        Console.WriteLine($"point1: X={point1.X}, Y={point1.Y}");
        Console.WriteLine($"point2: X={point2.X}, Y={point2.Y}");
        Console.WriteLine("Explanation: Struct is value type, so point2 got a copy. point1 unchanged.\n");
    }

    /// <summary>
    /// Demonstrates implicit casting (safe, automatic) and explicit casting (requires developer responsibility).
    /// Time Complexity: O(1) for both
    /// </summary>
    static void RunImplicitCastingDemo()
    {
        Console.WriteLine("\n=== Implicit Casting Demo ===\n");

        // Implicit: smaller → larger type (safe, no data loss)
        int intValue = 42;
        long longValue = intValue;  // Implicit – compiler knows no data loss
        double doubleValue = intValue;

        Console.WriteLine($"intValue: {intValue}");
        Console.WriteLine($"longValue (implicit from int): {longValue}");
        Console.WriteLine($"doubleValue (implicit from int): {doubleValue}");
        Console.WriteLine("Explanation: int → long and int → double are safe; implicit cast allowed.\n");
    }

    /// <summary>
    /// Demonstrates explicit casting when data loss is possible.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunExplicitCastingDemo()
    {
        Console.WriteLine("\n=== Explicit Casting Demo ===\n");

        // Explicit: larger → smaller type (may lose data)
        double d = 3.14;
        int i = (int)d;  // Explicit cast; loses decimal part
        Console.WriteLine($"double value: {d}");
        Console.WriteLine($"Explicitly cast to int: {i}");
        Console.WriteLine("Explanation: Casting 3.14 to int truncates to 3 (data loss).\n");

        // Explicit: incompatible types
        long largeNumber = 300;
        byte smallByte = (byte)largeNumber;  // Explicit cast; may overflow
        Console.WriteLine($"long value: {largeNumber}");
        Console.WriteLine($"Explicitly cast to byte: {smallByte}");
        Console.WriteLine("Explanation: 300 exceeds byte range (0-255); result wraps around.\n");
    }

    /// <summary>
    /// Demonstrates string parsing methods with time complexity O(n).
    /// Time Complexity: O(n) where n = string length
    /// </summary>
    static void RunStringParsingDemo()
    {
        Console.WriteLine("\n=== String Parsing (Parse, TryParse, Convert) Demo ===\n");

        string numberString = "123";

        // int.Parse: O(n) – throws exception on invalid input
        int parsed = int.Parse(numberString);
        Console.WriteLine($"int.Parse(\"{numberString}\") = {parsed}");

        // int.TryParse: O(n) – safer, returns bool
        if (int.TryParse("456", out int tryParsed))
        {
            Console.WriteLine($"int.TryParse(\"456\") successful: {tryParsed}");
        }

        // Failed TryParse
        if (!int.TryParse("abc", out int failed))
        {
            Console.WriteLine("int.TryParse(\"abc\") failed (returned false)");
        }

        // Convert.ToInt32: O(n) – flexible, handles various types
        int converted = Convert.ToInt32("789");
        Console.WriteLine($"Convert.ToInt32(\"789\") = {converted}");

        Console.WriteLine("Explanation: All parsing operations scan the string linearly → O(n) complexity.\n");
    }

    /// <summary>
    /// Demonstrates nullable reference type annotations introduced in C# 8.0.
    /// Time Complexity: All operations O(1)
    /// </summary>
    static void RunNullableReferenceTypesDemo()
    {
        Console.WriteLine("\n=== Nullable Reference Types (?., ??, !, ??=) Demo ===\n");

        // string? – explicitly nullable
        string? maybeNull = GetNameOrNull(true);
        string? definitelyNull = GetNameOrNull(false);

        Console.WriteLine($"maybeNull = {maybeNull}");
        Console.WriteLine($"definitelyNull = {definitelyNull}\n");

        // ?? (null-coalescing) – provide default if null
        string name = GetNameOrNull(false) ?? "DefaultName";
        Console.WriteLine($"Using ?? operator: name = {name}");
        Console.WriteLine("Explanation: GetNameOrNull returned null, so ?? provided 'DefaultName'.\n");

        // ?. (null-conditional) – safely call methods on potentially null objects
        string? result = GetNameOrNull(true)?.ToUpper();
        Console.WriteLine($"Using ?. operator: result = {result}");

        string? nullResult = GetNameOrNull(false)?.ToUpper();
        Console.WriteLine($"Using ?. on null: result = {nullResult}");
        Console.WriteLine("Explanation: ?. safely returns null if object is null; otherwise calls method.\n");

        // ??= (null-coalescing assignment) – assign only if null
        string? myName = null;
        myName ??= "AssignedName";
        Console.WriteLine($"After ??= assignment: myName = {myName}");

        myName ??= "AnotherName";  // Won't assign since myName is not null
        Console.WriteLine($"After second ??= (no change): myName = {myName}");
        Console.WriteLine("Explanation: ??= only assigns if variable is null.\n");

        // ! (null-forgiving) – suppress null warning (use sparingly)
        string nonNullName = GetNameOrNull(true)!;  // Tells compiler: "I'm sure this isn't null"
        Console.WriteLine($"Using ! operator: nonNullName = {nonNullName}");
        Console.WriteLine("Explanation: ! suppresses compiler warnings; use only when 100% certain.\n");
    }

    /// <summary>
    /// Demonstrates boxing (value type → object) and unboxing (object → value type).
    /// Time Complexity: Both O(1), but boxing allocates heap memory
    /// </summary>
    static void RunBoxingUnboxingDemo()
    {
        Console.WriteLine("\n=== Boxing & Unboxing Demo ===\n");

        int intValue = 42;

        // Boxing: value type → object (allocates heap memory)
        object boxedValue = intValue;
        Console.WriteLine($"Original int: {intValue}");
        Console.WriteLine($"Boxed as object: {boxedValue}");
        Console.WriteLine("Explanation: Boxing creates heap allocation; intValue copied to object.\n");

        // Unboxing: object → value type (retrieves from heap)
        int unboxedValue = (int)boxedValue;
        Console.WriteLine($"Unboxed back to int: {unboxedValue}");
        Console.WriteLine("Explanation: Unboxing extracts value from boxed object.\n");

        // Collected boxed values (reference type)
        object[] boxedIntegers = new object[3];
        for (int i = 0; i < 3; i++)
        {
            boxedIntegers[i] = i * 10;  // Boxing occurs here
        }

        Console.WriteLine("Boxed integers in array:");
        foreach (object? boxed in boxedIntegers)
        {
            if (boxed is int unboxed)
            {
                Console.WriteLine($"  {unboxed}");
            }
        }
        Console.WriteLine("Explanation: Each assignment to object[] causes boxing. Pattern matching with 'is' safely unboxes.\n");
    }

    /// <summary>
    /// Demonstrates type checking at runtime using 'is' keyword and pattern matching.
    /// Time Complexity: O(1) for single type checks
    /// </summary>
    static void RunTypeCheckingDemo()
    {
        Console.WriteLine("\n=== Type Checking & Pattern Matching Demo ===\n");

        object obj1 = "Hello";
        object obj2 = 42;
        object obj3 = new Person { Name = "Charlie" };

        // 'is' keyword checks type at runtime
        Console.WriteLine("--- Using 'is' keyword ---");
        Console.WriteLine($"obj1 is string: {obj1 is string}");
        Console.WriteLine($"obj2 is int: {obj2 is int}");
        Console.WriteLine($"obj3 is Person: {obj3 is Person}\n");

        // Pattern matching with 'is' and casting
        Console.WriteLine("--- Pattern matching with type and casting ---");
        if (obj1 is string str)
        {
            Console.WriteLine($"obj1 is string with value: {str.ToUpper()}");
        }

        if (obj2 is int number)
        {
            Console.WriteLine($"obj2 is int with value: {number * 2}");
        }

        if (obj3 is Person person)
        {
            Console.WriteLine($"obj3 is Person with name: {person.Name}");
        }

        Console.WriteLine("Explanation: 'is' with pattern combines type check and cast in one expression.\n");
    }

    // ============ Helper Classes ============

    /// <summary>
    /// Helper class (reference type) for demonstrations.
    /// Stored on heap; multiple references point to same instance.
    /// </summary>
    class Person
    {
        public string? Name { get; set; }

        public override string ToString() => $"Person: {Name ?? "Unknown"}";
    }

    /// <summary>
    /// Helper struct (value type) for demonstrations.
    /// Stored on stack; each variable gets its own copy.
    /// </summary>
    struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public override string ToString() => $"({X}, {Y})";
    }

    /// <summary>
    /// Helper method that returns nullable string.
    /// Used to demonstrate null-coalescing and null-conditional operators.
    /// </summary>
    static string? GetNameOrNull(bool returnValue)
    {
        return returnValue ? "John" : null;
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Project 01: Variables & Data Types                ║");
        Console.WriteLine("║    Value vs Reference, Casting, Nullable Types      ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunValueVsReferenceDemo();
        // RunImplicitCastingDemo();
        // RunExplicitCastingDemo();
        // RunStringParsingDemo();
        // RunNullableReferenceTypesDemo();
        // RunBoxingUnboxingDemo();
        // RunTypeCheckingDemo();

        // Run all demonstrations
        RunValueVsReferenceDemo();
        RunImplicitCastingDemo();
        RunExplicitCastingDemo();
        RunStringParsingDemo();
        RunNullableReferenceTypesDemo();
        RunBoxingUnboxingDemo();
        RunTypeCheckingDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 01 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
