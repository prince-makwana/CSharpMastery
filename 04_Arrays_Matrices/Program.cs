internal class Program
{
    /// <summary>
    /// Demonstrates 1D array creation, initialization, and access.
    /// Time Complexity: O(1) indexing, O(n) iteration
    /// </summary>
    static void RunOneDimensionalArrayDemo()
    {
        Console.WriteLine("\n=== One-Dimensional Arrays Demo ===\n");

        // Declaration and initialization
        Console.WriteLine("--- Initialization Methods ---");
        int[] arr1 = new int[5];  // 5 elements, default 0
        Console.WriteLine($"new int[5]: {string.Join(", ", arr1)}");

        int[] arr2 = [1, 2, 3, 4, 5];  // Collection initializer (C# 9.0+)
        Console.WriteLine($"[1, 2, 3, 4, 5]: {string.Join(", ", arr2)}");

        int[] arr3 = new int[] { 10, 20, 30 };
        Console.WriteLine($"new int[] {{ 10, 20, 30 }}: {string.Join(", ", arr3)}\n");

        // Properties
        Console.WriteLine("--- Properties ---");
        Console.WriteLine($"Length of arr2: {arr2.Length}");
        Console.WriteLine($"arr2[0] (first): {arr2[0]}  (O(1) – direct indexing)");
        Console.WriteLine($"arr2[4] (last): {arr2[4]}\n");

        // Iteration
        Console.WriteLine("--- Iteration (O(n)) ---");
        Console.Write("Accessing arr2 via for loop: ");
        for (int i = 0; i < arr2.Length; i++)
        {
            Console.Write($"{arr2[i]} ");
        }
        Console.WriteLine("\n");

        Console.Write("Accessing arr2 via foreach: ");
        foreach (int value in arr2)
        {
            Console.Write($"{value} ");
        }
        Console.WriteLine("\n");

        // Modification
        Console.WriteLine("--- Modification ---");
        arr2[2] = 300;  // O(1)
        Console.WriteLine($"After arr2[2] = 300: {string.Join(", ", arr2)}\n");
    }

    /// <summary>
    /// Demonstrates 2D rectangular arrays with fixed rows and columns.
    /// Time Complexity: O(1) indexing, O(m*n) full iteration
    /// </summary>
    static void RunTwoDimensionalArrayDemo()
    {
        Console.WriteLine("\n=== Two-Dimensional (Rectangular) Arrays Demo ===\n");

        // Declaration and initialization
        Console.WriteLine("--- Initialization ---");
        int[,] matrix1 = new int[3, 3];
        Console.WriteLine("new int[3, 3] (3 rows, 3 cols, zeroed):");
        PrintMatrix(matrix1);

        int[,] matrix2 = new int[,]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };
        Console.WriteLine("Initialized matrix:");
        PrintMatrix(matrix2);

        // Properties
        Console.WriteLine("--- Properties ---");
        Console.WriteLine($"Rows (GetLength(0)): {matrix2.GetLength(0)}");
        Console.WriteLine($"Cols (GetLength(1)): {matrix2.GetLength(1)}");
        Console.WriteLine($"Total elements: {matrix2.Length}\n");

        // Indexing
        Console.WriteLine("--- Direct Indexing (O(1)) ---");
        Console.WriteLine($"matrix2[0, 0] = {matrix2[0, 0]}");
        Console.WriteLine($"matrix2[1, 2] = {matrix2[1, 2]}");
        Console.WriteLine($"matrix2[2, 1] = {matrix2[2, 1]}\n");

        // Iteration patterns
        Console.WriteLine("--- Cache-Friendly Iteration (Row-Major) ---");
        Console.WriteLine("Row-by-row (outer: rows, inner: cols):");
        for (int i = 0; i < matrix2.GetLength(0); i++)
        {
            for (int j = 0; j < matrix2.GetLength(1); j++)
            {
                Console.Write($"{matrix2[i, j]} ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        // Modification
        Console.WriteLine("--- Modification ---");
        matrix2[1, 1] = 50;
        Console.WriteLine($"After matrix2[1, 1] = 50:");
        PrintMatrix(matrix2);
    }

    /// <summary>
    /// Demonstrates jagged arrays (array of arrays) with flexible row lengths.
    /// Time Complexity: O(1) indexing, O(total elements) iteration
    /// </summary>
    static void RunJaggedArrayDemo()
    {
        Console.WriteLine("\n=== Jagged Arrays Demo ===\n");

        // Declaration and initialization
        Console.WriteLine("--- Initialization ---");
        int[][] jagged1 = new int[3][];
        Console.WriteLine("new int[3][] (3 rows, undefined cols):");
        Console.WriteLine($"jagged1 = {{{string.Join(", ", jagged1.Select(x => x == null ? "null" : "array"))}}}\n");

        int[][] jagged2 = new int[][]
        {
            new int[] { 1, 2 },
            new int[] { 3, 4, 5 },
            new int[] { 6 }
        };
        Console.WriteLine("Initialized jagged array:");
        Console.WriteLine("Row 0: [1, 2] (2 elements)");
        Console.WriteLine("Row 1: [3, 4, 5] (3 elements)");
        Console.WriteLine("Row 2: [6] (1 element)\n");

        // Properties
        Console.WriteLine("--- Properties ---");
        Console.WriteLine($"Rows: {jagged2.Length}");
        Console.WriteLine($"Col count varies:");
        for (int i = 0; i < jagged2.Length; i++)
        {
            Console.WriteLine($"  Row {i}: {jagged2[i].Length} columns");
        }
        Console.WriteLine();

        // Indexing
        Console.WriteLine("--- Direct Indexing (O(1)) ---");
        Console.WriteLine($"jagged2[0][1] = {jagged2[0][1]}");
        Console.WriteLine($"jagged2[1][2] = {jagged2[1][2]}");
        Console.WriteLine($"jagged2[2][0] = {jagged2[2][0]}\n");

        // Iteration
        Console.WriteLine("--- Iteration ---");
        for (int i = 0; i < jagged2.Length; i++)
        {
            Console.Write($"Row {i}: ");
            for (int j = 0; j < jagged2[i].Length; j++)
            {
                Console.Write($"{jagged2[i][j]} ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        // Use case: Sparse or triangular data
        Console.WriteLine("--- Use Case: Triangular Matrix ---");
        int[][] triangular = new int[4][];
        for (int i = 0; i < 4; i++)
        {
            triangular[i] = new int[i + 1];  // Row i has i+1 elements
            for (int j = 0; j < triangular[i].Length; j++)
            {
                triangular[i][j] = i * 10 + j;
            }
        }
        for (int i = 0; i < triangular.Length; i++)
        {
            Console.Write($"Row {i}: ");
            foreach (int val in triangular[i])
            {
                Console.Write($"{val} ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates Array.Sort with different orderings.
    /// Time Complexity: O(n log n) average and worst case
    /// </summary>
    static void RunArraySortDemo()
    {
        Console.WriteLine("\n=== Array.Sort Demo ===\n");

        // Basic sort (ascending)
        Console.WriteLine("--- Basic Sort (Ascending) ---");
        int[] arr = [5, 2, 8, 1, 9, 3];
        Console.WriteLine($"Original: {string.Join(", ", arr)}");
        Array.Sort(arr);
        Console.WriteLine($"After Sort: {string.Join(", ", arr)}  (O(n log n))\n");

        // Sort descending with custom comparator
        Console.WriteLine("--- Sort Descending ---");
        int[] arr2 = [5, 2, 8, 1, 9, 3];
        Console.WriteLine($"Original: {string.Join(", ", arr2)}");
        Array.Sort(arr2, (a, b) => b.CompareTo(a));  // Custom comparator
        Console.WriteLine($"After Sort (descending): {string.Join(", ", arr2)}\n");

        // Sort with range
        Console.WriteLine("--- Sort Range ---");
        int[] arr3 = [5, 2, 8, 1, 9, 3];
        Console.WriteLine($"Original: {string.Join(", ", arr3)}");
        Array.Sort(arr3, 1, 4);  // Sort indices 1-4 (start index, length)
        Console.WriteLine($"After Sort(start=1, len=4): {string.Join(", ", arr3)}\n");

        // Sort objects
        Console.WriteLine("--- Sort Custom Objects ---");
        Person[] people = new[]
        {
            new Person { Name = "Alice", Age = 30 },
            new Person { Name = "Bob", Age = 25 },
            new Person { Name = "Charlie", Age = 35 }
        };
        Console.WriteLine("Original (by age): Alice(30), Bob(25), Charlie(35)");
        Array.Sort(people, (p1, p2) => p1.Age.CompareTo(p2.Age));
        Console.WriteLine($"After Sort(by Age): {string.Join(", ", people.Select(p => $"{p.Name}({p.Age})"))}\n");
    }

    /// <summary>
    /// Demonstrates Array.BinarySearch for fast searching in sorted arrays.
    /// Time Complexity: O(log n) – requires sorted array
    /// </summary>
    static void RunBinarySearchDemo()
    {
        Console.WriteLine("\n=== Array.BinarySearch Demo ===\n");

        int[] sortedArr = [1, 3, 5, 7, 9, 11, 13];
        Console.WriteLine($"Sorted array: {string.Join(", ", sortedArr)}\n");

        // Search for existing elements
        Console.WriteLine("--- Searching for Existing Elements ---");
        int idx1 = Array.BinarySearch(sortedArr, 7);
        Console.WriteLine($"BinarySearch(7) = {idx1}  (found at index 3)");

        int idx2 = Array.BinarySearch(sortedArr, 1);
        Console.WriteLine($"BinarySearch(1) = {idx2}  (found at index 0)\n");

        // Search for non-existing elements
        Console.WriteLine("--- Searching for Non-Existing Elements ---");
        int idx3 = Array.BinarySearch(sortedArr, 6);
        Console.WriteLine($"BinarySearch(6) = {idx3}  (negative: -(insertion_point + 1) = -(3 + 1) = -4)");
        int insertPoint1 = ~idx3;
        Console.WriteLine($"~idx3 = {insertPoint1}  (6 would go at index 3)\n");

        int idx4 = Array.BinarySearch(sortedArr, 0);
        Console.WriteLine($"BinarySearch(0) = {idx4}  (0 would go at index 0, returned as -1)");
        int insertPoint2 = ~idx4;
        Console.WriteLine($"~idx4 = {insertPoint2}\n");

        // Performance
        Console.WriteLine("--- Time Complexity ---");
        Console.WriteLine($"Array size: {sortedArr.Length} elements");
        Console.WriteLine($"Required comparisons: ~log(7) = {Math.Log(sortedArr.Length, 2):F1}");
        Console.WriteLine($"BinarySearch is O(log n) vs Linear Search O(n)\n");
    }

    /// <summary>
    /// Demonstrates other array utility methods.
    /// Time Complexity: See inline comments
    /// </summary>
    static void RunArrayUtilityMethodsDemo()
    {
        Console.WriteLine("\n=== Array Utility Methods Demo ===\n");

        // Array.Reverse – O(n)
        Console.WriteLine("--- Array.Reverse (O(n)) ---");
        int[] arr1 = [1, 2, 3, 4, 5];
        Console.WriteLine($"Original: {string.Join(", ", arr1)}");
        Array.Reverse(arr1);
        Console.WriteLine($"After Reverse: {string.Join(", ", arr1)}\n");

        // Array.Copy – O(n)
        Console.WriteLine("--- Array.Copy (O(n)) ---");
        int[] original = [10, 20, 30, 40];
        int[] copy = new int[4];
        Array.Copy(original, copy, 4);
        Console.WriteLine($"Original: {string.Join(", ", original)}");
        Console.WriteLine($"Copy: {string.Join(", ", copy)}");
        copy[0] = 999;
        Console.WriteLine($"After copy[0] = 999: copy is independent\n");

        // Array.Clone – O(n)
        Console.WriteLine("--- Array.Clone (O(n)) ---");
        int[] arr2 = [5, 6, 7];
        int[] cloned = (int[])arr2.Clone();
        Console.WriteLine($"Original: {string.Join(", ", arr2)}");
        Console.WriteLine($"Cloned: {string.Join(", ", cloned)}\n");

        // Array.Exists – O(n)
        Console.WriteLine("--- Array.Exists (O(n), stops at first match) ---");
        int[] numbers = [2, 4, 6, 8, 10];
        bool hasEven = Array.Exists(numbers, x => x % 2 == 0);
        bool hasNegative = Array.Exists(numbers, x => x < 0);
        Console.WriteLine($"Array: {string.Join(", ", numbers)}");
        Console.WriteLine($"Has even? {hasEven}");
        Console.WriteLine($"Has negative? {hasNegative}\n");

        // Array.Find – O(n)
        Console.WriteLine("--- Array.Find (O(n)) ---");
        int? first = Array.Find(numbers, x => x > 5);
        Console.WriteLine($"First element > 5: {first ?? -1}\n");

        // Array.FindAll – O(n)
        Console.WriteLine("--- Array.FindAll (O(n)) ---");
        int[] evens = Array.FindAll(numbers, x => x % 2 == 0);
        Console.WriteLine($"All even elements: {string.Join(", ", evens)}\n");

        // Array.IndexOf – O(n)
        Console.WriteLine("--- Array.IndexOf (O(n)) ---");
        int[] arr3 = [10, 20, 30, 20, 40];
        int idx = Array.IndexOf(arr3, 20);
        Console.WriteLine($"Array: {string.Join(", ", arr3)}");
        Console.WriteLine($"IndexOf(20) = {idx}  (first occurrence)\n");
    }

    /// <summary>
    /// Demonstrates ranges and indices on arrays (C# 8.0+).
    /// Time Complexity: O(m) where m = range length (copies subarray)
    /// </summary>
    static void RunArrayRangesDemo()
    {
        Console.WriteLine("\n=== Array Ranges & Indices Demo (C# 8.0+) ===\n");

        int[] arr = [10, 20, 30, 40, 50];
        Console.WriteLine($"Array: {string.Join(", ", arr)} (indices: 0-4)\n");

        // Positive indices
        Console.WriteLine("--- Positive Indices ---");
        int[] range1 = arr[1..4];  // Indices 1, 2, 3
        Console.WriteLine($"arr[1..4] = [{string.Join(", ", range1)}]  (indices 1, 2, 3)");

        int[] range2 = arr[0..3];
        Console.WriteLine($"arr[0..3] = [{string.Join(", ", range2)}]  (indices 0, 1, 2)");

        int[] range3 = arr[2..];
        Console.WriteLine($"arr[2..] = [{string.Join(", ", range3)}]  (from index 2 to end)\n");

        // Negative indices (from end)
        Console.WriteLine("--- Negative Indices (from end) ---");
        int[] range4 = arr[^2..];  // Last 2 elements
        Console.WriteLine($"arr[^2..] = [{string.Join(", ", range4)}]  (last 2 elements)");

        int[] range5 = arr[..^1];  // All except last
        Console.WriteLine($"arr[..^1] = [{string.Join(", ", range5)}]  (all except last)");

        int value = arr[^1];  // Last element
        Console.WriteLine($"arr[^1] = {value}  (last element)\n");

        // Mixed indices
        Console.WriteLine("--- Mixed Indices ---");
        int[] range6 = arr[1..^1];  // From index 1 to second-to-last
        Console.WriteLine($"arr[1..^1] = [{string.Join(", ", range6)}]  (indices 1-3)\n");

        Console.WriteLine("Explanation: Ranges create new arrays (O(m) where m = range length).\n");
    }

    /// <summary>
    /// Demonstrates array covariance and type safety considerations.
    /// Time Complexity: O(1) access
    /// </summary>
    static void RunArrayCovarianceDemo()
    {
        Console.WriteLine("\n=== Array Covariance Demo ===\n");

        Console.WriteLine("--- Array Covariance Behavior ---");
        string[] strings = ["Hello", "World"];
        object[] objects = strings;  // Covariant: string[] can be assigned to object[]

        Console.WriteLine($"strings: {string.Join(", ", strings)}");
        Console.WriteLine($"objects = strings (covariant assignment)");
        Console.WriteLine($"objects[0] = {objects[0]}");

        // Read operations are safe
        Console.WriteLine($"Reading through object reference: {objects[0]} (safe)\n");

        // Write operations can be problematic
        Console.WriteLine("--- Potential Issue: Type Mismatch at Runtime ---");
        try
        {
            objects[0] = 42;  // Try to assign int to string array
            Console.WriteLine("Assigned 42 to objects[0]");
        }
        catch (ArrayTypeMismatchException ex)
        {
            Console.WriteLine($"ERROR: {ex.GetType().Name} - Cannot assign int to string[]");
        }

        Console.WriteLine("\nExplanation: Arrays are covariant but throw at runtime on type mismatch.\n");
    }

    // ============ Helper Methods & Classes ============

    static void PrintMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j]} ");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }

        public override string ToString() => $"{Name}({Age})";
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Project 04: Arrays & Matrices                     ║");
        Console.WriteLine("║    1D, 2D, Jagged, Sort, BinarySearch                ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunOneDimensionalArrayDemo();
        // RunTwoDimensionalArrayDemo();
        // RunJaggedArrayDemo();
        // RunArraySortDemo();
        // RunBinarySearchDemo();
        // RunArrayUtilityMethodsDemo();
        // RunArrayRangesDemo();
        // RunArrayCovarianceDemo();

        // Run all demonstrations
        RunOneDimensionalArrayDemo();
        RunTwoDimensionalArrayDemo();
        RunJaggedArrayDemo();
        RunArraySortDemo();
        RunBinarySearchDemo();
        RunArrayUtilityMethodsDemo();
        RunArrayRangesDemo();
        RunArrayCovarianceDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 04 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
