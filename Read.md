# CSharpMastery

Requires the .NET 10 SDK. Build everything with `dotnet build CsharpMastery.sln`.
Run one topic with `dotnet run --project 01_Variables_DataTypes/01_Variables_DataTypes.csproj` (substitute any topic name). Each console Program.cs has one active one-line subtopic call; comment it and uncomment another to switch. Each subtopic is a separate referenced class library.

## [01_Variables_DataTypes](01_Variables_DataTypes/ReadMe.md)
- **Variables:** Declare, assign, and infer local values with var; a variable must be assigned before it is read.
- **DataTypes:** Choose value types (int, double, bool) or reference types (string, arrays) according to the data they represent.
- **Conversions and nullability:** Compare implicit and explicit conversions, safe parsing, nullable values, and nullable reference annotations.

## [02_Operators_ControlFlow](02_Operators_ControlFlow/ReadMe.md)
- **Operators:** Arithmetic operators calculate values; comparison and logical operators produce bool.
- **ControlFlow:** if selects a branch, switch selects a matching case, and loops repeat work.

## [03_Strings_StringBuilder](03_Strings_StringBuilder/ReadMe.md)
- **Strings:** Strings are immutable sequences of UTF-16 characters; operations return a new string.
- **StringBuilder:** StringBuilder changes a character buffer efficiently when appending in a loop.

## [04_Arrays_Matrices](04_Arrays_Matrices/ReadMe.md)
- **Arrays:** An array has a fixed length, zero-based indexes, and elements of one type.
- **Matrices:** A rectangular T[,] array stores rows and columns with GetLength(dimension).

## [05_Enums_Tuples](05_Enums_Tuples/ReadMe.md)
- **Enums:** An enum gives named constants to an integral value; use it for a closed set of states.
- **Tuples:** Value tuples group a few values without defining a named class.

## [06_Classes_Objects_Structs](06_Classes_Objects_Structs/ReadMe.md)
- **ClassesObjects:** Classes are reference types: two variables can refer to the same mutable object.
- **Structs:** Structs are value types and are copied on assignment.

## [07_OOPs_Encapsulation_Abstraction](07_OOPs_Encapsulation_Abstraction/ReadMe.md)
- **Encapsulation:** Keep mutable state private and expose operations that enforce invariants.
- **Abstraction:** An abstraction exposes what an object does while hiding implementation details.

## [08_OOPs_Inheritance_Polymorphism](08_OOPs_Inheritance_Polymorphism/ReadMe.md)
- **Inheritance:** A derived class inherits accessible members of a base class and represents an is-a relationship.
- **Polymorphism:** A virtual or abstract member can be overridden; calls through a base reference dispatch to the derived implementation.

## [09_Interfaces_AbstractClasses](09_Interfaces_AbstractClasses/ReadMe.md)
- **Interfaces:** An interface describes a capability that unrelated classes can implement.
- **AbstractClasses:** An abstract class cannot be instantiated and may share state and implemented methods with subclasses.

## [10_Records_ModernTypes](10_Records_ModernTypes/ReadMe.md)
- **Records:** Records provide value-based equality and with expressions for nondestructive updates.
- **ModernTypes:** Nullable reference annotations express whether null is expected; required members and init restrict construction.

## [11_Exception_Handling](11_Exception_Handling/ReadMe.md)
- **TryCatch:** try/catch handles an expected failure; finally runs cleanup even if an exception occurs.
- **CustomExceptions:** Throw a descriptive exception when a method cannot honor its contract.

## [12_FileHandling_IO](12_FileHandling_IO/ReadMe.md)
- **Files:** File APIs read and write entire files conveniently; choose an explicit path and encoding when needed.
- **Streams:** Streams process bytes incrementally, which is useful for large files or network data.

## [13_Generics_Constraints](13_Generics_Constraints/ReadMe.md)
- **Generics:** A generic type or method works across types while preserving compile-time type safety.
- **Constraints:** where constraints specify capabilities a type argument must provide.

## [14_Collections_Lists](14_Collections_Lists/ReadMe.md)
- **Lists:** List<T> is a resizable indexed sequence with Add, Remove, Count, and index access.
- **ListAlgorithms:** Sort changes a list in place; Find and FindAll search with a predicate.

## [15_Collections_Maps](15_Collections_Maps/ReadMe.md)
- **Dictionaries:** Dictionary<TKey,TValue> maps unique keys to values with fast average lookup.
- **SortedMaps:** SortedDictionary<TKey,TValue> iterates keys in comparer order.

