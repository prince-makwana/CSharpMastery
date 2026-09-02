internal class Program
{
    // ============ Enum Definitions ============

    /// <summary>
    /// Basic enum with named constants.
    /// Each member is an int by default, stored on stack.
    /// </summary>
    enum Color
    {
        Red = 0,
        Green = 1,
        Blue = 2
    }

    /// <summary>
    /// Enum with custom integer values.
    /// </summary>
    enum HttpStatus
    {
        OK = 200,
        Created = 201,
        BadRequest = 400,
        NotFound = 404,
        ServerError = 500
    }

    /// <summary>
    /// Enum with [Flags] attribute for bitwise operations.
    /// Each value is a power of 2 (1, 2, 4, 8, ...).
    /// Used for permission systems and feature flags.
    /// </summary>
    [Flags]
    enum FilePermissions
    {
        None = 0,
        Read = 1,      // 0001
        Write = 2,     // 0010
        Execute = 4,   // 0100
        Delete = 8     // 1000
    }

    /// <summary>
    /// Enum with different underlying type (byte instead of int).
    /// Useful for space-constrained scenarios.
    /// </summary>
    enum ProcessStatus : byte
    {
        Pending = 0,
        Running = 1,
        Completed = 2,
        Failed = 3
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates basic enum usage: assignment, comparison, casting.
    /// Time Complexity: All O(1) – just integer operations
    /// </summary>
    static void RunBasicEnumDemo()
    {
        Console.WriteLine("\n=== Basic Enum Demo ===\n");

        // Assignment
        Console.WriteLine("--- Assignment (O(1)) ---");
        Color myColor = Color.Red;
        Console.WriteLine($"myColor = Color.Red: {myColor}");
        Console.WriteLine($"Enum value type: {typeof(Color).BaseType}\n");

        // Iteration
        Console.WriteLine("--- All Enum Values ---");
        Console.WriteLine("Color values:");
        foreach (Color color in Enum.GetValues(typeof(Color)))
        {
            int value = (int)color;
            Console.WriteLine($"  {color} = {value}");
        }
        Console.WriteLine();

        // Comparison
        Console.WriteLine("--- Comparison (O(1)) ---");
        Console.WriteLine($"Color.Red == Color.Red: {myColor == Color.Red}");
        Console.WriteLine($"Color.Red < Color.Blue: {Color.Red < Color.Blue}\n");

        // Cast to int
        Console.WriteLine("--- Casting to Int (O(1)) ---");
        int redValue = (int)Color.Red;
        Console.WriteLine($"(int)Color.Red = {redValue}");

        // Cast back
        Color restored = (Color)redValue;
        Console.WriteLine($"(Color){redValue} = {restored}\n");

        // Using enums in switch
        Console.WriteLine("--- Switch Expression ---");
        string colorDescription = myColor switch
        {
            Color.Red => "Color of fire",
            Color.Green => "Color of nature",
            Color.Blue => "Color of sky",
            _ => "Unknown color"
        };
        Console.WriteLine($"Description of {myColor}: {colorDescription}\n");
    }

    /// <summary>
    /// Demonstrates HTTP status enum with custom values.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunCustomValueEnumDemo()
    {
        Console.WriteLine("\n=== Custom Value Enum Demo ===\n");

        Console.WriteLine("--- HTTP Status Codes ---");
        HttpStatus status1 = HttpStatus.OK;
        HttpStatus status2 = HttpStatus.NotFound;

        Console.WriteLine($"{status1} = {(int)status1}");
        Console.WriteLine($"{status2} = {(int)status2}");

        // Casting from int
        Console.WriteLine("\n--- Casting from Int ---");
        int statusCode = 404;
        HttpStatus parsedStatus = (HttpStatus)statusCode;
        Console.WriteLine($"(HttpStatus){statusCode} = {parsedStatus}\n");

        // String conversion
        Console.WriteLine("--- String Conversion ---");
        string statusStr = HttpStatus.Created.ToString();
        Console.WriteLine($"HttpStatus.Created.ToString() = \"{statusStr}\"");

        if (Enum.TryParse("OK", out HttpStatus resultStatus))
        {
            Console.WriteLine($"Enum.TryParse(\"OK\") = {resultStatus} ({(int)resultStatus})");
        }

        if (!Enum.TryParse("Invalid", out HttpStatus _))
        {
            Console.WriteLine($"Enum.TryParse(\"Invalid\") = false\n");
        }
    }

    /// <summary>
    /// Demonstrates [Flags] attribute and bitwise operations.
    /// Time Complexity: All O(1) – CPU native bitwise operations
    /// Key insight: Permission flags are powers of 2 (1, 2, 4, 8)
    /// </summary>
    static void RunFlagsEnumDemo()
    {
        Console.WriteLine("\n=== [Flags] Enum Demo ===\n");

        Console.WriteLine("--- Individual Flags ---");
        Console.WriteLine($"Read = {(int)FilePermissions.Read} (0001)");
        Console.WriteLine($"Write = {(int)FilePermissions.Write} (0010)");
        Console.WriteLine($"Execute = {(int)FilePermissions.Execute} (0100)");
        Console.WriteLine($"Delete = {(int)FilePermissions.Delete} (1000)\n");

        // Combining flags with OR
        Console.WriteLine("--- Combining Flags (|) (O(1)) ---");
        FilePermissions userPerms = FilePermissions.Read | FilePermissions.Write;
        Console.WriteLine($"FilePermissions.Read | FilePermissions.Write = {userPerms}");
        Console.WriteLine($"Numeric value: {(int)userPerms} (0011 = 3)\n");

        // More combinations
        FilePermissions adminPerms = FilePermissions.Read | FilePermissions.Write | FilePermissions.Execute | FilePermissions.Delete;
        Console.WriteLine($"Admin (all flags): {adminPerms}");
        Console.WriteLine($"Numeric value: {(int)adminPerms} (1111 = 15)\n");

        // Checking flags with AND
        Console.WriteLine("--- Checking Flags (&) (O(1)) ---");
        Console.WriteLine($"userPerms = {userPerms} (numeric: {(int)userPerms})");
        Console.WriteLine($"(userPerms & Read) != 0: {(userPerms & FilePermissions.Read) != 0}  (has Read)");
        Console.WriteLine($"(userPerms & Write) != 0: {(userPerms & FilePermissions.Write) != 0}  (has Write)");
        Console.WriteLine($"(userPerms & Execute) != 0: {(userPerms & FilePermissions.Execute) != 0}  (has Execute)\n");

        // HasFlag convenience method
        Console.WriteLine("--- HasFlag() Convenience (O(1)) ---");
        Console.WriteLine($"userPerms.HasFlag(Read): {userPerms.HasFlag(FilePermissions.Read)}");
        Console.WriteLine($"userPerms.HasFlag(Delete): {userPerms.HasFlag(FilePermissions.Delete)}\n");

        // Adding a flag
        Console.WriteLine("--- Adding a Flag ---");
        userPerms = userPerms | FilePermissions.Execute;
        Console.WriteLine($"After adding Execute: {userPerms}");
        Console.WriteLine($"Numeric value: {(int)userPerms} (0111 = 7)");
        Console.WriteLine($"Now has Execute: {userPerms.HasFlag(FilePermissions.Execute)}\n");

        // Removing a flag with XOR
        Console.WriteLine("--- Removing a Flag (^) (O(1)) ---");
        userPerms = userPerms ^ FilePermissions.Write;
        Console.WriteLine($"After toggling Write off: {userPerms}");
        Console.WriteLine($"Numeric value: {(int)userPerms} (0101 = 5)");
        Console.WriteLine($"Now has Write: {userPerms.HasFlag(FilePermissions.Write)}\n");

        // Removing a flag with AND NOT
        Console.WriteLine("--- Removing a Flag (&~) (O(1)) ---");
        userPerms = userPerms & ~FilePermissions.Execute;
        Console.WriteLine($"After removing Execute: {userPerms}");
        Console.WriteLine($"Now has Execute: {userPerms.HasFlag(FilePermissions.Execute)}\n");
    }

    /// <summary>
    /// Demonstrates ValueTuple basics: creation, access, and assignment.
    /// Time Complexity: O(1) – stack allocation, no GC
    /// </summary>
    static void RunValueTupleBasicsDemo()
    {
        Console.WriteLine("\n=== ValueTuple Basics Demo ===\n");

        // Positional tuple
        Console.WriteLine("--- Positional Tuple ---");
        (int id, string name, double salary) employee1 = (1, "Alice", 75000.50);
        Console.WriteLine($"Tuple: ({employee1.id}, {employee1.name}, {employee1.salary})");
        Console.WriteLine($"Access by index: .id={employee1.id}, .name=\"{employee1.name}\", .salary={employee1.salary}\n");

        // Anonymous tuple
        Console.WriteLine("--- Anonymous Tuple ---");
        var employee2 = (2, "Bob", 80000.75);
        Console.WriteLine($"var tuple: {employee2}");
        Console.WriteLine($"Access: employee2.Item1={employee2.Item1}, employee2.Item2=\"{employee2.Item2}\"\n");

        // Mixed named
        Console.WriteLine("--- Named Elements ---");
        var employee3 = new { Id = 3, Name = "Charlie" };
        // Note: anonymous types use named properties, similar to named tuples
        var namedTuple = (Id: 3, Name: "Charlie", Salary: 85000.0);
        Console.WriteLine($"Named tuple: Id={namedTuple.Id}, Name={namedTuple.Name}, Salary={namedTuple.Salary}\n");

        // Tuple equality (by value)
        Console.WriteLine("--- Equality (by Value) ---");
        var t1 = (1, "Alice");
        var t2 = (1, "Alice");
        var t3 = (2, "Alice");
        Console.WriteLine($"(1, \"Alice\") == (1, \"Alice\"): {t1 == t2}  (value equality)");
        Console.WriteLine($"(1, \"Alice\") == (2, \"Alice\"): {t1 == t3}");
        Console.WriteLine($"Reference equality: {object.ReferenceEquals(t1, t2)} (not applicable for value types)\n");
    }

    /// <summary>
    /// Demonstrates tuple deconstruction: extracting values into variables.
    /// Time Complexity: O(1) – compile-time sugar, no runtime cost
    /// </summary>
    static void RunTupleDeconstructionDemo()
    {
        Console.WriteLine("\n=== Tuple Deconstruction Demo ===\n");

        var employee = (Id: 1, Name: "Diana", Age: 28);

        // Full deconstruction
        Console.WriteLine("--- Full Deconstruction ---");
        (int id, string name, int age) = employee;
        Console.WriteLine($"(int id, string name, int age) = employee");
        Console.WriteLine($"id={id}, name=\"{name}\", age={age}\n");

        // With var keyword
        Console.WriteLine("--- With var keyword ---");
        var (id2, name2, age2) = employee;
        Console.WriteLine($"var (id, name, age) = employee");
        Console.WriteLine($"id={id2}, name=\"{name2}\", age={age2}\n");

        // Ignoring values with _
        Console.WriteLine("--- Ignoring Values (discard) ---");
        var (empId, empName, _) = employee;
        Console.WriteLine($"var (empId, empName, _) = employee  (ignore age)");
        Console.WriteLine($"empId={empId}, empName=\"{empName}\"\n");

        (_, _, int empAge) = employee;
        Console.WriteLine($"(_, _, int empAge) = employee  (ignore id and name)");
        Console.WriteLine($"empAge={empAge}\n");

        // Deconstruction in method returns
        Console.WriteLine("--- Returning Multiple Values ---");
        var (success, value) = GetValueSafely(5);
        Console.WriteLine($"GetValueSafely(5) returned: success={success}, value={value}");

        (bool ok, int result) = GetValueSafely(-1);
        Console.WriteLine($"GetValueSafely(-1) returned: success={ok}, value={result}\n");
    }

    /// <summary>
    /// Demonstrates tuples in collections and LINQ scenarios.
    /// Time Complexity: O(n) iteration
    /// </summary>
    static void RunTuplesInCollectionsDemo()
    {
        Console.WriteLine("\n=== Tuples in Collections Demo ===\n");

        // Tuple list
        Console.WriteLine("--- List of Tuples ---");
        List<(string name, int score)> players = new()
        {
            ("Alice", 95),
            ("Bob", 87),
            ("Charlie", 92),
            ("Diana", 88)
        };

        Console.WriteLine("Players (name, score):");
        foreach ((string name, int score) in players)
        {
            Console.WriteLine($"  {name}: {score}");
        }
        Console.WriteLine();

        // Tuple in dictionary value
        Console.WriteLine("--- Dictionary with Tuple Values ---");
        Dictionary<int, (string name, string department)> employees = new()
        {
            { 1, ("Alice", "Engineering") },
            { 2, ("Bob", "Sales") },
            { 3, ("Charlie", "Engineering") }
        };

        foreach (var (empId, (empName, dept)) in employees)
        {
            Console.WriteLine($"  ID {empId}: {empName} ({dept})");
        }
        Console.WriteLine();

        // LINQ with tuples
        Console.WriteLine("--- LINQ Operations on Tuples ---");
        var highScorers = players.Where(p => p.score >= 90).Select(p => (p.name, p.score));
        Console.WriteLine("Players with score >= 90:");
        foreach ((string name, int score) in highScorers)
        {
            Console.WriteLine($"  {name}: {score}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates comparison and ordering of tuples.
    /// Time Complexity: O(k) where k = fields compared
    /// </summary>
    static void RunTupleComparisonDemo()
    {
        Console.WriteLine("\n=== Tuple Comparison Demo ===\n");

        var t1 = (1, "Alice");
        var t2 = (2, "Bob");
        var t3 = (1, "Zebra");

        Console.WriteLine($"t1 = {t1}");
        Console.WriteLine($"t2 = {t2}");
        Console.WriteLine($"t3 = {t3}\n");

        // Lexicographic ordering: compares first element, then second if equal
        Console.WriteLine("--- Lexicographic Comparison (O(k)) ---");
        bool t1Lt2 = t1.CompareTo(t2) < 0;
        bool t1Lt3 = t1.CompareTo(t3) < 0;
        bool t2Lt3 = t2.CompareTo(t3) < 0;

        Console.WriteLine($"t1.CompareTo(t2) < 0: {t1Lt2}  (1 < 2, first element dominates)");
        Console.WriteLine($"t1.CompareTo(t3) < 0: {t1Lt3}  (first equal: 1 = 1, so compare second: \"Alice\" < \"Zebra\")");
        Console.WriteLine($"t2.CompareTo(t3) < 0: {t2Lt3}  (2 > 1, so false)\n");

        // Sorting tuples
        Console.WriteLine("--- Sorting Tuples ---");
        var unsorted = new[] { t2, t1, t3 };
        Array.Sort(unsorted);
        Console.WriteLine("After Sort: ");
        foreach (var t in unsorted)
        {
            Console.WriteLine($"  {t}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates nested tuples for complex data structures.
    /// Time Complexity: O(1) for access
    /// </summary>
    static void RunNestedTuplesDemo()
    {
        Console.WriteLine("\n=== Nested Tuples Demo ===\n");

        // Nested tuple structure
        var person = (
            Id: 1,
            Name: "Eve",
            Contact: (Email: "eve@example.com", Phone: "555-9999"),
            Address: (City: "Seattle", State: "WA", Zip: "98101")
        );

        Console.WriteLine("--- Nested Tuple Structure ---");
        Console.WriteLine($"ID: {person.Id}");
        Console.WriteLine($"Name: {person.Name}");
        Console.WriteLine($"Email: {person.Contact.Email}");
        Console.WriteLine($"Phone: {person.Contact.Phone}");
        Console.WriteLine($"City: {person.Address.City}");
        Console.WriteLine($"State: {person.Address.State}\n");

        // Deconstruction of nested tuples
        Console.WriteLine("--- Nested Deconstruction ---");
        (int id, string name, (string email, string phone), (string city, _, string zip)) = person;
        Console.WriteLine($"Deconstructed nested tuple:");
        Console.WriteLine($"  id={id}, name=\"{name}\"");
        Console.WriteLine($"  email=\"{email}\", phone=\"{phone}\"");
        Console.WriteLine($"  city=\"{city}\", zip=\"{zip}\"\n");
    }

    /// <summary>
    /// Demonstrates using tuples with custom comparers and sorting.
    /// Time Complexity: O(n log n) for sort
    /// </summary>
    static void RunTupleSortingAndGroupingDemo()
    {
        Console.WriteLine("\n=== Tuple Sorting & Grouping Demo ===\n");

        var scores = new[]
        {
            (Name: "Alice", Score: 95, Subject: "Math"),
            (Name: "Bob", Score: 87, Subject: "Math"),
            (Name: "Charlie", Score: 92, Subject: "Science"),
            (Name: "Diana", Score: 88, Subject: "Science")
        };

        Console.WriteLine("--- Sort by Score (Ascending) ---");
        var sorted = scores.OrderBy(s => s.Score).ToArray();
        foreach (var (name, score, subject) in sorted)
        {
            Console.WriteLine($"  {name}: {score} ({subject})");
        }
        Console.WriteLine();

        Console.WriteLine("--- Sort by Subject, Then Score (Descending) ---");
        var grouped = scores.OrderBy(s => s.Subject).ThenByDescending(s => s.Score).ToArray();
        foreach (var (name, score, subject) in grouped)
        {
            Console.WriteLine($"  {name}: {score} ({subject})");
        }
        Console.WriteLine();

        Console.WriteLine("--- Group by Subject ---");
        var bySubject = scores.GroupBy(s => s.Subject);
        foreach (var group in bySubject)
        {
            Console.WriteLine($"  {group.Key}:");
            foreach (var (name, score, _) in group)
            {
                Console.WriteLine($"    {name}: {score}");
            }
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates ProcessStatus enum with byte underlying type.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunEnumWithCustomTypeDemo()
    {
        Console.WriteLine("\n=== Enum with Custom Type (byte) Demo ===\n");

        Console.WriteLine("--- ProcessStatus Enum (byte type) ---");
        ProcessStatus status = ProcessStatus.Running;

        Console.WriteLine($"Status: {status}");
        Console.WriteLine($"Underlying type: {Enum.GetUnderlyingType(typeof(ProcessStatus)).Name}");
        Console.WriteLine($"Numeric value: {(byte)status}\n");

        // All values
        Console.WriteLine("All ProcessStatus values:");
        foreach (ProcessStatus s in Enum.GetValues(typeof(ProcessStatus)))
        {
            byte value = (byte)s;
            Console.WriteLine($"  {s} = {value}");
        }
        Console.WriteLine();

        // State machine
        Console.WriteLine("--- State Transitions ---");
        status = ProcessStatus.Pending;
        Console.WriteLine($"Initial: {status}");

        status = ProcessStatus.Running;
        Console.WriteLine($"After start: {status}");

        status = ProcessStatus.Completed;
        Console.WriteLine($"After completion: {status}\n");
    }

    /// <summary>
    /// Demonstrates practical permission checking system using [Flags].
    /// Time Complexity: O(1) per operation
    /// </summary>
    static void RunPermissionSystemDemo()
    {
        Console.WriteLine("\n=== Permission System Demo ===\n");

        // Define roles with permissions
        FilePermissions guestPerms = FilePermissions.Read;
        FilePermissions memberPerms = FilePermissions.Read | FilePermissions.Write;
        FilePermissions adminPerms = FilePermissions.Read | FilePermissions.Write | FilePermissions.Execute | FilePermissions.Delete;

        Console.WriteLine("--- User Roles and Permissions ---");
        Console.WriteLine($"Guest: {guestPerms} (can {string.Join(", ", GetPermissionNames(guestPerms))})");
        Console.WriteLine($"Member: {memberPerms} (can {string.Join(", ", GetPermissionNames(memberPerms))})");
        Console.WriteLine($"Admin: {adminPerms} (can {string.Join(", ", GetPermissionNames(adminPerms))}\n)");

        // Check permissions
        Console.WriteLine("--- Permission Checks ---");
        CheckPermission(guestPerms, "read file");
        CheckPermission(guestPerms, "write file");
        CheckPermission(memberPerms, "write file");
        CheckPermission(adminPerms, "delete file");
        Console.WriteLine();
    }

    // ============ Helper Methods ============

    static (bool success, int value) GetValueSafely(int input)
    {
        if (input >= 0)
            return (true, input * 2);
        else
            return (false, -1);
    }

    static List<string> GetPermissionNames(FilePermissions perms)
    {
        List<string> names = new();
        if (perms.HasFlag(FilePermissions.Read)) names.Add("read");
        if (perms.HasFlag(FilePermissions.Write)) names.Add("write");
        if (perms.HasFlag(FilePermissions.Execute)) names.Add("execute");
        if (perms.HasFlag(FilePermissions.Delete)) names.Add("delete");
        return names.Count > 0 ? names : new() { "nothing" };
    }

    static void CheckPermission(FilePermissions userPerms, string action)
    {
        bool allowed = action switch
        {
            "read file" => userPerms.HasFlag(FilePermissions.Read),
            "write file" => userPerms.HasFlag(FilePermissions.Write),
            "execute file" => userPerms.HasFlag(FilePermissions.Execute),
            "delete file" => userPerms.HasFlag(FilePermissions.Delete),
            _ => false
        };

        Console.WriteLine($"  {(allowed ? "✓" : "✗")} {action}");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Project 05: Enums & Tuples                        ║");
        Console.WriteLine("║    [Flags], ValueTuple, Deconstruction               ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunBasicEnumDemo();
        // RunCustomValueEnumDemo();
        // RunFlagsEnumDemo();
        // RunValueTupleBasicsDemo();
        // RunTupleDeconstructionDemo();
        // RunTuplesInCollectionsDemo();
        // RunTupleComparisonDemo();
        // RunNestedTuplesDemo();
        // RunTupleSortingAndGroupingDemo();
        // RunEnumWithCustomTypeDemo();
        // RunPermissionSystemDemo();

        // Run all demonstrations
        RunBasicEnumDemo();
        RunCustomValueEnumDemo();
        RunFlagsEnumDemo();
        RunValueTupleBasicsDemo();
        RunTupleDeconstructionDemo();
        RunTuplesInCollectionsDemo();
        RunTupleComparisonDemo();
        RunNestedTuplesDemo();
        RunTupleSortingAndGroupingDemo();
        RunEnumWithCustomTypeDemo();
        RunPermissionSystemDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 05 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
