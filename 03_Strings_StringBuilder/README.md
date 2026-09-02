# Project 03: Strings & StringBuilder

## Overview
Strings are immutable in .NET. This project covers string immutability implications, built-in string methods with time complexity analysis, memory behavior, and performance-critical StringBuilder for concatenation and competitive programming.

---

## 1. String Immutability

### What is Immutability?
Once a string is created, **it cannot be modified**. Any "modification" creates a **new string object**.

```csharp
string s = "Hello";
s = s + " World";  // Creates new string; original unchanged
```

### Why Strings are Immutable
1. **Security:** String data is constant; prevents accidental modifications
2. **Thread-Safety:** Immutable objects are inherently thread-safe (no locks needed)
3. **Memory Efficiency:** Identical strings can share same memory (interning)
4. **Performance:** Compiler can optimize immutable data

### Performance Implication: String Concatenation
```csharp
string result = "";
for (int i = 0; i < 1000; i++)
{
	result += i.ToString();  // Creates 1000+ new strings! O(n²) behavior
}
```

**Why O(n²)?**
- First iteration: 1 character stored, creates new string
- Second iteration: 2 characters stored, creates new string
- ... and so on ...
- Total: 1 + 2 + 3 + ... + n = O(n²)

**Time Complexity:** O(n²) where n = total final length

**Solution:** Use **StringBuilder** for concatenation → O(n)

---

## 2. String Methods & Time Complexity

### String Inspection Methods (O(n) – must scan string)

#### `Length`
- **Time Complexity:** O(1) after .NET 1.0 (cached); O(n) for some custom implementations
- Returns character count

```csharp
string s = "Hello";
int len = s.Length;  // O(1)
```

#### `IndexOf(char)` / `IndexOf(string)`
- **Time Complexity:** O(n) where n = string length
- Scans from start to find first occurrence

```csharp
string s = "Hello World";
int idx = s.IndexOf('o');     // O(n) – finds first 'o'
int idx2 = s.IndexOf("World"); // O(n*m) where m = pattern length (naive)
```

#### `LastIndexOf(char)` / `LastIndexOf(string)`
- **Time Complexity:** O(n) where n = string length
- Scans from end to find last occurrence

```csharp
int idx = s.LastIndexOf('o');  // O(n)
```

#### `Contains(string)` / `Contains(char)`
- **Time Complexity:** O(n) where n = string length
- Checks if substring exists

```csharp
bool has = s.Contains("World");  // O(n)
```

#### `StartsWith(string)` / `EndsWith(string)`
- **Time Complexity:** O(m) where m = pattern length (or up to n)
- Scans prefix/suffix

```csharp
bool startsWithHi = s.StartsWith("He");  // O(m), m = 2
bool endsWithld = s.EndsWith("ld");      // O(m), m = 2
```

### String Transformation Methods (O(n) – must create new string)

#### `Substring(startIndex, length)`
- **Time Complexity:** O(m) where m = length of substring
- Extracts subsequence; creates new string

```csharp
string sub = s.Substring(0, 5);  // O(5) – extracts "Hello"
```

#### `Replace(oldValue, newValue)`
- **Time Complexity:** O(n*m) where n = string length, m = pattern length
- Searches for all occurrences; creates new string

```csharp
string replaced = s.Replace("l", "L");  // O(n) – replaces all 'l' with 'L'
```

#### `ToUpper()` / `ToLower()`
- **Time Complexity:** O(n) where n = string length
- Creates new string with case conversion

```csharp
string upper = s.ToUpper();  // O(n) – all chars converted
```

#### `Trim()` / `TrimStart()` / `TrimEnd()`
- **Time Complexity:** O(n) where n = string length
- Scans and removes whitespace; creates new string

```csharp
string trimmed = s.Trim();      // O(n)
string trimLeft = s.TrimStart(); // O(n)
```

#### `Split(separator)`
- **Time Complexity:** O(n) where n = string length
- Scans for delimiters; creates array of substrings

```csharp
string[] parts = s.Split(' ');  // O(n) – splits by space
```

#### `String.Join(separator, values)`
- **Time Complexity:** O(n) where n = total chars in all strings + separators
- Creates concatenated result

```csharp
string joined = String.Join(",", parts);  // O(n)
```

### String Comparison Methods

#### `Equals(string)` / `==`
- **Time Complexity:** O(m) where m = min length of strings
- Character-by-character comparison until mismatch or end

```csharp
bool equal = s.Equals("Hello");  // O(m)
```

#### `CompareTo(string)`
- **Time Complexity:** O(m) where m = min length
- Returns -1, 0, or 1 for ordering

```csharp
int cmp = s.CompareTo("World");  // O(m)
```

---

## 3. Memory Behavior of Strings

### String Interning
When you create string literals, the .NET runtime may **intern** them (store once, reuse reference):

```csharp
string a = "Hello";
string b = "Hello";
object.ReferenceEquals(a, b);  // true – same object in memory!
```

**Interview Tip:** String interning is an optimization; don't rely on reference equality. Use `.Equals()` instead.

### String Concatenation Memory Impact

```csharp
// Bad: Creates 100 intermediate strings
string result = "";
for (int i = 0; i < 100; i++)
{
	result += i.ToString();  // Each += allocates new string
}
// Memory used: O(n²); Time: O(n²)

// Good: Single buffer, append only
var sb = new StringBuilder();
for (int i = 0; i < 100; i++)
{
	sb.Append(i.ToString());
}
string result = sb.ToString();  // Single allocation
// Memory used: O(n); Time: O(n)
```

