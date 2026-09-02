# Project 24: Pattern Matching

## Overview
**Pattern matching** is a modern C# feature that enables expressive, type-safe conditional logic. Instead of nested `if/else` or `switch` statements, patterns allow you to destructure data, test types, and validate properties in a declarative, concise manner. C# 7.0+ supports multiple pattern types that can be combined for powerful domain modeling and validation.

---

## Pattern Types

### 1. Type Patterns
**Match against a specific type and optionally capture as a variable.**

```csharp
object obj = "Hello";
if (obj is string s)
	Console.WriteLine($"String: {s}");

// Switch expression (C# 8.0+)
string result = obj switch
{
	string => "It's a string",
	int => "It's an int",
	_ => "Something else"
};
```

**Key Points:**
- `is` operator performs type check and variable binding
- `switch` expressions return values (not statements)
- `_` discard pattern matches anything (fallback)

---

### 2. Property Patterns
**Match against properties of an object.**

```csharp
public class Person { public string Name { get; set; } public int Age { get; set; } }

var person = new Person { Name = "Alice", Age = 30 };

// Nested property pattern
if (person is { Name: "Alice", Age: > 25 })
	Console.WriteLine("Alice, age 25+");

// Switch expression with property patterns
string ageGroup = person switch
{
	{ Age: < 18 } => "Minor",
	{ Age: >= 18 and < 65 } => "Adult",
	_ => "Senior"
};
```

**Key Points:**
- Check object properties without nested if-statements
- Combine with relational operators (`>`, `<`, `>=`, `<=`)
- Partial patterns only check specified properties

---

### 3. Positional Patterns
**Match tuple or record properties by position.**

```csharp
public record Point(int X, int Y);

var pt = new Point(5, 10);

if (pt is (> 0, > 0))
	Console.WriteLine("Quadrant I (positive X and Y)");

string quadrant = pt switch
{
	(> 0, > 0) => "Quadrant I",
	(< 0, > 0) => "Quadrant II",
	(< 0, < 0) => "Quadrant III",
	(> 0, < 0) => "Quadrant IV",
	_ => "On axis"
};
```

**Key Points:**
- Requires types with positional deconstruction (records, tuples, custom Deconstruct)
- Cleaner than nested property access
- Types determine interpretation order

---

### 4. Relational Patterns
**Use comparison operators in pattern expressions.**

```csharp
int age = 25;

string category = age switch
{
	< 0 => "Invalid",
	0 => "Newborn",
	> 0 and < 2 => "Infant",
	>= 2 and < 13 => "Child",
	>= 13 and < 18 => "Teen",
	>= 18 and < 65 => "Adult",
	>= 65 => "Senior",
};
```

**Key Points:**
- `and`, `or`, `not` combine multiple patterns
- Supports all comparison operators: `<`, `>`, `<=`, `>=`, `==`, `!=`
- `and` has higher precedence than `or` (use parentheses when in doubt)

---

### 5. Logical Patterns (and / or / not)
**Combine multiple patterns with logical operators.**

```csharp
public record Order(decimal Amount, bool IsShipped);

var order = new Order(100, false);

bool shouldNotify = order switch
{
	{ Amount: > 500, IsShipped: false } => true,           // and (implicit)
	{ Amount: > 0 and Amount <= 500, IsShipped: false } => true,  // explicit and
	{ IsShipped: false } or { Amount: > 1000 } => true,     // or
	_ => false
};

// not pattern (C# 9.0+)
if (order is not { IsShipped: true })
	Console.WriteLine("Order not yet shipped");
```

**Key Points:**
- `and` combines patterns (all must match)
- `or` unifies patterns (any can match)
- `not` negates a pattern
- Precedence: `not` > `and` > `or`

---

### 6. List Patterns (C# 11+)
**Match array or span contents.**

```csharp
int[] numbers = { 1, 2, 3, 4, 5 };

string result = numbers switch
{
	[1, 2, ..] => "Starts with 1, 2",
	[.., 4, 5] => "Ends with 4, 5",
	[var first, .. var last] => $"First: {first}, Last: {last}",
	[] => "Empty array",
};
```

**Key Points:**
- `..` range pattern (slice any number of elements)
- `var` binds captured values
- Powerful for parsing and validation

---

## Pattern Matching vs Traditional Conditionals