## [16_Collections_Sets](16_Collections_Sets/ReadMe.md)
- **HashSets:** HashSet<T> keeps unique elements and provides fast average membership checks.
- **SortedSets:** SortedSet<T> keeps unique elements ordered by an IComparer<T>.

## [17_Collections_Stacks_Queues](17_Collections_Stacks_Queues/ReadMe.md)
- **Stacks:** Stack<T> is last-in, first-out: Push adds, Pop removes, and Peek reads the top.
- **Queues:** Queue<T> is first-in, first-out: Enqueue adds and Dequeue removes the oldest item.

## [18_Collections_PriorityQueues](18_Collections_PriorityQueues/ReadMe.md)
- **PriorityQueues:** PriorityQueue<TElement,TPriority> dequeues the lowest priority first by default.
- **Scheduling:** A priority queue can order work by deadline, cost, or distance.

## [19_Delegates](19_Delegates/ReadMe.md)
- **Delegates:** A delegate stores a type-safe reference to a method with a matching signature.
- **FuncActionPredicate:** Func returns a value, Action returns void, and Predicate<T> returns bool.

## [20_Events](20_Events/ReadMe.md)
- **Events:** An event lets a publisher notify subscribers while preventing outsiders from raising it.
- **EventHandler:** EventHandler<TEventArgs> follows the conventional sender plus event-data pattern.

## [21_ExtensionMethods_Yield](21_ExtensionMethods_Yield/ReadMe.md)
- **ExtensionMethods:** An extension method adds call syntax to an existing type without modifying that type.
- **Yield:** yield return creates a lazy sequence that produces one item at a time during enumeration.

## [22_LINQ_Basics](22_LINQ_Basics/ReadMe.md)
- **Queries:** Where filters, Select projects, and OrderBy sorts IEnumerable<T> values.
- **Grouping:** GroupBy collects values under keys; each group exposes Key and its elements.

## [23_Collection_Interfaces](23_Collection_Interfaces/ReadMe.md)
- **Enumerable:** IEnumerable<T> allows forward iteration without promising indexing or modification.
- **ReadOnlyInterfaces:** IReadOnlyList<T> exposes Count and an indexer without offering mutation methods.

## [24_PatternMatching](24_PatternMatching/ReadMe.md)
- **TypePatterns:** is tests a type and can bind a variable; switch expressions return values for matching arms.
- **RelationalPatterns:** Relational and logical patterns combine range checks with readable syntax.
- **Other patterns:** Property, positional, logical, and list patterns check object members, deconstructed values, conditions, and sequences.

## [25_MemoryManagement](25_MemoryManagement/ReadMe.md)
- **Disposal:** The GC reclaims managed memory, but IDisposable releases resources promptly.
- **SpanMemory:** Span<T> is a stack-confined view over contiguous memory; slicing avoids copying.

## [26_Reflection_Attributes](26_Reflection_Attributes/ReadMe.md)
- **Reflection:** Reflection inspects runtime Type metadata such as properties, methods, and constructors.
- **Attributes:** Attributes attach declarative metadata to code; reflection reads them at runtime.

## [27_Async_Multithreading_CPTricks](27_Async_Multithreading_CPTricks/ReadMe.md)
- **AsyncTasks and ConcurrentTasks:** Await asynchronous results without blocking; start independent tasks before combining them with Task.WhenAll.
- **ThreadsCancellation:** CancellationToken lets callers request cooperative cancellation; tasks must check or pass the token.
- **CPTricks:** Compare parallel CPU work with asynchronous I/O; combine shared results safely with Interlocked.

## [28_AccessModifiers](28_AccessModifiers/ReadMe.md)
- **AccessLevels:** public is visible everywhere; private stays in its declaring type; protected is visible to derived types.
- **Assemblies:** Project references make public types from another assembly available to a caller.

## [29_CompetitiveProgramming](29_CompetitiveProgramming/ReadMe.md)
- **FastInput:** A buffered integer scanner handles large whitespace-delimited inputs without token strings.
- **Algorithms and data structures:** Binary search, GCD, union-find, segment and Fenwick trees, heaps, primality, and string search.
- **Problem-solving techniques:** Graph traversal, shortest paths, max flow, subset DP, increasing subsequences, and sliding windows.