### String Escape Sequences
```csharp
string multiline = "Line1\nLine2\tTabbed";  // \n, \t, etc.
string quoted = "She said \"Hi\"";          // \" for quotes
string path = "C:\\Users\\Name\\File.txt"; // \\ for backslash
string verbatim = @"C:\Users\Name\File.txt"; // @ prefix ignores escapes
```

---

## 4. StringBuilder: Performance for Concatenation

### What is StringBuilder?
A **mutable** string buffer that efficiently appends characters without creating intermediate strings.

### Key Methods

#### `Append(value)`
- **Time Complexity:** O(m) amortized where m = characters to append
- Adds to internal buffer; rarely allocates

```csharp
sb.Append("Hello");
sb.Append(" World");
```

#### `Insert(index, value)`
- **Time Complexity:** O(n) where n = position from index to end
- Shifts characters; more expensive than append

```csharp
sb.Insert(5, "!!!");
```

#### `Remove(startIndex, length)`
- **Time Complexity:** O(n - length) where n = buffer length
- Removes characters; shifts remaining

```csharp
sb.Remove(0, 5);
```

#### `Replace(oldValue, newValue)`
- **Time Complexity:** O(n) where n = buffer length
- Searches and replaces in buffer

```csharp
sb.Replace("World", "Universe");
```

#### `ToString()`
- **Time Complexity:** O(n) where n = buffer length
- Creates final string from buffer

```csharp
string result = sb.ToString();
```

#### `Length` / `Capacity`
- **Time Complexity:** O(1)
- `Length` = chars used; `Capacity` = internal buffer size

```csharp
int length = sb.Length;      // Chars in buffer
int capacity = sb.Capacity;  // Allocated space
```

### StringBuilder Performance Optimization
```csharp
// Pre-allocate capacity to avoid resizing
var sb = new StringBuilder(1000);  // Capacity 1000
for (int i = 0; i < 500; i++)
{
	sb.Append("x");  // Won't resize until > 1000 chars
}
```

**Why pre-allocate?** Reduces internal array resizing (doubling strategy). Each resize is O(n).

---

## 5. String Formatting & Interpolation

### String Interpolation (C# 6.0+)
- **Time Complexity:** O(n) where n = formatted string length
- Creates formatted string efficiently

```csharp
string name = "Alice";
int age = 25;
string message = $"Hello, {name}! You are {age} years old.";  // String interpolation
```

### String.Format (Pre-C# 6.0 style)
- **Time Complexity:** O(n) where n = formatted result length

```csharp
string message = String.Format("Hello, {0}! You are {1}.", name, age);
```

### Interpolation with Formatting
```csharp
double price = 19.99;
string formatted = $"Price: {price:C}";  // Currency format
```

---

## 6. Modern C# String Features

### String Literals
**Verbatim Strings** (ignore escape sequences):
```csharp
string path = @"C:\Users\File.txt";  // No escaping needed
```

**Raw String Literals** (C# 11+):
```csharp
string json = """
{
  "name": "Alice"
}
""";  // Multi-line, no escaping
```

### String Null Safety (C# 8.0+)
```csharp
string? nullable = null;
string notNull = "Hello";
```

### Substring with Ranges (C# 8.0+)
```csharp
string s = "Hello";
string sub1 = s[0..3];   // "Hel" (indices 0-2)
string sub2 = s[2..];    // "llo" (from index 2 to end)
string sub3 = s[..3];    // "Hel" (from start to index 2)
string sub4 = s[^2..];   // "lo" (last 2 chars)
```
**Time Complexity:** O(m) where m = substring length (creates copy)

---

## 7. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| `.Length` | O(1) | Cached in .NET |
| `.IndexOf()`, `.Contains()` | O(n) | Scans entire string |
| `.Substring(i, len)` | O(m) | m = substring length |
| `.Replace()` | O(n) | n = string length |
| `.ToUpper()`, `.ToLower()` | O(n) | Creates new string |
| `.Trim()` | O(n) | Scans for whitespace |
| `.Split()` | O(n) | Scans for delimiters |
| `.Equals()` | O(m) | m = min string length |
| String concatenation `+=` | O(n²) | Creates n new strings |
| `StringBuilder.Append()` | O(m) amortized | m = appended text |
| `StringBuilder.ToString()` | O(n) | n = buffer length |
| String interpolation `$""` | O(n) | n = result length |
| Substring range `[i..]` | O(m) | m = substring length |

---

## 8. Interview Tips

1. **String Immutability:** Always explain that string operations create new objects. Affects performance in loops.

2. **StringBuilder vs String Concatenation:** For 1000+ concatenations, StringBuilder is O(n) vs O(n²) for `+=`. Show the benchmark difference.

3. **String Methods Performance:** `.IndexOf()`, `.Contains()`, `.Replace()` are all O(n). For repeated searches, consider different data structures (HashSet, Trie).

4. **Interning:** String literals are interned; concatenated results are not. Use `.Equals()` for comparison, not `==` (though they're equivalent on interned strings).

5. **Memory Profiling:** In performance-critical code, use StringBuilder and pre-allocate capacity. Small concatenations in O(1) methods don't matter; loops change everything.

---

## References
- [Microsoft Docs: String Class](https://docs.microsoft.com/en-us/dotnet/api/system.string)
- [StringBuilder Class](https://docs.microsoft.com/en-us/dotnet/api/system.text.stringbuilder)
- [String Immutability](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/strings/)
- [String Interning](https://docs.microsoft.com/en-us/dotnet/api/system.string.intern)