### Traditional if/else
```csharp
public decimal CalculateDiscount(object customer)
{
	if (customer == null)
		return 0;
	if (customer is GoldCustomer gold)
		return gold.BasePrice * 0.2m;
	if (customer is SilverCustomer silver && silver.IsActive)
		return silver.BasePrice * 0.1m;
	return 0;
}
```

### Pattern Matching (Cleaner)
```csharp
public decimal CalculateDiscount(object customer) => customer switch
{
	null => 0,
	GoldCustomer gold => gold.BasePrice * 0.2m,
	SilverCustomer { IsActive: true } silver => silver.BasePrice * 0.1m,
	_ => 0
};
```

---

## When Pattern
**Use `when` clause for complex logic inline with patterns.**

```csharp
public string CategorizeScore(int score) => score switch
{
	< 0 => "Invalid",
	>= 0 and < 60 => "Fail",
	>= 60 and < 75 when score % 2 == 0 => "Pass (Even)",
	>= 60 and < 75 => "Pass (Odd)",
	>= 75 and < 90 => "Good",
	>= 90 => "Excellent"
};
```

---

## Best Practices

### 1. Prefer Switch Expressions Over if/else
- More concise and readable
- Exhaustiveness checking
- Easier to refactor

### 2. Order Patterns Specific-to-General
```csharp
// ✓ Good: specific first, then general
var result = person switch
{
	{ Age: >= 18, IsPremium: true } => "Premium Adult",
	{ Age: >= 18 } => "Adult",
	_ => "Minor"
};

// ✗ Avoid: general patterns first (unreachable code)
var result = person switch
{
	{ Age: >= 0 } => "Anyone",
	{ Age: >= 18 } => "Adult"  // Never reached
};
```

### 3. Use Records for Matching-Friendly Types
```csharp
// Records have automatic Deconstruct and structural equality
public record Employee(string Name, string Role, decimal Salary);

public decimal CalculateBonus(Employee emp) => emp switch
{
	{ Role: "Manager", Salary: > 80000 } => emp.Salary * 0.15m,
	{ Role: "Manager" } => emp.Salary * 0.10m,
	_ => emp.Salary * 0.05m
};
```

### 4. Combine Positional and Property Patterns
```csharp
public record Address(string City, string Country);
public record Customer(string Name, Address Address);

var customer = new Customer("Bob", new Address("NYC", "USA"));

if (customer is { Address: { City: "NYC" } })
	Console.WriteLine("NYC customer");

// Even cleaner with nested positionals
if (customer is { Address: ("NYC", var country) })
	Console.WriteLine($"NYC, {country}");
```

---

## Interview Q&A

### Q: What's the difference between `is` and `switch` patterns?
**A:** `is` performs a type check and returns bool; `switch` can match multiple patterns and return a value. Use `is` for yes/no decisions; use `switch` expressions for multi-way branching.

### Q: Can I use `and/or/not` in `is` patterns?
**A:** Yes! C# 9.0+ supports logical patterns everywhere: `if (x is > 0 and < 100)` works the same as in switch expressions.

### Q: How does pattern matching handle `null`?
**A:** Null patterns: `is null` (true for null), `is not null` (true for non-null). Note: `is` pattern doesn't throw even if the type doesn't support the check.

### Q: What's the performance impact of pattern matching?
**A:** Negligible. The JIT compiler optimizes patterns into IL similar to handwritten if/else. Switch expressions are typically slightly faster than if/else chains.

### Q: Can I use patterns in LINQ?
**A:** Not directly in LINQ syntax, but you can use patterns with `Where(x => x is ...)` or in method chains. SCIM (Simple Class Instance Matching) combinator expressions are not yet standard.

### Q: How do I use list patterns effectively?
**A:** List patterns (C# 11+) excel at parsing sequences:
```csharp
public int Sum(int[] nums) => nums switch
{
	[] => 0,
	[var x] => x,
	[.. var rest] => nums[0] + Sum(rest)  // Recursive slicing
};
```

---

## Performance Tips

1. **Order patterns by frequency** – most-common patterns first
2. **Use switch expressions, not if/else chains** – compiler optimizes to jump tables
3. **Avoid repeated property access** – bind once, use variable
4. **List patterns with `..` allocate minimally** – SpanT handles slicing efficiently

---

## Summary
Pattern matching transforms complex conditional logic into declarative, maintainable expressions. Combining type, property, positional, relational, and logical patterns enables elegant domain modeling and data validation. Master switch expressions and you'll write cleaner, more expressive C#.
