using System;
using System.IO;
using System.Collections.Generic;

internal class Program
{
    // ============ Custom Exception Classes ============

    /// <summary>
    /// Custom exception for validation errors.
    /// </summary>
    public class InvalidAgeException : Exception
    {
        public int ProvidedAge { get; }

        public InvalidAgeException(int age)
            : base($"Age {age} is invalid (must be 0-150)")
        {
            ProvidedAge = age;
        }
    }

    /// <summary>
    /// Custom exception for authentication failures.
    /// </summary>
    public class AuthenticationException : Exception
    {
        public string Username { get; }
        public int AttemptCount { get; }

        public AuthenticationException(string username, int attempts)
            : base($"Authentication failed for user '{username}' (attempt {attempts})")
        {
            Username = username;
            AttemptCount = attempts;
        }
    }

    /// <summary>
    /// Custom exception for configuration errors.
    /// </summary>
    public class ConfigurationException : Exception
    {
        public string ConfigKey { get; }

        public ConfigurationException(string key, string message)
            : base($"Configuration error for key '{key}': {message}")
        {
            ConfigKey = key;
        }
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates basic try-catch-finally blocks.
    /// Time Complexity: O(1) for exception handling
    /// </summary>
    static void RunTryCatchFinallyDemo()
    {
        Console.WriteLine("\n=== Try-Catch-Finally Demo ===\n");

        Console.WriteLine("--- Basic Try-Catch ---");
        try
        {
            int result = Divide(10, 0);  // Throws DivideByZeroException
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"  Caught: {ex.GetType().Name}");
            Console.WriteLine($"  Message: {ex.Message}\n");
        }

        Console.WriteLine("--- Try-Catch-Finally ---");
        int counter = 0;
        try
        {
            counter++;
            Console.WriteLine($"  Executing try block (counter: {counter})");
            throw new InvalidOperationException("Something went wrong");
        }
        catch (InvalidOperationException ex)
        {
            counter++;
            Console.WriteLine($"  Caught exception in catch (counter: {counter})");
            Console.WriteLine($"  Exception: {ex.Message}");
        }
        finally
        {
            counter++;
            Console.WriteLine($"  Finally block always runs (counter: {counter})");
        }

        Console.WriteLine($"After exception: counter = {counter}\n");
    }

    /// <summary>
    /// Demonstrates multiple catch blocks for different exception types.
    /// Time Complexity: O(1) for type matching
    /// </summary>
    static void RunMultipleCatchBlocksDemo()
    {
        Console.WriteLine("\n=== Multiple Catch Blocks Demo ===\n");

        string[] operations = { "Divide", "Parse", "FileRead" };

        foreach (string op in operations)
        {
            Console.WriteLine($"--- Operation: {op} ---");
            try
            {
                switch (op)
                {
                    case "Divide":
                        Divide(10, 0);  // DivideByZeroException
                        break;
                    case "Parse":
                        int.Parse("abc");  // FormatException
                        break;
                    case "FileRead":
                        File.ReadAllText("nonexistent.txt");  // FileNotFoundException
                        break;
                }
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"  Caught DivideByZeroException: {ex.Message}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"  Caught FormatException: {ex.Message}");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"  Caught FileNotFoundException: {Path.GetFileName(ex.FileName)}");
            }
            catch (Exception ex)  // Catch-all (last)
            {
                Console.WriteLine($"  Caught generic Exception: {ex.GetType().Name}");
            }

            Console.WriteLine();
        }
    }

