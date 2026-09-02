internal class Program
{
    // ============ Abstract Classes ============

    /// <summary>
    /// Abstract base class defining contract for all animals.
    /// Cannot instantiate directly; subclasses must implement abstract members.
    /// </summary>
    public abstract class Animal
    {
        // Concrete method (shared by all animals)
        public void Sleep()
        {
            Console.WriteLine($"  {Name} is sleeping... Zzz...");
        }

        // Abstract method – subclasses must implement
        public abstract void MakeSound();

        // Abstract property – subclasses must implement
        public abstract string Species { get; }

        // Regular property with auto-backing field
        public string Name { get; set; } = "";
    }

    /// <summary>
    /// Concrete Dog class implementing Animal abstract members.
    /// </summary>
    public class Dog : Animal
    {
        public override void MakeSound() => Console.WriteLine($"  {Name} says: Woof!");

        public override string Species => "Canis familiaris";
    }

    /// <summary>
    /// Concrete Cat class implementing Animal abstract members.
    /// </summary>
    public class Cat : Animal
    {
        public override void MakeSound() => Console.WriteLine($"  {Name} says: Meow!");

        public override string Species => "Felis catus";
    }

    /// <summary>
    /// Abstract Employee class with virtual and abstract methods.
    /// </summary>
    public abstract class Employee
    {
        public string Name { get; set; } = "";
        public decimal Salary { get; set; }

        // Virtual method – can be overridden
        public virtual void Work()
        {
            Console.WriteLine($"  {Name} is working...");
        }

        // Abstract method – must be overridden
        public abstract decimal CalculateBonus();

        public virtual void GetPaid()
        {
            Console.WriteLine($"  {Name} received ${Salary}");
        }
    }

    /// <summary>
    /// Manager class overriding Employee methods.
    /// </summary>
    public class Manager : Employee
    {
        public int TeamSize { get; set; }

        public override void Work()
        {
            Console.WriteLine($"  {Name} (Manager) is leading team of {TeamSize}");
        }

        public override decimal CalculateBonus() => Salary * 0.20m;  // 20% bonus
    }

    /// <summary>
    /// Developer class overriding Employee methods.
    /// </summary>
    public class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; } = "";

        public override void Work()
        {
            Console.WriteLine($"  {Name} (Developer) is coding in {ProgrammingLanguage}");
        }

        public override decimal CalculateBonus() => Salary * 0.10m;  // 10% bonus
    }

    // ============ Encapsulation Examples ============

    /// <summary>
    /// BankAccount demonstrating encapsulation with private fields and public API.
    /// Time Complexity: O(1)
    /// </summary>
    public class BankAccount
    {
        // Private: Only accessible within this class
        private decimal _balance;
        private List<string> _transactionLog = new();

        // Public: External API
        public string AccountNumber { get; init; }  // Init-only property

        // Encapsulated balance access
        public decimal GetBalance() => _balance;

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive");
            _balance += amount;
            _transactionLog.Add($"Deposit: +${amount}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive");
            if (amount > _balance) throw new InvalidOperationException("Insufficient funds");
            _balance -= amount;
            _transactionLog.Add($"Withdraw: -${amount}");
        }

        public IReadOnlyList<string> GetTransactionLog() => _transactionLog.AsReadOnly();
    }

    /// <summary>
    /// Student class using init-only properties (C# 9.0+).
    /// Immutable after initialization.
    /// </summary>
    public class Student
    {
        // Init-only: Can only be set during object initialization
        public string Name { get; init; }
        public int StudentId { get; init; }

        // Regular property: Mutable
        public double GPA { get; set; }

        public override string ToString() => $"{Name} (ID: {StudentId}, GPA: {GPA:F2})";
    }

    /// <summary>
    /// Product class with validation in property setters.
    /// </summary>
    public class Product
    {
        private string _name;
        private decimal _price;

        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name required") : value;
        }

        public decimal Price
        {
            get => _price;
            set => _price = value < 0 ? throw new ArgumentException("Price must be non-negative") : value;
        }

        public Product(string name, decimal price)
        {
            Name = name;      // Uses setter validation
            Price = price;    // Uses setter validation
        }

        public override string ToString() => $"{Name}: ${Price:F2}";
    }

    /// <summary>
    /// Rectangle with computed property.
    /// </summary>
    public class Rectangle
    {
        public double Width { get; set; }
        public double Height { get; set; }

        // Computed property – no backing field
        public double Area => Width * Height;

        public double Perimeter => 2 * (Width + Height);

        public override string ToString() => $"{Width}x{Height} (Area: {Area:F2})";
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates abstract classes and abstract member implementation.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunAbstractClassDemo()
    {
        Console.WriteLine("\n=== Abstract Classes Demo ===\n");

        Console.WriteLine("--- Creating Concrete Instances ---");
        Animal dog = new Dog { Name = "Rex" };
        Animal cat = new Cat { Name = "Whiskers" };

        // Cannot instantiate abstract class
        // Animal animal = new Animal();  // Compiler error

        Console.WriteLine($"dog.Name: {dog.Name}, dog.Species: {dog.Species}");
        Console.WriteLine($"cat.Name: {cat.Name}, cat.Species: {cat.Species}\n");

        Console.WriteLine("--- Calling Abstract Methods ---");
        dog.MakeSound();
        cat.MakeSound();
        Console.WriteLine();

        Console.WriteLine("--- Calling Concrete Methods ---");
        dog.Sleep();
        cat.Sleep();
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates virtual methods and polymorphism.
    /// Time Complexity: O(1) for virtual dispatch (VTable lookup)
    /// </summary>
    static void RunVirtualMethodsDemo()
    {
        Console.WriteLine("\n=== Virtual Methods & Polymorphism Demo ===\n");

        Console.WriteLine("--- Polymorphic Behavior ---");
        Employee emp1 = new Manager { Name = "Alice", Salary = 100000, TeamSize = 5 };
        Employee emp2 = new Developer { Name = "Bob", Salary = 80000, ProgrammingLanguage = "C#" };

        Console.WriteLine("emp1 (Manager):");
        emp1.Work();
        Console.WriteLine($"Bonus: ${emp1.CalculateBonus():F2}\n");

        Console.WriteLine("emp2 (Developer):");
        emp2.Work();
        Console.WriteLine($"Bonus: ${emp2.CalculateBonus():F2}\n");

        Console.WriteLine("--- Calling Shared Method ---");
        emp1.GetPaid();
        emp2.GetPaid();
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates encapsulation with private fields and public API.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunEncapsulationDemo()
    {
        Console.WriteLine("\n=== Encapsulation Demo ===\n");

        var account = new BankAccount { AccountNumber = "123456" };
        Console.WriteLine($"Account: {account.AccountNumber}");
        Console.WriteLine($"Initial Balance: ${account.GetBalance()}\n");

        Console.WriteLine("--- Deposit ---");
        account.Deposit(1000);
        Console.WriteLine($"After deposit: ${account.GetBalance()}\n");

        Console.WriteLine("--- Withdraw ---");
        account.Withdraw(300);
        Console.WriteLine($"After withdrawal: ${account.GetBalance()}\n");

        Console.WriteLine("--- Transaction Log (Read-Only) ---");
        var log = account.GetTransactionLog();
        Console.WriteLine("Transactions:");
        foreach (string transaction in log)
        {
            Console.WriteLine($"  {transaction}");
        }
        Console.WriteLine();

        Console.WriteLine("--- Attempting Invalid Operations ---");
        try
        {
            account.Withdraw(10000);  // More than balance
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}");
        }

        try
        {
            account.Deposit(-50);  // Negative amount
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates init-only properties (C# 9.0+).
    /// Time Complexity: O(1)
    /// </summary>
    static void RunInitOnlyPropertiesDemo()
    {
        Console.WriteLine("\n=== Init-Only Properties Demo (C# 9.0+) ===\n");

        // Initialize object
        var student = new Student { Name = "Charlie", StudentId = 1001, GPA = 3.85 };
        Console.WriteLine($"Created: {student}\n");

        // Can modify mutable properties
        student.GPA = 3.9;
        Console.WriteLine($"After GPA update: {student}\n");

        // Cannot modify init-only properties (would cause compiler error)
        // student.Name = "David";  // Compiler error – init-only
        // student.StudentId = 1002;  // Compiler error – init-only

        Console.WriteLine("--- Init-Only Property Benefits ---");
        Console.WriteLine("✓ Immutable after initialization");
        Console.WriteLine("✓ Value-based equality by default");
        Console.WriteLine("✓ Thread-safe (no mutations)\n");
    }

    /// <summary>
    /// Demonstrates property validation in getters/setters.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunPropertyValidationDemo()
    {
        Console.WriteLine("\n=== Property Validation Demo ===\n");

        Console.WriteLine("--- Creating Product with Validation ---");
        var product = new Product("Laptop", 999.99m);
        Console.WriteLine($"Created: {product}\n");

        Console.WriteLine("--- Attempting Invalid Values ---");
        try
        {
            var p1 = new Product("", 100);  // Empty name
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}");
        }

        try
        {
            var p2 = new Product("Phone", -500);  // Negative price
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }

        Console.WriteLine("--- Validation Enforced on Setter ---");
        try
        {
            product.Price = -50;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Error: {ex.Message}\n");
        }
    }

    /// <summary>
    /// Demonstrates computed properties.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunComputedPropertiesDemo()
    {
        Console.WriteLine("\n=== Computed Properties Demo ===\n");

        var rect = new Rectangle { Width = 5, Height = 3 };
        Console.WriteLine($"Rectangle: {rect}");
        Console.WriteLine($"Area: {rect.Area} sq units  (computed on demand)");
        Console.WriteLine($"Perimeter: {rect.Perimeter} units  (computed on demand)\n");

        Console.WriteLine("--- Benefits ---");
        Console.WriteLine("✓ No backing field needed");
        Console.WriteLine("✓ Calculation on access (always current)");
        Console.WriteLine("✓ Read-only semantics\n");
    }

    /// <summary>
    /// Demonstrates access modifiers and information hiding.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunAccessModifiersDemo()
    {
        Console.WriteLine("\n=== Access Modifiers Demo ===\n");

        Console.WriteLine("--- Access Levels ---");
        Console.WriteLine("public:     Accessible everywhere");
        Console.WriteLine("internal:   Visible within same assembly only");
        Console.WriteLine("protected:  Visible in this class + subclasses");
        Console.WriteLine("private:    Visible in this class only\n");

        Console.WriteLine("--- Practical Example ---");
        Console.WriteLine("BankAccount class:");
        Console.WriteLine("  private _balance     (hidden implementation)");
        Console.WriteLine("  private _transactionLog (hidden implementation)");
        Console.WriteLine("  public AccountNumber (public API)");
        Console.WriteLine("  public GetBalance()  (public API)");
        Console.WriteLine("  public Deposit()     (public API)\n");

        var account = new BankAccount { AccountNumber = "987654" };
        // account._balance = 999999;  // Error – private
        // account._transactionLog.Add("Hack");  // Error – private

        account.Deposit(500);  // OK – public API
        Console.WriteLine($"Balance: ${account.GetBalance()}\n");
    }

    /// <summary>
    /// Demonstrates sealed override preventing further overrides.
    /// </summary>
    static void RunSealedMethodDemo()
    {
        Console.WriteLine("\n=== Sealed Methods Demo ===\n");

        Console.WriteLine("--- GetPaid is Sealed ---");
        var emp = new Manager { Name = "Diana", Salary = 120000 };
        emp.GetPaid();

        Console.WriteLine("\nIn Employee class:");
        Console.WriteLine("  public sealed virtual void GetPaid()");
        Console.WriteLine("  {");
        Console.WriteLine("      Console.WriteLine($\"{Name} received ${Salary}\");");
        Console.WriteLine("  }");
        Console.WriteLine("\nManager cannot override GetPaid() due to 'sealed'\n");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 07: Encapsulation & Abstraction             ║");
        Console.WriteLine("║  Access Modifiers, Init-Only, Abstract Classes       ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunAbstractClassDemo();
        // RunVirtualMethodsDemo();
        // RunEncapsulationDemo();
        // RunInitOnlyPropertiesDemo();
        // RunPropertyValidationDemo();
        // RunComputedPropertiesDemo();
        // RunAccessModifiersDemo();
        // RunSealedMethodDemo();

        // Run all demonstrations
        RunAbstractClassDemo();
        RunVirtualMethodsDemo();
        RunEncapsulationDemo();
        RunInitOnlyPropertiesDemo();
        RunPropertyValidationDemo();
        RunComputedPropertiesDemo();
        RunAccessModifiersDemo();
        RunSealedMethodDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 07 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
