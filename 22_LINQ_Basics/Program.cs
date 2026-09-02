using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.LINQ_Basics
{
    /// <summary>
    /// Project 22: LINQ Basics
    /// 
    /// Demonstrates:
    /// - Query syntax vs Method syntax (equivalent, different style)
    /// - Six core operators: Where, Select, OrderBy, GroupBy, Aggregate, SelectMany
    /// - Deferred execution (lazy evaluation)
    /// - Real-world scenarios (filtering, transforming, analyzing data)
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 22: LINQ Basics ===\n");

            // Uncomment to run individual demonstrations:
            // RunQueryVsMethodSyntaxDemo();
            // RunWhereDemo();
            // RunSelectDemo();
            // RunOrderByDemo();
            // RunGroupByDemo();
            // RunAggregateDemo();
            // RunSelectManyDemo();
            // RunDeferredExecutionDemo();
            // RunComplexQueryDemo();
            // RunPerformanceComparisonDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates Query syntax vs Method syntax (equivalent)
        /// </summary>
        static void RunQueryVsMethodSyntaxDemo()
        {
            Console.WriteLine("--- Query Syntax vs Method Syntax ---\n");

            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Age = 30, Salary = 80000 },
                new Employee { Id = 2, Name = "Bob", Age = 28, Salary = 75000 },
                new Employee { Id = 3, Name = "Charlie", Age = 35, Salary = 90000 },
                new Employee { Id = 4, Name = "Diana", Age = 27, Salary = 70000 }
            };

            // Query Syntax (SQL-like)
            Console.WriteLine("Query Syntax:");
            var queryResult = from emp in employees
                              where emp.Age > 28
                              orderby emp.Salary descending
                              select new { emp.Name, emp.Salary };
            foreach (var item in queryResult)
                Console.WriteLine($"  {item.Name}: ${item.Salary}");

            // Method Syntax (Fluent, functional)
            Console.WriteLine("\nMethod Syntax (equivalent):");
            var methodResult = employees
                .Where(emp => emp.Age > 28)
                .OrderByDescending(emp => emp.Salary)
                .Select(emp => new { emp.Name, emp.Salary });
            foreach (var item in methodResult)
                Console.WriteLine($"  {item.Name}: ${item.Salary}");

            Console.WriteLine("\n✓ Both produce identical IL code; choose for readability");
        }

        /// <summary>
        /// Demonstrates Where (filter) operator
        /// Time Complexity: O(N)
        /// </summary>
        static void RunWhereDemo()
        {
            Console.WriteLine("--- Where (Filter) Operator ---\n");

            var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine($"Original: [{string.Join(", ", numbers)}]");

            // Simple filter
            var evens = numbers.Where(x => x % 2 == 0);
            Console.WriteLine($"Evens: [{string.Join(", ", evens)}]");

            // Multiple conditions
            var filtered = numbers.Where(x => x > 3 && x < 8);
            Console.WriteLine($"Between 3 and 8: [{string.Join(", ", filtered)}]");

            Console.WriteLine("\n✓ Where is lazy; filtering happens on enumeration");
        }

        /// <summary>
        /// Demonstrates Select (transform) operator
        /// Time Complexity: O(N)
        /// </summary>
        static void RunSelectDemo()
        {
            Console.WriteLine("--- Select (Transform) Operator ---\n");

            var numbers = new[] { 1, 2, 3, 4, 5 };

            Console.WriteLine($"Original: [{string.Join(", ", numbers)}]");

            // Transform to doubles
            var doubled = numbers.Select(x => x * 2);
            Console.WriteLine($"Doubled: [{string.Join(", ", doubled)}]");

            // Create anonymous objects
            var info = numbers.Select(x => new { Value = x, Squared = x * x });
            Console.WriteLine("Value, Squared:");
            foreach (var item in info)
                Console.WriteLine($"  {item.Value}, {item.Squared}");

            Console.WriteLine("\n✓ Select enables data shaping and projection");
        }

        /// <summary>
        /// Demonstrates OrderBy, ThenBy operators
        /// Time Complexity: O(N log N) - NOT lazy, must see all items
        /// </summary>
        static void RunOrderByDemo()
        {
            Console.WriteLine("--- OrderBy Operators ---\n");

            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Charlie", Age = 35, Salary = 90000 },
                new Employee { Id = 2, Name = "Alice", Age = 30, Salary = 80000 },
                new Employee { Id = 3, Name = "Bob", Age = 28, Salary = 75000 },
                new Employee { Id = 4, Name = "Diana", Age = 27, Salary = 70000 }
            };

            // Single sort
            Console.WriteLine("Sorted by Name:");
            var byName = employees.OrderBy(e => e.Name);
            foreach (var emp in byName)
                Console.WriteLine($"  {emp.Name}");

            // Multiple sorts (Department first, then Salary)
            Console.WriteLine("\nSorted by Age, then Salary (descending):");
            var complex = employees
                .OrderBy(e => e.Age)
                .ThenByDescending(e => e.Salary);
            foreach (var emp in complex)
                Console.WriteLine($"  {emp.Name}: Age {emp.Age}, ${emp.Salary}");

            Console.WriteLine("\n✓ OrderBy is NOT lazy; requires full enumeration for sorting");
        }

        /// <summary>
        /// Demonstrates GroupBy operator
        /// Time Complexity: O(N) for grouping
        /// </summary>
        static void RunGroupByDemo()
        {
            Console.WriteLine("--- GroupBy Operator ---\n");

            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Age = 30, Salary = 80000, Dept = "IT" },
                new Employee { Id = 2, Name = "Bob", Age = 28, Salary = 75000, Dept = "IT" },
                new Employee { Id = 3, Name = "Charlie", Age = 35, Salary = 90000, Dept = "Sales" },
                new Employee { Id = 4, Name = "Diana", Age = 27, Salary = 70000, Dept = "Sales" }
            };

            // Group by department
            Console.WriteLine("Employees by Department:");
            var byDept = employees.GroupBy(e => e.Dept);
            foreach (var group in byDept)
            {
                Console.WriteLine($"\n{group.Key}:");
                foreach (var emp in group)
                    Console.WriteLine($"  - {emp.Name}: ${emp.Salary}");
            }

            // Group with aggregation
            Console.WriteLine("\n\nDepartment Summary:");
            var summaryQuery = employees
                .GroupBy(e => e.Dept)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    MaxSalary = g.Max(e => e.Salary)
                });

            foreach (var summary in summaryQuery)
            {
                Console.WriteLine($"{summary.Department}: {summary.Count} employees");
                Console.WriteLine($"  Avg: ${summary.AvgSalary:F0}, Max: ${summary.MaxSalary}");
            }

            Console.WriteLine("\n✓ GroupBy creates key-based buckets");
        }

        /// <summary>
        /// Demonstrates aggregate operators (Sum, Count, Average, Min, Max)
        /// plus custom Aggregate for fold/reduce
        /// Time Complexity: O(N) - NOT lazy
        /// </summary>
        static void RunAggregateDemo()
        {
            Console.WriteLine("--- Aggregate Operators ---\n");

            var numbers = new[] { 5, 3, 9, 1, 7, 4 };

            Console.WriteLine($"Numbers: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Count: {numbers.Count()}");
            Console.WriteLine($"Sum: {numbers.Sum()}");
            Console.WriteLine($"Average: {numbers.Average():F2}");
            Console.WriteLine($"Min: {numbers.Min()}");
            Console.WriteLine($"Max: {numbers.Max()}");

            // Custom fold/reduce
            Console.WriteLine("\nCustom Aggregate (fold):");
            int product = numbers.Aggregate(1, (acc, x) => acc * x);  // Multiply all
            Console.WriteLine($"Product: {product}");

            string csv = numbers.Aggregate("", (acc, x) => acc + x + ", ").TrimEnd(',', ' ');
            Console.WriteLine($"CSV: {csv}");

            Console.WriteLine("\n✓ Aggregates force evaluation; return scalar values");
        }

        /// <summary>
        /// Demonstrates SelectMany (flatten nested collections)
        /// Time Complexity: O(total items)
        /// </summary>
        static void RunSelectManyDemo()
        {
            Console.WriteLine("--- SelectMany (Flatten) Operator ---\n");

            var departments = new List<Department>
            {
                new Department
                {
                    Name = "IT",
                    Employees = new List<string> { "Alice", "Bob" }
                },
                new Department
                {
                    Name = "Sales",
                    Employees = new List<string> { "Charlie", "Diana", "Eve" }
                }
            };

            // Flatten all employee names
            Console.WriteLine("All employees (SelectMany):");
            var allEmployees = departments.SelectMany(d => d.Employees);
            foreach (var emp in allEmployees)
                Console.WriteLine($"  {emp}");

            // With transformation
            Console.WriteLine("\nEmployees with department:");
            var withDept = departments.SelectMany(
                d => d.Employees,
                (dept, employee) => new { Dept = dept.Name, Employee = employee }
            );
            foreach (var item in withDept)
                Console.WriteLine($"  {item.Employee} ({item.Dept})");

            Console.WriteLine("\n✓ SelectMany flattens nested structures");
        }

        /// <summary>
        /// Demonstrates deferred execution (lazy evaluation)
        /// Queries don't run until enumeration
        /// </summary>
        static void RunDeferredExecutionDemo()
        {
            Console.WriteLine("--- Deferred Execution (Lazy) ---\n");

            var numbers = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine("Creating query (no execution yet):");
            var query = numbers
                .Where(x => { Console.WriteLine($"  Checking {x}"); return x > 5; })
                .Select(x => { Console.WriteLine($"  Doubling {x}"); return x * 2; });
            Console.WriteLine("(Query created, but no output.)\n");

            Console.WriteLine("Enumerating (execution happens now):");
            var results = query.ToList();

            Console.WriteLine($"\nFinal results: [{string.Join(", ", results)}]");

            Console.WriteLine("\n✓ Deferred: Work happens only on enumeration/ToList/Aggregate");
        }

        /// <summary>
        /// Demonstrates a complex query combining multiple operators
        /// </summary>
        static void RunComplexQueryDemo()
        {
            Console.WriteLine("--- Complex Query Combining Operators ---\n");

            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Age = 30, Salary = 80000, Dept = "IT" },
                new Employee { Id = 2, Name = "Bob", Age = 28, Salary = 75000, Dept = "IT" },
                new Employee { Id = 3, Name = "Charlie", Age = 35, Salary = 90000, Dept = "Sales" },
                new Employee { Id = 4, Name = "Diana", Age = 27, Salary = 70000, Dept = "Sales" },
                new Employee { Id = 5, Name = "Eve", Age = 32, Salary = 85000, Dept = "IT" }
            };

            var result = employees
                .Where(e => e.Salary >= 75000)              // Filter
                .GroupBy(e => e.Dept)                        // Group by dept
                .Select(g => new                             // Transform each group
                {
                    Department = g.Key,
                    Count = g.Count(),
                    AvgSalary = g.Average(e => e.Salary),
                    TopEmployee = g.OrderByDescending(e => e.Salary).First().Name
                })
                .OrderByDescending(x => x.AvgSalary);       // Sort results

            Console.WriteLine("Department Report (salary >= $75k):");
            foreach (var item in result)
            {
                Console.WriteLine($"\n{item.Department}:");
                Console.WriteLine($"  Count: {item.Count}");
                Console.WriteLine($"  Avg Salary: ${item.AvgSalary:F0}");
                Console.WriteLine($"  Highest Paid: {item.TopEmployee}");
            }

            Console.WriteLine("\n✓ Complex queries compose multiple operators seamlessly");
        }

        /// <summary>
        /// Compares performance of different LINQ patterns
        /// </summary>
        static void RunPerformanceComparisonDemo()
        {
            Console.WriteLine("--- Performance Comparison ---\n");

            int n = 100000;
            var numbers = Enumerable.Range(1, n).ToList();
            var sw = Stopwatch.StartNew();

            // Method 1: Multiple enumerations
            sw.Restart();
            var count1 = numbers.Where(x => x % 2 == 0).Count();
            sw.Stop();
            Console.WriteLine($"Single Where().Count(): {sw.ElapsedMilliseconds}ms");

            // Method 2: Chained where
            sw.Restart();
            var result2 = numbers.Where(x => x > 50000).Where(x => x % 2 == 0).Count();
            sw.Stop();
            Console.WriteLine($"Chained Where().Where().Count(): {sw.ElapsedMilliseconds}ms");

            // Method 3: Combined condition
            sw.Restart();
            var result3 = numbers.Where(x => x > 50000 && x % 2 == 0).Count();
            sw.Stop();
            Console.WriteLine($"Combined Where(x && y): {sw.ElapsedMilliseconds}ms");

            // Method 4: Eager evaluation (ToList)
            sw.Restart();
            var result4 = numbers.Where(x => x > 50000).ToList().Where(x => x % 2 == 0).Count();
            sw.Stop();
            Console.WriteLine($"Where().ToList().Where(): {sw.ElapsedMilliseconds}ms (slower - ToList forces eval)");

            Console.WriteLine("\n✓ Lazy evaluation is efficient; avoid premature ToList()");
        }
    }

    // ============ Helper Types ============

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public string Dept { get; set; }
    }

    public class Department
    {
        public string Name { get; set; }
        public List<string> Employees { get; set; }
    }
}