    /// <summary>
    /// Demonstrates exception filters with 'when' clause.
    /// Time Complexity: O(1) for condition evaluation
    /// </summary>
    static void RunExceptionFilterDemo()
    {
        Console.WriteLine("\n=== Exception Filters (when Clause) Demo ===\n");

        string[] inputs = { "timeout_error", "permission_error", "unknown_error" };

        foreach (string errorType in inputs)
        {
            Console.WriteLine($"--- Simulating {errorType} ---");
            try
            {
                throw new InvalidOperationException(errorType);
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("timeout"))
            {
                Console.WriteLine($"  Caught timeout error: {ex.Message}");
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("permission"))
            {
                Console.WriteLine($"  Caught permission error: {ex.Message}");
            }
            catch (InvalidOperationException ex)  // All other InvalidOperationExceptions
            {
                Console.WriteLine($"  Caught generic InvalidOperationException: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    /// <summary>
    /// Demonstrates custom exception classes.
    /// Time Complexity: O(1) for throwing/catching
    /// </summary>
    static void RunCustomExceptionDemo()
    {
        Console.WriteLine("\n=== Custom Exception Classes Demo ===\n");

        Console.WriteLine("--- InvalidAgeException ---");
        int[] testAges = { 25, -5, 200 };

        foreach (int age in testAges)
        {
            try
            {
                ValidateAge(age);
                Console.WriteLine($"  Age {age}: Valid");
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine($"  Caught custom InvalidAgeException");
                Console.WriteLine($"  Message: {ex.Message}");
                Console.WriteLine($"  ProvidedAge: {ex.ProvidedAge}\n");
            }
        }

        Console.WriteLine("--- AuthenticationException ---");
        try
        {
            AuthenticateUser("alice", 3);
        }
        catch (AuthenticationException ex)
        {
            Console.WriteLine($"  Caught AuthenticationException");
            Console.WriteLine($"  Username: {ex.Username}");
            Console.WriteLine($"  Attempts: {ex.AttemptCount}");
            Console.WriteLine($"  Message: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates throwing and re-throwing exceptions.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunThrowingAndRethrowingDemo()
    {
        Console.WriteLine("\n=== Throwing & Re-throwing Demo ===\n");

        Console.WriteLine("--- Throwing Exception ---");
        try
        {
            ValidateAge(50);  // Valid
            Console.WriteLine("  Age is valid");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"  Caught: {ex.Message}");
        }

        Console.WriteLine("\n--- Re-throwing (throw;) ---");
        try
        {
            try
            {
                throw new FileNotFoundException("config.json");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine("  Inner catch: Caught FileNotFoundException");
                Console.WriteLine("  Re-throwing with 'throw;' (preserves stack trace)");
                throw;  // Preserves original stack trace
            }
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("  Outer catch: Caught re-thrown exception");
            Console.WriteLine($"  Stack trace preserved: StackTrace length = {ex.StackTrace?.Length ?? 0}\n");
        }

        Console.WriteLine("--- Wrapping Exception ---");
        try
        {
            try
            {
                throw new InvalidOperationException("Database connection failed");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("  Inner catch: Wrapping in custom exception");
                throw new ConfigurationException("ConnectionString", ex.Message);
            }
        }
        catch (ConfigurationException ex)
        {
            Console.WriteLine("  Outer catch: Caught wrapped exception");
            Console.WriteLine($"  ConfigKey: {ex.ConfigKey}");
            Console.WriteLine($"  Message: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates exception propagation and call chains.
    /// Time Complexity: O(1) + depth of call stack
    /// </summary>
    static void RunExceptionPropagationDemo()
    {
        Console.WriteLine("\n=== Exception Propagation Demo ===\n");

        Console.WriteLine("--- No Catch (propagates up) ---");
        try
        {
            Console.WriteLine("  Calling Level1()...");
            Level1();  // Exception will propagate up
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Caught at top level: {ex.Message}\n");
        }

        Console.WriteLine("--- Catch, Log, Re-throw ---");
        try
        {
            Console.WriteLine("  Calling LogErrorThenThrow()...");
            LogErrorThenThrow();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Final catch: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates resource cleanup with try-finally.
    /// Time Complexity: O(1) for Dispose
    /// </summary>
    static void RunResourceCleanupDemo()
    {
        Console.WriteLine("\n=== Resource Cleanup Demo ===\n");

        Console.WriteLine("--- Manual try-finally ---");
        StreamWriter writer = null;
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "test.txt");
            writer = new StreamWriter(path);
            writer.WriteLine("Test data");
            Console.WriteLine("  File written successfully");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"  IOException: {ex.Message}");
        }
        finally
        {
            writer?.Dispose();
            Console.WriteLine("  Resource cleaned up in finally block\n");
        }

        Console.WriteLine("--- Using statement (C# 8.0+) ---");
        try
        {
            string path = Path.Combine(Path.GetTempPath(), "test2.txt");
            using (var w = new StreamWriter(path))
            {
                w.WriteLine("Using statement data");
            }  // Automatically Dispose() called here
            Console.WriteLine("  File written, using block disposed\n");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"  IOException: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates exception handling in nested scenarios.
    /// Time Complexity: O(d) where d = nesting depth
    /// </summary>
    static void RunNestedExceptionHandlingDemo()
    {
        Console.WriteLine("\n=== Nested Exception Handling Demo ===\n");

        try
        {
            Console.WriteLine("  Outer try block");
            try
            {
                Console.WriteLine("  Inner try block");
                int[] arr = { 1, 2, 3 };
                int val = arr[10];  // IndexOutOfRangeException
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"  Inner catch: {ex.GetType().Name}");
                Console.WriteLine("  Re-throwing...");
                throw;  // Propagate to outer catch
            }
        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"  Outer catch: Caught {ex.GetType().Name}");
            Console.WriteLine($"  Message: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates exception best practices and patterns.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunBestPracticesDemo()
    {
        Console.WriteLine("\n=== Exception Best Practices Demo ===\n");

        Console.WriteLine("--- DO: Guard Clauses (Validation) ---");
        try
        {
            ProcessUser(null);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"  Caught: {ex.ParamName} cannot be null\n");
        }

        Console.WriteLine("--- DO: Use Custom Exceptions ---");
        try
        {
            var config = new ConfigurationException("ApiKey", "Missing required setting");
            throw config;
        }
        catch (ConfigurationException ex)
        {
            Console.WriteLine($"  Caught custom ConfigurationException");
            Console.WriteLine($"  Key: {ex.ConfigKey}\n");
        }

        Console.WriteLine("--- DO: Preserve Stack Trace ---");
        try
        {
            try
            {
                throw new InvalidOperationException("Original error");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  Using 'throw;' preserves stack trace");
                throw;  // Correct approach
            }
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Stack trace length (with 'throw;'): {ex.StackTrace?.Length ?? 0}\n");
        }
    }

    // ============ Helper Methods ============

    static int Divide(int a, int b)
    {
        return a / b;  // Throws DivideByZeroException if b = 0
    }

    static void ValidateAge(int age)
    {
        if (age < 0 || age > 150)
            throw new InvalidAgeException(age);
    }

    static void AuthenticateUser(string username, int failureCount)
    {
        if (failureCount >= 3)
            throw new AuthenticationException(username, failureCount);
    }

    static void ProcessUser(string name)
    {
        if (name == null)
            throw new ArgumentNullException(nameof(name), "User name cannot be null");
        Console.WriteLine($"  Processing user: {name}");
    }

    static void Level1()
    {
        Console.WriteLine("  Level1: calling Level2()");
        Level2();
    }

    static void Level2()
    {
        Console.WriteLine("  Level2: calling Level3()");
        Level3();
    }

    static void Level3()
    {
        Console.WriteLine("  Level3: throwing exception");
        throw new InvalidOperationException("Error at Level3");
    }

    static void LogErrorThenThrow()
    {
        try
        {
            throw new InvalidOperationException("Something went wrong");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Logging error: {ex.Message}");
            throw;  // Re-throw with stack trace preserved
        }
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 11: Exception Handling                      ║");
        Console.WriteLine("║  Try-Catch-Finally, Filters, Custom Exceptions       ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunTryCatchFinallyDemo();
        // RunMultipleCatchBlocksDemo();
        // RunExceptionFilterDemo();
        // RunCustomExceptionDemo();
        // RunThrowingAndRethrowingDemo();
        // RunExceptionPropagationDemo();
        // RunResourceCleanupDemo();
        // RunNestedExceptionHandlingDemo();
        // RunBestPracticesDemo();

        // Run all demonstrations
        RunTryCatchFinallyDemo();
        RunMultipleCatchBlocksDemo();
        RunExceptionFilterDemo();
        RunCustomExceptionDemo();
        RunThrowingAndRethrowingDemo();
        RunExceptionPropagationDemo();
        RunResourceCleanupDemo();
        RunNestedExceptionHandlingDemo();
        RunBestPracticesDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 11 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
