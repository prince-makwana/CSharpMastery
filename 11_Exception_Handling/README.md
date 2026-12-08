# 11_Exception_Handling

Run with `dotnet run --project 11_Exception_Handling\11_Exception_Handling.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## TryCatch
- try/catch handles an expected failure; finally runs cleanup even if an exception occurs.
- Catch specific exception types first and avoid swallowing errors; TryParse is better than exceptions for ordinary invalid input.
- Example (the runnable demo):
```csharp
try { int value = int.Parse("12x"); Console.WriteLine(value); } catch (FormatException error) { Console.WriteLine(error.Message); } finally { Console.WriteLine("Parsing finished"); }
```

## CustomExceptions
- Throw a descriptive exception when a method cannot honor its contract.
- Use built-in exceptions for common argument errors; custom types are useful when callers need to catch a domain-specific failure.
- Example (the runnable demo):
```csharp
try { throw new QuotaExceededException("Limit reached"); } catch (QuotaExceededException error) { Console.WriteLine(error.Message); }
```

- Supporting declarations in the same demo class:
```csharp
private sealed class QuotaExceededException(string message) : Exception(message);
```

