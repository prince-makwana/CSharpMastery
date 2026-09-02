# Project 11: Exception Handling

## Overview
Exception handling enables graceful error management in C#. This project covers try-catch-finally blocks, custom exception classes, exception filters with the `when` keyword, and proper exception re-throwing patterns. Critical for building robust, maintainable applications and handling edge cases in production code.

---

## 1. Exception Basics

### What is an Exception?
An exception is an object representing an error condition that interrupts normal program flow.

```csharp
try
{
	int result = Divide(10, 0);  // Throws DivideByZeroException
}
catch (DivideByZeroException ex)
{
	Console.WriteLine($"Error: {ex.Message}");
}
```

### Exception Hierarchy
- **`System.Exception`** – Base class for all exceptions
  - **`System.SystemException`** – Thrown by .NET runtime
	- `NullReferenceException`, `IndexOutOfRangeException`, `InvalidOperationException`
  - **`System.ApplicationException`** – For custom application exceptions (deprecated pattern)

**Time Complexity:** Exception creation and throwing: O(1) (though expensive relative to normal execution)

---

## 2. Try-Catch-Finally Blocks

### Try Block
Code that might throw an exception.

```csharp
try
{
	var file = File.ReadAllText("missing.txt");  // May throw FileNotFoundException
}
```

**Time Complexity:** O(1) if no exception; throws interrupt execution

### Catch Block
Handles specific exception types.

```csharp
catch (FileNotFoundException ex)
{
	Console.WriteLine("File not found");
}
catch (UnauthorizedAccessException ex)
{
	Console.WriteLine("Access denied");
}
catch (Exception ex)  // Catch all (should be last)
{
	Console.WriteLine("Unknown error");
}
```

**Order Matters:** Catch most specific exceptions first, generic last

### Finally Block
Always executes, regardless of exceptions.

```csharp
StreamReader reader = null;
try
{
	reader = new StreamReader("file.txt");
	string line = reader.ReadLine();
}
catch (FileNotFoundException ex)
{
	Console.WriteLine("File not found");
}
finally
{
	reader?.Dispose();  // Always runs, even if exception thrown
}
```

**Time Complexity:** O(1) execution

**Key Use:** Resource cleanup (files, connections, locks)

---

## 3. Exception Filters (when Clause)

### Introduction to Filters
The `when` keyword filters exceptions based on conditions.

```csharp
try
{
	// Code that might throw
}
catch (InvalidOperationException ex) when (ex.Message.Contains("timeout"))
{
	Console.WriteLine("Operation timed out");
}
catch (InvalidOperationException ex)  // Catches other InvalidOperationException
{
	Console.WriteLine("Invalid operation");
}
```

**Time Complexity:** O(1) for condition evaluation

### Benefits
- Avoid nested if/else within catch blocks
- Multiple catches for same exception type with different conditions
- Cleaner, more readable error handling

```csharp
catch (SqlException ex) when (ex.Number == -2)  // Timeout
{
	Console.WriteLine("Database timeout");
}
catch (SqlException ex) when (ex.Number == 208) // Invalid object
{
	Console.WriteLine("Invalid table/column");
}
catch (SqlException ex)  // All other SQL errors
{
	Console.WriteLine("Database error");
}
```

---

## 4. Throwing and Re-throwing Exceptions

### Throw
Create and throw an exception.

```csharp
public int ValidateAge(int age)
{
	if (age < 0)
		throw new ArgumentException("Age cannot be negative");
	return age;
}
```

**Time Complexity:** O(1) – minimal overhead

### Conditional Throw (C# 7.0+)
Throw expressions for validation.

```csharp
public int Age 
{
	get => _age;
	set => _age = value >= 0 ? value : throw new ArgumentException("Age must be >= 0");
}
```

### Re-throwing Exceptions
Catch and re-throw with additional context.

```csharp
try
{
	ParseJson(jsonString);
}
catch (JsonException ex)
{
	throw new InvalidOperationException("JSON parsing failed", ex);  // Wrapper exception
}
```

**vs. Re-throwing same exception:**
```csharp
catch (Exception ex)
{
	Console.WriteLine("Error occurred");
	throw;  // Preserves original stack trace (better for debugging)
}
```

**`throw;` vs `throw ex;`:**
- `throw;` – Preserves original stack trace (correct)
- `throw ex;` – Replaces stack trace with current location (loses info)

---

## 5. Custom Exception Classes

### Simple Custom Exception
```csharp
public class InvalidAgeException : Exception
{
	public int ProvidedAge { get; }

	public InvalidAgeException(int age)
		: base($"Age {age} is invalid")
	{
		ProvidedAge = age;
	}
}
```

### Exception with Additional Data
```csharp
public class AuthenticationException : Exception
{
	public string Username { get; }
	public int FailureCount { get; }

	public AuthenticationException(string username, int failures)
		: base($"Authentication failed for {username} (attempt {failures})")
	{
		Username = username;
		FailureCount = failures;
	}
}
```

### Using Custom Exceptions
```csharp
try
{
	ValidateUser(username);
}
catch (AuthenticationException ex)
{
	Console.WriteLine($"User: {ex.Username}, Attempts: {ex.FailureCount}");
}
```

