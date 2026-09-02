internal class Program
{
    /// <summary>
    /// Demonstrates relational and logical operators.
    /// Time Complexity: O(1) for relational/logical ops on primitives
    /// </summary>
    static void RunRelationalAndLogicalDemo()
    {
        Console.WriteLine("\n=== Relational & Logical Operators Demo ===\n");

        int x = 5, y = 10, z = 5;

        // Relational Operators
        Console.WriteLine("--- Relational Operators ---");
        Console.WriteLine($"x = {x}, y = {y}, z = {z}");
        Console.WriteLine($"x == z: {x == z}    (equality)");
        Console.WriteLine($"x != y: {x != y}    (not equal)");
        Console.WriteLine($"x < y: {x < y}     (less than)");
        Console.WriteLine($"x > y: {x > y}     (greater than)");
        Console.WriteLine($"x <= y: {x <= y}   (less or equal)");
        Console.WriteLine($"x >= z: {x >= z}   (greater or equal)\n");

        // Logical Operators
        Console.WriteLine("--- Logical Operators ---");
        bool a = true, b = false;
        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"a && b: {a && b}   (AND - true only if both true)");
        Console.WriteLine($"a || b: {a || b}   (OR - true if at least one true)");
        Console.WriteLine($"!a: {!a}           (NOT - inverts value)");
        Console.WriteLine($"!b: {!b}\n");

        // Complex logical expressions
        Console.WriteLine("--- Complex Logical Expressions ---");
        int age = 25;
        bool isStudent = false;
        bool isWorking = true;

        bool canVote = age >= 18;
        bool livesFree = !isStudent || (isStudent && isWorking);

        Console.WriteLine($"age = {age}, isStudent = {isStudent}, isWorking = {isWorking}");
        Console.WriteLine($"canVote (age >= 18): {canVote}");
        Console.WriteLine($"livesFree (!student OR (student AND working)): {livesFree}\n");
    }

    /// <summary>
    /// Demonstrates short-circuit evaluation in && and ||.
    /// CRITICAL: Second operand is NOT evaluated if not needed.
    /// Time Complexity: O(1) left operand; O(1-n) right (depends on evaluation)
    /// </summary>
    static void RunShortCircuitEvaluationDemo()
    {
        Console.WriteLine("\n=== Short-Circuit Evaluation Demo ===\n");

        int evaluationCount = 0;

        // AND Short-Circuit: false && anything = false (right side not evaluated)
        Console.WriteLine("--- AND Short-Circuiting (&&) ---");
        evaluationCount = 0;
        bool result1 = false && ExpensiveExpression(ref evaluationCount);
        Console.WriteLine($"false && ExpensiveExpression(): evaluationCount = {evaluationCount}");
        Console.WriteLine("Explanation: Left is false, so right is SKIPPED. Result is false.\n");

        // AND No Short-Circuit: true && anything requires evaluating right
        evaluationCount = 0;
        bool result2 = true && ExpensiveExpression(ref evaluationCount);
        Console.WriteLine($"true && ExpensiveExpression(): evaluationCount = {evaluationCount}");
        Console.WriteLine("Explanation: Left is true, so right MUST be evaluated.\n");

        // OR Short-Circuit: true || anything = true (right side not evaluated)
        Console.WriteLine("--- OR Short-Circuiting (||) ---");
        evaluationCount = 0;
        bool result3 = true || ExpensiveExpression(ref evaluationCount);
        Console.WriteLine($"true || ExpensiveExpression(): evaluationCount = {evaluationCount}");
        Console.WriteLine("Explanation: Left is true, so right is SKIPPED. Result is true.\n");

        // OR No Short-Circuit: false || anything requires evaluating right
        evaluationCount = 0;
        bool result4 = false || ExpensiveExpression(ref evaluationCount);
        Console.WriteLine($"false || ExpensiveExpression(): evaluationCount = {evaluationCount}");
        Console.WriteLine("Explanation: Left is false, so right MUST be evaluated.\n");

        // Real-world example: Null safety
        Console.WriteLine("--- Practical Short-Circuit Example ---");
        Person? person = null;
        // Good: null check is fast (O(1)), ToString() skipped if null
        bool hasJohn = person != null && person.Name.Contains("John");
        Console.WriteLine($"person is null, 'person != null && person.Name.Contains(\"John\")' = {hasJohn}");
        Console.WriteLine("Explanation: person != null is false, so person.Name access is SKIPPED (no NullRefException).\n");
    }

    /// <summary>
    /// Demonstrates traditional switch statement.
    /// Time Complexity: O(1) average; O(n) worst case
    /// </summary>
    static void RunTraditionalSwitchDemo()
    {
        Console.WriteLine("\n=== Traditional Switch Statement Demo ===\n");

        string day = "Friday";

        Console.WriteLine($"day = \"{day}\"");
        switch (day)
        {
            case "Monday":
                Console.WriteLine("Start of the work week.");
                break;
            case "Wednesday":
                Console.WriteLine("Midweek push!");
                break;
            case "Friday":
                Console.WriteLine("Almost the weekend!");
                break;
            case "Saturday":
            case "Sunday":
                Console.WriteLine("Weekend time!");
                break;
            default:
                Console.WriteLine("Regular day.");
                break;
        }
        Console.WriteLine("Explanation: Traditional switch; must include 'break' to avoid fall-through.\n");
    }

    /// <summary>
    /// Demonstrates modern switch expression (C# 8.0+).
    /// Time Complexity: O(1) average; O(n) worst case
    /// More concise and expression-based than traditional switch.
    /// </summary>
    static void RunSwitchExpressionDemo()
    {
        Console.WriteLine("\n=== Modern Switch Expression Demo ===\n");

        string day = "Friday";
        Console.WriteLine($"day = \"{day}\"");

        // Simple switch expression
        string message = day switch
        {
            "Monday" => "Start of the work week.",
            "Wednesday" => "Midweek push!",
            "Friday" => "Almost the weekend!",
            "Saturday" or "Sunday" => "Weekend time!",
            _ => "Regular day."
        };
        Console.WriteLine(message);
        Console.WriteLine("Explanation: Switch expression is concise; 'or' for multiple matches; '_' is default.\n");

        // Switch expression with when clause (relational patterns)
        int dayOfWeek = 5;
        Console.WriteLine($"dayOfWeek = {dayOfWeek}");
        string dayName = dayOfWeek switch
        {
            1 => "Monday",
            2 => "Tuesday",
            3 => "Wednesday",
            4 => "Thursday",
            5 => "Friday",
            >= 6 and <= 7 => "Weekend",
            _ => "Invalid"
        };
        Console.WriteLine($"Day name: {dayName}");
        Console.WriteLine("Explanation: Use 'and'/'or' for complex conditions; 'when' clause also supported.\n");
    }

    /// <summary>
    /// Demonstrates pattern matching with type patterns, property patterns, and relational patterns.
    /// Time Complexity: O(1) for single pattern; O(n) for complex chains
    /// </summary>
    static void RunPatternMatchingDemo()
    {
        Console.WriteLine("\n=== Pattern Matching Demo ===\n");

        object obj1 = "Hello";
        object obj2 = 42;
        object obj3 = new Person { Name = "Alice", Age = 25 };
        object obj4 = null!;

        Console.WriteLine("--- Type Patterns ---");
        string Describe(object obj) => obj switch
        {
            string str => $"String: {str} (length={str.Length})",
            int num => $"Integer: {num}",
            Person p => $"Person: {p.Name}, Age {p.Age}",
            _ => "Unknown type"
        };

        Console.WriteLine(Describe(obj1));
        Console.WriteLine(Describe(obj2));
        Console.WriteLine(Describe(obj3));
        Console.WriteLine();

        // Property patterns
        Console.WriteLine("--- Property Patterns ---");
        string ClassifyPerson(Person p) => p switch
        {
            { Age: >= 18 } => "Adult",
            { Age: >= 13 and < 18 } => "Teen",
            { Age: < 13 } => "Child",
            _ => "Unknown"
        };

        var person1 = new Person { Name = "Bob", Age = 30 };
        var person2 = new Person { Name = "Charlie", Age = 15 };
        var person3 = new Person { Name = "Diana", Age = 8 };

        Console.WriteLine($"{person1.Name} is {ClassifyPerson(person1)}");
        Console.WriteLine($"{person2.Name} is {ClassifyPerson(person2)}");
        Console.WriteLine($"{person3.Name} is {ClassifyPerson(person3)}");
        Console.WriteLine();

        // Relational patterns with nested logic
        Console.WriteLine("--- Relational Patterns ---");
        string EvaluateScore(int score) => score switch
        {
            >= 90 => "A (Excellent)",
            >= 80 => "B (Good)",
            >= 70 => "C (Satisfactory)",
            >= 60 => "D (Passing)",
            < 60 => "F (Failing)"
        };

        Console.WriteLine($"Score 95: {EvaluateScore(95)}");
        Console.WriteLine($"Score 75: {EvaluateScore(75)}");
        Console.WriteLine($"Score 55: {EvaluateScore(55)}\n");
    }

    /// <summary>
    /// Demonstrates loops: for, while, do-while, and foreach.
    /// Time Complexity: O(n) where n = iterations
    /// </summary>
    static void RunLoopsDemo()
    {
        Console.WriteLine("\n=== Loops Demo ===\n");

        // For loop
        Console.WriteLine("--- For Loop ---");
        Console.WriteLine("for (int i = 0; i < 5; i++) Console.WriteLine(i);");
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"{i} ");
        }
        Console.WriteLine("\n");

        // While loop
        Console.WriteLine("--- While Loop ---");
        int count = 0;
        Console.Write("while (count < 3): ");
        while (count < 3)
        {
            Console.Write($"{count} ");
            count++;
        }
        Console.WriteLine("\n");

        // Do-While loop (always executes at least once)
        Console.WriteLine("--- Do-While Loop ---");
        int x = 0;
        Console.Write("do-while (x < 3): ");
        do
        {
            Console.Write($"{x} ");
            x++;
        } while (x < 3);
        Console.WriteLine("\n");

        // Foreach loop
        Console.WriteLine("--- Foreach Loop ---");
        int[] numbers = { 10, 20, 30, 40 };
        Console.Write("foreach (int n in { 10, 20, 30, 40 }): ");
        foreach (int n in numbers)
        {
            Console.Write($"{n} ");
        }
        Console.WriteLine("\n");

        // Loop control: break and continue
        Console.WriteLine("--- Loop Control (break & continue) ---");
        Console.Write("Loop with continue (skip 2) and break at 4): ");
        for (int i = 0; i < 6; i++)
        {
            if (i == 2) continue;  // Skip
            if (i == 4) break;     // Exit
            Console.Write($"{i} ");
        }
        Console.WriteLine("\n");
    }

    /// <summary>
    /// Demonstrates bitwise operators: AND, OR, XOR, NOT, shifts.
    /// Time Complexity: O(1) – all CPU native operations
    /// </summary>
    static void RunBitwiseOperatorsDemo()
    {
        Console.WriteLine("\n=== Bitwise Operators Demo ===\n");

        int a = 5;   // 0101
        int b = 3;   // 0011

        Console.WriteLine($"a = {a} (binary: {Convert.ToString(a, 2).PadLeft(4, '0')})");
        Console.WriteLine($"b = {b} (binary: {Convert.ToString(b, 2).PadLeft(4, '0')})\n");

        // Bitwise AND
        int andResult = a & b;
        Console.WriteLine($"a & b = {andResult} (binary: {Convert.ToString(andResult, 2).PadLeft(4, '0')})");
        Console.WriteLine("Explanation: AND sets bit to 1 only if both have 1 at that position.\n");

        // Bitwise OR
        int orResult = a | b;
        Console.WriteLine($"a | b = {orResult} (binary: {Convert.ToString(orResult, 2).PadLeft(4, '0')})");
        Console.WriteLine("Explanation: OR sets bit to 1 if either has 1 at that position.\n");

        // Bitwise XOR
        int xorResult = a ^ b;
        Console.WriteLine($"a ^ b = {xorResult} (binary: {Convert.ToString(xorResult, 2).PadLeft(4, '0')})");
        Console.WriteLine("Explanation: XOR sets bit to 1 if bits differ.\n");

        // Bitwise NOT
        int notResult = ~a;
        Console.WriteLine($"~a = {notResult} (2's complement on int)");
        Console.WriteLine("Explanation: NOT inverts all bits (2's complement for signed integers).\n");

        // Left Shift (multiply by 2^n)
        int leftShift = a << 2;
        Console.WriteLine($"a << 2 = {leftShift} (5 * 2^2 = 5 * 4 = 20)");
        Console.WriteLine("Explanation: Left shift multiplies by 2^n.\n");

        // Right Shift (divide by 2^n, with truncation)
        int rightShift = a >> 1;
        Console.WriteLine($"a >> 1 = {rightShift} (5 / 2 = 2 with truncation)");
        Console.WriteLine("Explanation: Right shift divides by 2^n (truncates).\n");
    }

    /// <summary>
    /// Demonstrates nullable conditional (?.), null-coalescing (??), and null checks.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunNullSafetyOperatorsDemo()
    {
        Console.WriteLine("\n=== Null-Safety Operators Demo ===\n");

        Person? person = new Person { Name = "Eve", Age = 28 };
        Person? nullPerson = null;

        // Nullable conditional (?.)
        Console.WriteLine("--- Nullable Conditional (?.) ---");
        string? name1 = person?.Name;
        Console.WriteLine($"person?.Name = {name1}");

        string? name2 = nullPerson?.Name;
        Console.WriteLine($"nullPerson?.Name = {name2 ?? "null"}");
        Console.WriteLine("Explanation: ?. safely accesses member; returns null if object is null.\n");

        // Null-coalescing (??)
        Console.WriteLine("--- Null-Coalescing (??) ---");
        string displayName1 = person?.Name ?? "Unknown";
        Console.WriteLine($"person?.Name ?? \"Unknown\" = {displayName1}");

        string displayName2 = nullPerson?.Name ?? "Unknown";
        Console.WriteLine($"nullPerson?.Name ?? \"Unknown\" = {displayName2}");
        Console.WriteLine("Explanation: ?? provides default value if left side is null.\n");

        // Null-coalescing assignment (??=)
        Console.WriteLine("--- Null-Coalescing Assignment (??=) ---");
        string? nickname = null;
        nickname ??= "NewNickname";
        Console.WriteLine($"nickname ??= \"NewNickname\": nickname = {nickname}");

        nickname ??= "AnotherNickname";
        Console.WriteLine($"Second ??= (nickname already has value): nickname = {nickname}");
        Console.WriteLine("Explanation: ??= only assigns if variable is null.\n");
    }

    // ============ Helper Methods & Classes ============

    /// <summary>
    /// Expensive method for demonstrating short-circuit evaluation.
    /// Time Complexity: O(1)
    /// </summary>
    static bool ExpensiveExpression(ref int callCount)
    {
        callCount++;
        return true;
    }

    class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public override string ToString() => $"{Name} ({Age})";
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Project 02: Operators & Control Flow              ║");
        Console.WriteLine("║    Relational, Logical, Pattern Matching, Loops     ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunRelationalAndLogicalDemo();
        // RunShortCircuitEvaluationDemo();
        // RunTraditionalSwitchDemo();
        // RunSwitchExpressionDemo();
        // RunPatternMatchingDemo();
        // RunLoopsDemo();
        // RunBitwiseOperatorsDemo();
        // RunNullSafetyOperatorsDemo();

        // Run all demonstrations
        RunRelationalAndLogicalDemo();
        RunShortCircuitEvaluationDemo();
        RunTraditionalSwitchDemo();
        RunSwitchExpressionDemo();
        RunPatternMatchingDemo();
        RunLoopsDemo();
        RunBitwiseOperatorsDemo();
        RunNullSafetyOperatorsDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 02 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
