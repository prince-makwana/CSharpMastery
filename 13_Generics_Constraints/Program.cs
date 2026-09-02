using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CSharpMastery.Generics_Constraints
{
    /// <summary>
    /// Project 13: Generics & Constraints
    /// 
    /// Demonstrates:
    /// - Generic classes and methods
    /// - Constraint keywords: where T : class, where T : struct, where T : new(), where T : IComparable<T>
    /// - Covariance and Contravariance (in/out)
    /// - Real-world scenarios (caching, validators, factories)
    /// 
    /// Run in Main(): Uncomment methods to test (one at a time)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Project 13: Generics & Constraints ===\n");

            // Uncomment to run individual demonstrations:
            // RunGenericContainerDemo();
            // RunConstrainedTypeDemo();
            // RunNewConstraintDemo();
            // RunComparableConstraintDemo();
            // RunStructConstraintDemo();
            // RunClassConstraintDemo();
            // RunFactoryPatternDemo();
            // RunGenericValidatorDemo();
            // RunCacheDemo();
            // RunMultipleConstraintsDemo();
            // RunCovarianceDemo();

            Console.WriteLine("\n✓ All demonstrations available (see Main() to uncomment)");
        }

        /// <summary>
        /// Demonstrates basic generic container (simple "box" class)
        /// Time Complexity: O(1) for store/retrieve operations
        /// </summary>
        static void RunGenericContainerDemo()
        {
            Console.WriteLine("--- Generic Container Demo ---\n");

            var intContainer = new Container<int>();
            intContainer.Store(42);
            Console.WriteLine($"Stored int: {intContainer.Retrieve()}");

            var stringContainer = new Container<string>();
            stringContainer.Store("Hello Generics!");
            Console.WriteLine($"Stored string: {stringContainer.Retrieve()}");

            var personContainer = new Container<Person>();
            personContainer.Store(new Person { Name = "Alice", Age = 30 });
            Console.WriteLine($"Stored object: {personContainer.Retrieve()}");
        }

        /// <summary>
        /// Demonstrates WHERE T : CLASS constraint (reference types only)
        /// </summary>
        static void RunConstrainedTypeDemo()
        {
            Console.WriteLine("--- Where T : class Constraint ---\n");

            var box = new ReferenceTypeBox<string>();
            box.Store("Reference type");
            Console.WriteLine($"String (reference): {box.Retrieve()}");

            var obj = new object();
            var objBox = new ReferenceTypeBox<object>();
            objBox.Store(obj);
            Console.WriteLine($"Object stored successfully");

            // Cannot use ReferenceTypeBox<int> - would not compile
            Console.WriteLine("✓ Only reference types allowed (int would fail at compile time)");
        }

        /// <summary>
        /// Demonstrates WHERE T : NEW() constraint (parameterless constructor requirement)
        /// </summary>
        static void RunNewConstraintDemo()
        {
            Console.WriteLine("--- Where T : new() Constraint ---\n");

            var factory = new DefaultFactory<Person>();
            var person = factory.CreateInstance();
            Console.WriteLine($"Created instance: {person.Name ?? "Default"}, Age: {person.Age}");

            var intFactory = new DefaultFactory<SimpleValue>();
            var value = intFactory.CreateInstance();
            Console.WriteLine($"Created SimpleValue: {value.X}");

            Console.WriteLine("\n✓ Both classes have parameterless constructors");
        }

        /// <summary>
        /// Demonstrates WHERE T : ICOMPARABLE<T> constraint (sortable types)
        /// Time Complexity: O(n log n) for sorting, O(1) for comparison
        /// </summary>
        static void RunComparableConstraintDemo()
        {
            Console.WriteLine("--- Where T : IComparable<T> Constraint ---\n");

            var intSorter = new Sorter<int>();
            var numbers = new[] { 5, 2, 8, 1, 9 };
            Console.WriteLine($"Before sort: [{string.Join(", ", numbers)}]");
            intSorter.Sort(numbers);
            Console.WriteLine($"After sort:  [{string.Join(", ", numbers)}]");

            var stringList = new List<string> { "Charlie", "Alice", "Bob" };
            var stringSorter = new Sorter<string>();
            Console.WriteLine($"\nBefore sort: [{string.Join(", ", stringList)}]");
            stringSorter.Sort(stringList);
            Console.WriteLine($"After sort:  [{string.Join(", ", stringList)}]");

            Console.WriteLine("\n✓ Sorting works on any IComparable<T> type");
        }

        /// <summary>
        /// Demonstrates WHERE T : STRUCT constraint (value types only)
        /// </summary>
        static void RunStructConstraintDemo()
        {
            Console.WriteLine("--- Where T : struct Constraint ---\n");

            var intValue = new ValueTypeHolder<int>(42);
            Console.WriteLine($"Int holder: {intValue.GetValue()}");

            var decimalValue = new ValueTypeHolder<decimal>(99.99m);
            Console.WriteLine($"Decimal holder: {decimalValue.GetValue()}");

            Console.WriteLine("\n✓ Value types only (reference types would not compile)");
        }

        /// <summary>
        /// Demonstrates class constraint combined with new()
        /// </summary>
        static void RunClassConstraintDemo()
        {
            Console.WriteLine("--- Where T : class, new() Constraint ---\n");

            var pool = new ObjectPool<Person>();
            var p1 = pool.GetObject();
            var p2 = pool.GetObject();
            Console.WriteLine($"Created 2 instances: {p1.Name}, {p2.Name}");
            pool.ReturnObject(p1);
            Console.WriteLine("✓ Object pooling for reference types with parameterless constructor");
        }

        /// <summary>
        /// Demonstrates factory pattern with generic constraint
        /// </summary>
        static void RunFactoryPatternDemo()
        {
            Console.WriteLine("--- Generic Factory Pattern ---\n");

            var personFactory = new GenericFactory<Person>();
            var person = personFactory.Create();
            Console.WriteLine($"Factory created: {person}");

            var valueFactory = new GenericFactory<SimpleValue>();
            var value = valueFactory.Create();
            Console.WriteLine($"Value factory created: SimpleValue with X={value.X}");
        }

        /// <summary>
        /// Demonstrates generic validator with interface constraint
        /// </summary>
        static void RunGenericValidatorDemo()
        {
            Console.WriteLine("--- Generic Validator ---\n");

            var validator = new Validator<Person>();
            var validPerson = new Person { Name = "Alice", Age = 25 };
            var invalidPerson = new Person { Name = "", Age = 150 };

            Console.WriteLine($"Valid person: {validator.Validate(validPerson)}");
            Console.WriteLine($"Invalid person: {validator.Validate(invalidPerson)}");
        }

        /// <summary>
        /// Demonstrates generic cache with class constraint
        /// Time Complexity: O(1) average for get, O(1) for set
        /// </summary>
        static void RunCacheDemo()
        {
            Console.WriteLine("--- Generic Cache ---\n");

            var cache = new SimpleCache<string, Person>();
            var alice = new Person { Name = "Alice", Age = 30 };
            var bob = new Person { Name = "Bob", Age = 25 };

            cache.Set("alice", alice);
            cache.Set("bob", bob);

            Console.WriteLine($"Cache hit for 'alice': {cache.Get("alice").Name}");
            Console.WriteLine($"Cache hit for 'bob': {cache.Get("bob").Name}");
            Console.WriteLine($"Cache miss for 'charlie': {(cache.Get("charlie") == null ? "null" : "found")}");

            Console.WriteLine($"\n✓ Cache O(1) average-case lookup via Dictionary<K,V>");
        }

        /// <summary>
        /// Demonstrates multiple constraints on a single type parameter
        /// </summary>
        static void RunMultipleConstraintsDemo()
        {
            Console.WriteLine("--- Multiple Constraints ---\n");

            var pair = new ComparablePair<int>(10, 20);
            Console.WriteLine($"Pair: {pair.First} and {pair.Second}");
            Console.WriteLine($"Are they equal? {pair.AreEqual()}");

            var decimalPair = new ComparablePair<decimal>(1.5m, 2.5m);
            Console.WriteLine($"Decimal pair equal? {decimalPair.AreEqual()}");

            Console.WriteLine("\n✓ Type has multiple constraints: 'struct' and 'IComparable<T>'");
        }

        /// <summary>
        /// Demonstrates covariance with IEnumerable<out T>
        /// </summary>
        static void RunCovarianceDemo()
        {
            Console.WriteLine("--- Covariance (out keyword) ---\n");

            var dogs = new List<Dog> { new Dog { Name = "Buddy" }, new Dog { Name = "Max" } };
            IEnumerable<Animal> animals = dogs;  // Covariance allows this

            Console.WriteLine("Animals from dog collection:");
            foreach (var animal in animals)
            {
                Console.WriteLine($"  - {animal.Name} ({animal.GetType().Name})");
            }

            Console.WriteLine("\n✓ Covariance: IEnumerable<Dog> can be assigned to IEnumerable<Animal>");
        }
    }

    // ============ Generic Classes ============

    /// <summary>
    /// Simple generic container (like a wrapper)
    /// </summary>
    public class Container<T>
    {
        private T value;

        public void Store(T item) => value = item;
        public T Retrieve() => value;
    }

    /// <summary>
    /// Constraint: T must be a reference type
    /// WHERE T : CLASS
    /// </summary>
    public class ReferenceTypeBox<T> where T : class
    {
        private T item;
        public void Store(T obj) => item = obj;
        public T Retrieve() => item;
    }

    /// <summary>
    /// Constraint: T must be a struct (value type)
    /// WHERE T : STRUCT
    /// </summary>
    public class ValueTypeHolder<T> where T : struct
    {
        private T value;
        public ValueTypeHolder(T val) => value = val;
        public T GetValue() => value;
    }

    /// <summary>
    /// Constraint: T must have a parameterless constructor
    /// WHERE T : NEW()
    /// </summary>
    public class DefaultFactory<T> where T : new()
    {
        public T CreateInstance() => new T();
    }

    /// <summary>
    /// Generic factory
    /// </summary>
    public class GenericFactory<T> where T : new()
    {
        public T Create() => new T();
    }

    /// <summary>
    /// Constraint: T must be sortable (IComparable<T>)
    /// WHERE T : ICOMPARABLE<T>
    /// Time Complexity: O(n log n) for Array.Sort, O(1) per comparison
    /// </summary>
    public class Sorter<T> where T : IComparable<T>
    {
        public void Sort(T[] items) => Array.Sort(items);
        public void Sort(List<T> items) => items.Sort();
    }

    /// <summary>
    /// Constraint: T must be a class with parameterless constructor
    /// WHERE T : CLASS, NEW()
    /// </summary>
    public class ObjectPool<T> where T : class, new()
    {
        private Stack<T> available = new();

        public T GetObject()
        {
            return available.Count > 0 ? available.Pop() : new T();
        }

        public void ReturnObject(T obj) => available.Push(obj);
    }

    /// <summary>
    /// Generic validator (checks constraints)
    /// </summary>
    public class Validator<T> where T : class
    {
        public bool Validate(T obj)
        {
            if (obj is Person person)
            {
                return !string.IsNullOrEmpty(person.Name) && person.Age > 0 && person.Age < 150;
            }
            return true;
        }
    }

    /// <summary>
    /// Simple generic cache (Dictionary-based)
    /// Time Complexity: O(1) average for get/set
    /// </summary>
    public class SimpleCache<TKey, TValue> where TValue : class
    {
        private Dictionary<TKey, TValue> cache = new();

        public void Set(TKey key, TValue value) => cache[key] = value;
        public TValue Get(TKey key) => cache.TryGetValue(key, out var val) ? val : null;
    }

    /// <summary>
    /// Multiple constraints: must be a struct AND have IComparable
    /// WHERE T : STRUCT, ICOMPARABLE<T>
    /// </summary>
    public class ComparablePair<T> where T : struct, IComparable<T>
    {
        public T First { get; set; }
        public T Second { get; set; }

        public ComparablePair(T first, T second)
        {
            First = first;
            Second = second;
        }

        public bool AreEqual() => First.Equals(Second);
    }

    // ============ Helper Types ============

    public class Person
    {
        public string Name { get; set; } = "Default";
        public int Age { get; set; } = 0;

        public override string ToString() => $"Person: {Name}, Age: {Age}";
    }

    public class SimpleValue
    {
        public int X { get; set; } = 0;
    }

    public class Animal
    {
        public string Name { get; set; }
    }

    public class Dog : Animal
    {
        public override string ToString() => Name;
    }
}