**Best Practice:** Inherit from `Exception` for application errors (not `SystemException`)

---

## 6. Exception Handling Patterns

### Try-Catch-Finally Pattern
```csharp
StreamReader reader = null;
try
{
	reader = new StreamReader("file.txt");
	string line = reader.ReadLine();
}
finally
{
	reader?.Dispose();
}
```

### Using Statements (Recommended, C# 8.0+)
Automatic disposal without explicit finally.

```csharp
using (var reader = new StreamReader("file.txt"))
{
	string line = reader.ReadLine();
}  // Automatically calls Dispose()
```

### Using Declarations (C# 8.0+)
Even cleaner syntax.

```csharp
using var reader = new StreamReader("file.txt");
string line = reader.ReadLine();
// Disposal at end of scope
```

**Time Complexity:** All O(1) for resource management overhead

---

## 7. Exception Propagation

### No Catch – Let Caller Handle
```csharp
public string ReadFile(string path)
{
	// FileNotFoundException propagates to caller
	return File.ReadAllText(path);
}
```

### Catch to Log, Then Re-throw
```csharp
public string ReadFile(string path)
{
	try
	{
		return File.ReadAllText(path);
	}
	catch (Exception ex)
	{
		Logger.Error($"Failed to read {path}: {ex.Message}");
		throw;  // Propagate to caller
	}
}
```

### Catch to Wrap
```csharp
public string ReadFile(string path)
{
	try
	{
		return File.ReadAllText(path);
	}
	catch (FileNotFoundException ex)
	{
		throw new ConfigurationException($"Config file {path} not found", ex);
	}
}
```

---

## 8. Common Exception Types

| Exception | Cause | Handled? |
|-----------|-------|----------|
| `NullReferenceException` | Accessing null reference | Usually not (design error) |
| `ArgumentException` | Invalid method argument | Yes – validate inputs |
| `ArgumentNullException` | Null where not allowed | Yes – guard clauses |
| `IndexOutOfRangeException` | Array index out of bounds | Design error, not typically caught |
| `InvalidOperationException` | Invalid object state | Yes – check state before ops |
| `NotImplementedException` | Method not yet implemented | Development phase |
| `NotSupportedException` | Operation not supported | Yes – graceful fallback |
| `IOException` | File/disk I/O error | Yes – retry or alternative |
| `UnauthorizedAccessException` | Permission denied | Yes – user feedback |
| `TimeoutException` | Operation exceeded time limit | Yes – retry or fail gracefully |

---

## 9. Best Practices

### ✅ DO
1. **Catch specific exceptions** – Not broad `Exception` catch
2. **Use `throw;`** – Preserve stack trace when re-throwing
3. **Use `using` statements** – For resource cleanup
4. **Custom exceptions** – For application-specific errors
5. **Log exceptions** – Include context for debugging
6. **Validate inputs** – Guard against `ArgumentException`

### ❌ DON'T
1. **Catch and ignore** – Don't swallow exceptions silently
2. **Use `throw ex;`** – Loses original stack trace
3. **Catch `Exception`** – Too broad; catch specific types
4. **Use exceptions for flow control** – For expected conditions, use if/else
5. **Nest too deeply** – Refactor complex exception handlers

---

## 10. Async Exception Handling

### Await Exceptions
Exceptions in async methods throw on await.

```csharp
public async Task ProcessAsync()
{
	try
	{
		await File.ReadAllTextAsync("file.txt");  // May throw
	}
	catch (FileNotFoundException ex)
	{
		Console.WriteLine("File not found");
	}
}
```

### Task Exceptions
Unobserved Task exceptions become unhandled.

```csharp
// Fire-and-forget (dangerous)
var task = ProcessAsync();  // Exception silently lost if not observed

// Correct
try
{
	await ProcessAsync();  // Exception properly caught
}
catch (Exception ex)
{
	// Handle
}
```

---

## 11. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Exception creation | O(1) | Stack trace capture |
| Throwing | O(1) | But expensive relative to normal ops |
| Try block entry | O(1) | No overhead if no exception |
| Catch block match | O(1) | Type checking |
| Finally block | O(1) | Always executes |
| Re-throwing | O(1) | With `throw;` preserves trace |
| Using statement | O(1) | Disposes resource |
| Exception filter | O(1-n) | Depends on condition |

---

## 12. Interview Tips

1. **try-catch-finally:** Finally always runs, even if catch throws or return in try/catch
2. **`throw;` vs `throw ex;`:** First preserves stack trace, second loses it (use `throw;`)
3. **Exception filters:** Use `when` for conditional catches, cleaner than nested if
4. **Custom exceptions:** Inherit from `Exception`, not `SystemException`
5. **Resource cleanup:** Use `using` statements, not manual Dispose in finally
6. **Exception propagation:** Let specific exceptions bubble up, only catch at appropriate levels
7. **Performance:** Exceptions expensive; don't use for flow control (use if/else)

---

## References
- [Microsoft Docs: Exception Handling](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/)
- [Try-Catch-Finally](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/statements/try-catch)
- [Exception Filters (when)](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/when)
- [Custom Exceptions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/exceptions/creating-and-throwing-exceptions)
- [Using Statement](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/statements/using)
