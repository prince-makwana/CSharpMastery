using System.Text;
using System.Diagnostics;

internal class Program
{
    /// <summary>
    /// Demonstrates immutability of strings in C#.
    /// Core insight: Any "modification" creates a new string; originals are unchanged.
    /// Time Complexity: O(1) assignment; O(n) for substring creation
    /// </summary>
    static void RunStringImmutabilityDemo()
    {
        Console.WriteLine("\n=== String Immutability Demo ===\n");

        string original = "Hello";
        Console.WriteLine($"original = \"{original}\"");

        // "Modify" by concatenation
        string modified = original + " World";
        Console.WriteLine($"modified = original + \" World\" = \"{modified}\"");
        Console.WriteLine($"original = \"{original}\"  (unchanged!)");
        Console.WriteLine("Explanation: Concatenation creates NEW string; original untouched.\n");

        // Reference equality
        string a = "Hello";
        string b = "Hello";
        string c = a;
        string d = a + "";  // Create "new" string (but might be interned)

        Console.WriteLine("--- Reference vs Value Equality ---");
        Console.WriteLine($"a.Equals(b): {a.Equals(b)}  (value equality → true)");
        Console.WriteLine($"object.ReferenceEquals(a, b): {object.ReferenceEquals(a, b)}  (string interning)");
        Console.WriteLine($"object.ReferenceEquals(a, c): {object.ReferenceEquals(a, c)}  (same reference)");
        Console.WriteLine("Explanation: String literals are interned; use .Equals() for value comparison.\n");
    }

    /// <summary>
    /// Demonstrates common string methods and their operations.
    /// Time Complexity: See inline comments
    /// </summary>
    static void RunStringMethodsDemo()
    {
        Console.WriteLine("\n=== String Methods Demo ===\n");

        string text = "Hello World";

        // Length – O(1)
        Console.WriteLine($"text = \"{text}\"");
        Console.WriteLine($"text.Length = {text.Length}  (O(1))\n");

        // IndexOf – O(n)
        Console.WriteLine("--- Search Methods (O(n)) ---");
        int idx1 = text.IndexOf('o');
        Console.WriteLine($"IndexOf('o') = {idx1}  (first occurrence)");

        int idx2 = text.LastIndexOf('o');
        Console.WriteLine($"LastIndexOf('o') = {idx2}  (last occurrence)");

        bool contains = text.Contains("World");
        Console.WriteLine($"Contains(\"World\") = {contains}\n");

        // StartsWith / EndsWith – O(m) where m = pattern length
        Console.WriteLine("--- Prefix/Suffix Methods (O(m)) ---");
        bool startsWith = text.StartsWith("Hello");
        Console.WriteLine($"StartsWith(\"Hello\") = {startsWith}");

        bool endsWith = text.EndsWith("World");
        Console.WriteLine($"EndsWith(\"World\") = {endsWith}\n");

        // Substring – O(m) where m = new length
        Console.WriteLine("--- Extraction Methods ---");
        string sub1 = text.Substring(0, 5);
        Console.WriteLine($"Substring(0, 5) = \"{sub1}\"  (O(5))");

        string sub2 = text.Substring(6);
        Console.WriteLine($"Substring(6) = \"{sub2}\"  (O(5))\n");

        // Replace – O(n)
        Console.WriteLine("--- Transformation Methods (O(n)) ---");
        string replaced = text.Replace("World", "C#");
        Console.WriteLine($"Replace(\"World\", \"C#\") = \"{replaced}\"  (O(n))");

        string upper = text.ToUpper();
        Console.WriteLine($"ToUpper() = \"{upper}\"  (O(n))");

        string lower = text.ToLower();
        Console.WriteLine($"ToLower() = \"{lower}\"  (O(n))\n");

        // Trim – O(n)
        Console.WriteLine("--- Whitespace Methods (O(n)) ---");
        string withSpaces = "  Hello  ";
        string trimmed = withSpaces.Trim();
        Console.WriteLine($"Trim() \"{withSpaces}\" → \"{trimmed}\"");

        string trimStart = withSpaces.TrimStart();
        Console.WriteLine($"TrimStart() \"{withSpaces}\" → \"{trimStart}\"");

        string trimEnd = withSpaces.TrimEnd();
        Console.WriteLine($"TrimEnd() \"{withSpaces}\" → \"{trimEnd}\"\n");

        // Split – O(n)
        Console.WriteLine("--- Split Method (O(n)) ---");
        string csv = "apple,banana,orange";
        string[] parts = csv.Split(',');
        Console.WriteLine($"Split(',') of \"{csv}\" →");
        foreach (string part in parts)
        {
            Console.WriteLine($"  \"{part}\"");
        }
        Console.WriteLine();

        // String.Join – O(n)
        Console.WriteLine("--- String.Join (O(n)) ---");
        string[] items = { "one", "two", "three" };
        string joined = String.Join(" - ", items);
        Console.WriteLine($"Join(\" - \", {{{String.Join(", ", items.Select(x => $"\"{x}\""))}}})")
               ;
        Console.WriteLine($"Result: \"{joined}\"\n");
    }

    /// <summary>
    /// Demonstrates string comparison methods.
    /// Time Complexity: O(m) where m = min string length
    /// </summary>
    static void RunStringComparisonDemo()
    {
        Console.WriteLine("\n=== String Comparison Demo ===\n");

        string s1 = "Apple";
        string s2 = "Apple";
        string s3 = "Banana";

        Console.WriteLine($"s1 = \"{s1}\", s2 = \"{s2}\", s3 = \"{s3}\"\n");

        // Equals – O(m)
        Console.WriteLine("--- Equals Method (O(m)) ---");
        bool eq1 = s1.Equals(s2);
        Console.WriteLine($"s1.Equals(s2) = {eq1}");

        bool eq2 = s1.Equals(s3);
        Console.WriteLine($"s1.Equals(s3) = {eq2}");

        // Case-insensitive comparison
        bool caseInsensitive = s1.Equals("apple", StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"s1.Equals(\"apple\", OrdinalIgnoreCase) = {caseInsensitive}\n");

        // CompareTo – O(m)
        Console.WriteLine("--- CompareTo Method (O(m)) ---");
        int cmp1 = s1.CompareTo(s2);
        Console.WriteLine($"s1.CompareTo(s2) = {cmp1}  (equal → 0)");

        int cmp2 = s1.CompareTo(s3);
        Console.WriteLine($"s1.CompareTo(s3) = {cmp2}  (\"Apple\" < \"Banana\" → -1)");

        int cmp3 = s3.CompareTo(s1);
        Console.WriteLine($"s3.CompareTo(s1) = {cmp3}  (\"Banana\" > \"Apple\" → 1)\n");
    }

    /// <summary>
    /// Demonstrates string ranges (C# 8.0+) for extracting substrings.
    /// Time Complexity: O(m) where m = substring length
    /// </summary>
    static void RunStringRangesDemo()
    {
        Console.WriteLine("\n=== String Ranges Demo (C# 8.0+) ===\n");

        string text = "Hello";

        Console.WriteLine($"text = \"{text}\" (indices: 0='H', 1='e', 2='l', 3='l', 4='o')\n");

        // Range syntax
        string range1 = text[0..3];
        Console.WriteLine($"text[0..3] = \"{range1}\"  (indices 0, 1, 2)");

        string range2 = text[2..];
        Console.WriteLine($"text[2..] = \"{range2}\"  (from index 2 to end)");

        string range3 = text[..3];
        Console.WriteLine($"text[..3] = \"{range3}\"  (from start to index 2)");

        // Negative indices (from end)
        string range4 = text[^2..];
        Console.WriteLine($"text[^2..] = \"{range4}\"  (last 2 characters)");

        string range5 = text[..^1];
        Console.WriteLine($"text[..^1] = \"{range5}\"  (all except last)\n");

        Console.WriteLine("Explanation: Ranges create new strings (O(m)). ^ refers to end indices.\n");
    }

    /// <summary>
    /// Demonstrates string concatenation pitfall: O(n²) complexity.
    /// Time Complexity: O(n²) where n = number of iterations
    /// </summary>
    static void RunStringConcatenationPitfallDemo()
    {
        Console.WriteLine("\n=== String Concatenation Pitfall Demo ===\n");

        int iterations = 1000;

        // Bad: String concatenation in loop – O(n²)
        Console.WriteLine($"--- Concatenating {iterations} characters with += ---");
        var stopwatch1 = Stopwatch.StartNew();
        string result = "";
        for (int i = 0; i < iterations; i++)
        {
            result += i.ToString();
        }
        stopwatch1.Stop();
        Console.WriteLine($"Time with +=: {stopwatch1.ElapsedMilliseconds}ms");
        Console.WriteLine($"Final length: {result.Length}");
        Console.WriteLine("Explanation: += creates {1 + 2 + 3 + ... + n} = O(n²) new strings.\n");

        // Good: StringBuilder – O(n)
        Console.WriteLine($"--- Using StringBuilder with Append ---");
        var stopwatch2 = Stopwatch.StartNew();
        var sb = new StringBuilder();
        for (int i = 0; i < iterations; i++)
        {
            sb.Append(i.ToString());
        }
        string resultFromSB = sb.ToString();
        stopwatch2.Stop();
        Console.WriteLine($"Time with StringBuilder: {stopwatch2.ElapsedMilliseconds}ms");
        Console.WriteLine($"Final length: {resultFromSB.Length}");
        Console.WriteLine("Explanation: StringBuilder appends to buffer in O(1) amortized time.\n");

        Console.WriteLine($"Performance ratio: {stopwatch1.ElapsedMilliseconds / (double)stopwatch2.ElapsedMilliseconds:F1}x faster with StringBuilder\n");
    }

    /// <summary>
    /// Demonstrates StringBuilder methods and operations.
    /// Time Complexity: See inline comments
    /// </summary>
    static void RunStringBuilderMethodsDemo()
    {
        Console.WriteLine("\n=== StringBuilder Methods Demo ===\n");

        var sb = new StringBuilder();

        // Append – O(m) amortized, m = text length
        Console.WriteLine("--- Append Method ---");
        sb.Append("Hello");
        Console.WriteLine($"After Append(\"Hello\"): \"{sb}\"");
        sb.Append(" ");
        sb.Append("World");
        Console.WriteLine($"After Append(\" \") and Append(\"World\"): \"{sb}\"");
        Console.WriteLine($"Length: {sb.Length}, Capacity: {sb.Capacity}\n");

        // AppendLine – O(m)
        Console.WriteLine("--- AppendLine Method ---");
        sb.AppendLine();
        sb.AppendLine("This is a new line.");
        Console.WriteLine($"After AppendLine(): \"{sb}\"");
        Console.WriteLine($"Length: {sb.Length}\n");

        // Insert – O(n) where n = chars after insertion point
        Console.WriteLine("--- Insert Method (O(n)) ---");
        var sb2 = new StringBuilder("Hello World");
        sb2.Insert(5, " Beautiful");
        Console.WriteLine($"Insert(5, \" Beautiful\") → \"{sb2}\"\n");

        // Remove – O(n)
        Console.WriteLine("--- Remove Method (O(n)) ---");
        var sb3 = new StringBuilder("Hello World");
        sb3.Remove(5, 6);  // Remove " World"
        Console.WriteLine($"Remove(5, 6) → \"{sb3}\"\n");

        // Replace – O(n)
        Console.WriteLine("--- Replace Method (O(n)) ---");
        var sb4 = new StringBuilder("foo bar foo");
        sb4.Replace("foo", "baz");
        Console.WriteLine($"Replace(\"foo\", \"baz\") → \"{sb4}\"\n");

        // Clear – O(1)
        Console.WriteLine("--- Clear Method (O(1)) ---");
        var sb5 = new StringBuilder("Some text");
        Console.WriteLine($"Before Clear: \"{sb5}\" (Length={sb5.Length})");
        sb5.Clear();
        Console.WriteLine($"After Clear: \"{sb5}\" (Length={sb5.Length})\n");

        // Pre-allocating capacity
        Console.WriteLine("--- Pre-allocating Capacity ---");
        var sbNoPrealloc = new StringBuilder();
        Console.WriteLine($"Default capacity: {sbNoPrealloc.Capacity}");

        var sbPrealloc = new StringBuilder(50);
        Console.WriteLine($"Pre-allocated (50): {sbPrealloc.Capacity}");
        Console.WriteLine("Explanation: Pre-allocation avoids resizing during appends.\n");
    }

    /// <summary>
    /// Demonstrates string interpolation (C# 6.0+).
    /// Time Complexity: O(n) where n = formatted result length
    /// </summary>
    static void RunStringInterpolationDemo()
    {
        Console.WriteLine("\n=== String Interpolation Demo ===\n");

        string name = "Alice";
        int age = 25;
        double salary = 75000.50;

        // String interpolation – modern C# (C# 6.0+)
        Console.WriteLine("--- String Interpolation ($\"...\") ---");
        string message = $"Name: {name}, Age: {age}";
        Console.WriteLine(message);

        // With formatting
        Console.WriteLine("\n--- With Custom Formatting ---");
        string formatted = $"Salary: {salary:C}";  // Currency format
        Console.WriteLine(formatted);

        string padded = $"Age: {age:D3}";  // Decimal, 3 digits
        Console.WriteLine(padded);

        // Expression evaluation
        Console.WriteLine("\n--- Expression Evaluation ---");
        string calculated = $"Next year: {age + 1}, Total: {age * 5}";
        Console.WriteLine(calculated);

        // Compared to String.Format (older style)
        Console.WriteLine("\n--- String.Format (Pre-C# 6.0) ---");
        string oldStyle = String.Format("Name: {0}, Age: {1}", name, age);
        Console.WriteLine(oldStyle);
        Console.WriteLine("Explanation: Interpolation is syntactic sugar for String.Format().\n");
    }

    /// <summary>
    /// Demonstrates escape sequences and special string literals.
    /// Time Complexity: O(1) for literal parsing
    /// </summary>
    static void RunEscapeSequencesDemo()
    {
        Console.WriteLine("\n=== Escape Sequences Demo ===\n");

        // Standard escape sequences
        Console.WriteLine("--- Standard Escape Sequences ---");
        string newLine = "Line1\nLine2";
        Console.WriteLine($"Newline (\\n): {newLine}\n");

        string tabbed = "Col1\tCol2\tCol3";
        Console.WriteLine($"Tab (\\t): {tabbed}\n");

        string quoted = "He said \"Hello!\"";
        Console.WriteLine($"Quote (\\\"):{quoted}\n");

        string backslash = "C:\\Users\\Name\\File.txt";
        Console.WriteLine($"Backslash (\\\\): {backslash}\n");

        // Verbatim strings – ignore escape sequences
        Console.WriteLine("--- Verbatim Strings (@\"\") ---");
        string pathVerbatim = @"C:\Users\Name\File.txt";
        Console.WriteLine($"Verbatim path: {pathVerbatim}\n");

        string verbatimMultiline = @"This is
a multi-line
string.";
        Console.WriteLine($"Verbatim multiline:\n{verbatimMultiline}\n");

        // Raw strings (C# 11+)
        Console.WriteLine("--- Raw String Literals (C# 11+) ---");
        string json = """
{
    "name": "Alice",
    "age": 25
}
""";
        Console.WriteLine($"JSON:\n{json}\n");
    }

    /// <summary>
    /// Demonstrates performance comparison between concatenation and StringBuilder.
    /// Time Complexity: Shows practical O(n²) vs O(n) difference
    /// </summary>
    static void RunStringVsStringBuilderBenchmarkDemo()
    {
        Console.WriteLine("\n=== String vs StringBuilder Benchmark ===\n");

        int[] sizes = { 100, 500, 1000 };

        foreach (int size in sizes)
        {
            Console.WriteLine($"--- Building {size} concatenations ---");

            // String concatenation
            var sw1 = Stopwatch.StartNew();
            string result = "";
            for (int i = 0; i < size; i++)
            {
                result += "x";
            }
            sw1.Stop();

            // StringBuilder
            var sw2 = Stopwatch.StartNew();
            var sb = new StringBuilder();
            for (int i = 0; i < size; i++)
            {
                sb.Append("x");
            }
            string sbResult = sb.ToString();
            sw2.Stop();

            Console.WriteLine($"String +=: {sw1.ElapsedMilliseconds}ms");
            Console.WriteLine($"StringBuilder: {sw2.ElapsedMilliseconds}ms");
            double ratio = sw1.ElapsedMilliseconds / (double)(sw2.ElapsedMilliseconds + 1);
            Console.WriteLine($"Ratio: {ratio:F1}x\n");
        }

        Console.WriteLine("Explanation: As size grows, String += becomes exponentially slower (O(n²)) vs StringBuilder (O(n)).\n");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Project 03: Strings & StringBuilder               ║");
        Console.WriteLine("║    Immutability, Methods, Performance                ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunStringImmutabilityDemo();
        // RunStringMethodsDemo();
        // RunStringComparisonDemo();
        // RunStringRangesDemo();
        // RunStringConcatenationPitfallDemo();
        // RunStringBuilderMethodsDemo();
        // RunStringInterpolationDemo();
        // RunEscapeSequencesDemo();
        // RunStringVsStringBuilderBenchmarkDemo();

        // Run all demonstrations
        RunStringImmutabilityDemo();
        RunStringMethodsDemo();
        RunStringComparisonDemo();
        RunStringRangesDemo();
        RunStringConcatenationPitfallDemo();
        RunStringBuilderMethodsDemo();
        RunStringInterpolationDemo();
        RunEscapeSequencesDemo();
        RunStringVsStringBuilderBenchmarkDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 03 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
