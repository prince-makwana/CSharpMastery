using System;

internal class Program
{
    // ============ Type Definitions ============

    /// <summary>
    /// Base class: Vehicle with virtual methods.
    /// </summary>
    public class Vehicle
    {
        public string Make { get; set; } = "";
        public int Year { get; set; }

        public virtual void Start()
        {
            Console.WriteLine($"  [{Make} {Year}] Engine starting...");
        }

        public virtual int GetMaxSpeed()
        {
            return 100;
        }

        public override string ToString() => $"{Make} ({Year})";
    }

    /// <summary>
    /// Derived class: Car overriding Vehicle methods.
    /// </summary>
    public class Car : Vehicle
    {
        public int NumDoors { get; set; }

        public override void Start()
        {
            Console.WriteLine($"  [{Make}] Car engine starts smoothly");
        }

        public override int GetMaxSpeed() => 200;  // Faster than base

        public override string ToString() => $"{Make} Car with {NumDoors} doors ({Year})";
    }

    /// <summary>
    /// Another derived class: Motorcycle.
    /// </summary>
    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public override void Start()
        {
            Console.WriteLine($"  [{Make}] Motorcycle engine revs loudly");
        }

        public override int GetMaxSpeed() => 240;  // Very fast

        public override string ToString() => $"{Make} Motorcycle {(HasSidecar ? "with sidecar" : "solo")} ({Year})";
    }

    /// <summary>
    /// Sealed class: Cannot be inherited.
    /// </summary>
    public sealed class Bicycle
    {
        public string Type { get; set; } = "";

        public void Ride()
        {
            Console.WriteLine($"  Riding {Type}");
        }

        public override string ToString() => $"Bicycle ({Type})";
    }

    /// <summary>
    /// Base Animal class with abstract method.
    /// </summary>
    public abstract class Animal
    {
        public string Name { get; set; } = "";

        public virtual void Eat()
        {
            Console.WriteLine($"  {Name} is eating");
        }

        public abstract void Speak();
    }

    /// <summary>
    /// Dog class overriding abstract method.
    /// </summary>
    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"  {Name} says: Woof!");
        }
    }

    /// <summary>
    /// Cat class overriding abstract method.
    /// </summary>
    public class Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"  {Name} says: Meow!");
        }

        public override void Eat()
        {
            base.Eat();  // Call base, then add behavior
            Console.WriteLine($"  {Name} prefers fish");
        }
    }

    /// <summary>
    /// Base: PaymentMethod with abstract Process.
    /// </summary>
    public abstract class PaymentMethod
    {
        public abstract void Process(decimal amount);
    }

    /// <summary>
    /// Derived: CreditCard payment.
    /// </summary>
    public class CreditCard : PaymentMethod
    {
        public string CardNumber { get; set; } = "";

        public override void Process(decimal amount)
        {
            Console.WriteLine($"  Processing ${amount} via Credit Card ending in {CardNumber[^4..]}");
        }
    }

    /// <summary>
    /// Derived: PayPal payment.
    /// </summary>
    public class PayPal : PaymentMethod
    {
        public string Email { get; set; } = "";

        public override void Process(decimal amount)
        {
            Console.WriteLine($"  Processing ${amount} via PayPal ({Email})");
        }
    }

    /// <summary>
    /// Calculator demonstrating method overloading.
    /// </summary>
    public class Calculator
    {
        // Overload 1: int parameters
        public int Add(int a, int b)
        {
            Console.WriteLine($"  Add(int, int): {a} + {b}");
            return a + b;
        }

        // Overload 2: double parameters
        public double Add(double a, double b)
        {
            Console.WriteLine($"  Add(double, double): {a} + {b}");
            return a + b;
        }

        // Overload 3: three int parameters
        public int Add(int a, int b, int c)
        {
            Console.WriteLine($"  Add(int, int, int): {a} + {b} + {c}");
            return a + b + c;
        }
    }

    /// <summary>
    /// Base Shape class with virtual Area.
    /// </summary>
    public abstract class Shape
    {
        public abstract double Area();
    }

    /// <summary>
    /// Circle shape.
    /// </summary>
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public override double Area() => Math.PI * Radius * Radius;

        public override string ToString() => $"Circle (r={Radius:F2}, Area={Area():F2})";
    }

    /// <summary>
    /// Rectangle shape.
    /// </summary>
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public override double Area() => Width * Height;

        public override string ToString() => $"Rectangle ({Width}x{Height}, Area={Area():F2})";
    }

    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates inheritance and polymorphism with Vehicle hierarchy.
    /// Time Complexity: O(1) for method calls
    /// </summary>
    static void RunVehicleInheritanceDemo()
    {
        Console.WriteLine("\n=== Vehicle Inheritance Demo ===\n");

        Console.WriteLine("--- Creating Instances ---");
        var car = new Car { Make = "Toyota", Year = 2023, NumDoors = 4 };
        var motorcycle = new Motorcycle { Make = "Harley", Year = 2022, HasSidecar = false };

        Console.WriteLine($"car: {car}");
        Console.WriteLine($"motorcycle: {motorcycle}\n");

        Console.WriteLine("--- Inherited & Overridden Members ---");
        Console.WriteLine("car (inherited Make, Year):");
        Console.WriteLine($"  Make: {car.Make}, Year: {car.Year}");

        Console.WriteLine($"car (own property):");
        Console.WriteLine($"  NumDoors: {car.NumDoors}\n");

        Console.WriteLine("--- Virtual Method Calls (Polymorphism) ---");
        car.Start();
        motorcycle.Start();
        Console.WriteLine();

        Console.WriteLine("--- Polymorphic Array ---");
        Vehicle[] vehicles = [car, motorcycle];
        Console.WriteLine("Calling GetMaxSpeed() on each:");
        foreach (var v in vehicles)
        {
            int maxSpeed = v.GetMaxSpeed();
            Console.WriteLine($"  {v}: Max Speed = {maxSpeed} mph");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates virtual methods and runtime polymorphism.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunVirtualMethodsDemo()
    {
        Console.WriteLine("\n=== Virtual Methods & Dynamic Dispatch Demo ===\n");

        Console.WriteLine("--- Method Resolution ---");
        Console.WriteLine("Compile-time: Vehicle v = new Car()  (type Vehicle)");
        Console.WriteLine("Runtime: v.Start()  calls Car.Start()  (actual object type)\n");

        Vehicle v1 = new Car { Make = "Honda", Year = 2021 };
        Vehicle v2 = new Motorcycle { Make = "BMW", Year = 2022 };

        Console.WriteLine("--- Calling Same Method on Different Types ---");
        v1.Start();  // Calls Car.Start()
        v2.Start();  // Calls Motorcycle.Start()
        Console.WriteLine();

        Console.WriteLine("--- Benefits of Polymorphism ---");
        Console.WriteLine("✓ Write once, works with any subclass");
        Console.WriteLine("✓ Extensible: Add new subclasses without changing base code");
        Console.WriteLine("✓ Reduces coupling\n");
    }

    /// <summary>
    /// Demonstrates base keyword for calling parent implementation.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunBaseKeywordDemo()
    {
        Console.WriteLine("\n=== Base Keyword Demo ===\n");

        Console.WriteLine("--- Cat.Eat() Calls base.Eat() ---");
        var cat = new Cat { Name = "Whiskers" };
        cat.Eat();
        Console.WriteLine();

        Console.WriteLine("--- Call Flow ---");
        Console.WriteLine("1. cat.Eat()  (Cat override)");
        Console.WriteLine("2. base.Eat()  (Animal base)");
        Console.WriteLine("3. Console.WriteLine from base");
        Console.WriteLine("4. Additional logic in Cat override\n");
    }

    /// <summary>
    /// Demonstrates method overloading vs overriding.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunOverloadVsOverrideDemo()
    {
        Console.WriteLine("\n=== Overloading vs Overriding Demo ===\n");

        var calc = new Calculator();

        Console.WriteLine("--- Method Overloading (same name, different params) ---");
        int result1 = calc.Add(5, 3);
        Console.WriteLine($"  Result: {result1}\n");

        double result2 = calc.Add(5.5, 3.2);
        Console.WriteLine($"  Result: {result2:F2}\n");

        int result3 = calc.Add(1, 2, 3);
        Console.WriteLine($"  Result: {result3}\n");

        Console.WriteLine("--- Key Difference ---");
        Console.WriteLine("Overloading:  Same name, DIFFERENT parameters");
        Console.WriteLine("              Resolved at COMPILE-TIME");
        Console.WriteLine("              O(1) direct call\n");

        Console.WriteLine("Overriding:  Same signature, different subclass");
        Console.WriteLine("             Resolved at RUNTIME (VTable)");
        Console.WriteLine("             O(1) with pointer indirection\n");
    }

    /// <summary>
    /// Demonstrates sealed class preventing inheritance.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunSealedClassDemo()
    {
        Console.WriteLine("\n=== Sealed Class Demo ===\n");

        var bike = new Bicycle { Type = "Mountain" };
        Console.WriteLine($"Bicycle: {bike}");
        bike.Ride();
        Console.WriteLine();

        Console.WriteLine("--- Sealed Class Benefits ---");
        Console.WriteLine("✓ Prevents unwanted inheritance");
        Console.WriteLine("✓ Enables compiler optimization (no virtual calls needed)");
        Console.WriteLine("✓ Security: Enforce design contracts");
        Console.WriteLine();

        // public class MountainBike : Bicycle { }  // Compiler error – sealed class
        Console.WriteLine("Attempting to inherit from sealed Bicycle would cause: CS0509\n");
    }

    /// <summary>
    /// Demonstrates polymorphic collection and abstract methods.
    /// Time Complexity: O(n)
    /// </summary>
    static void RunPolymorphicCollectionDemo()
    {
        Console.WriteLine("\n=== Polymorphic Collection Demo ===\n");

        Console.WriteLine("--- Animal Hierarchy ---");
        Animal dog = new Dog { Name = "Rex" };
        Animal cat = new Cat { Name = "Mittens" };

        Console.WriteLine("dog.Speak():");
        dog.Speak();

        Console.WriteLine("cat.Speak():");
        cat.Speak();
        Console.WriteLine();

        Console.WriteLine("--- Collection of Base Type ---");
        Animal[] animals = [dog, cat];

        Console.WriteLine("Iterating through animals array:");
        foreach (var animal in animals)
        {
            Console.WriteLine($"  {animal.Name}:");
            animal.Speak();
            animal.Eat();
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Demonstrates payment processing with polymorphic dispatch.
    /// Time Complexity: O(n)
    /// </summary>
    static void RunPaymentProcessingDemo()
    {
        Console.WriteLine("\n=== Payment Processing Demo (Polymorphism) ===\n");

        var methods = new PaymentMethod[]
        {
            new CreditCard { CardNumber = "1234567890123456" },
            new PayPal { Email = "user@example.com" }
        };

        Console.WriteLine("--- Processing Payments ---");
        decimal amount = 99.99m;

        foreach (var method in methods)
        {
            method.Process(amount);
        }
        Console.WriteLine();

        Console.WriteLine("--- Key Benefit ---");
        Console.WriteLine("Add new payment methods without changing loop code");
        Console.WriteLine("Single Process() call works with any PaymentMethod subclass\n");
    }

    /// <summary>
    /// Demonstrates shapes and abstract methods.
    /// Time Complexity: O(n)
    /// </summary>
    static void RunShapePolymorphismDemo()
    {
        Console.WriteLine("\n=== Shape Polymorphism Demo ===\n");

        Circle circle = new Circle { Radius = 5 };
        Rectangle rect = new Rectangle { Width = 4, Height = 3 };

        Console.WriteLine($"circle: {circle}");
        Console.WriteLine($"rectangle: {rect}\n");

        Console.WriteLine("--- Polymorphic Area Calculation ---");
        Shape[] shapes = [circle, rect];

        double totalArea = 0;
        foreach (var shape in shapes)
        {
            Console.WriteLine($"  {shape}: Area = {shape.Area():F2}");
            totalArea += shape.Area();
        }

        Console.WriteLine($"Total area: {totalArea:F2}\n");
    }

    /// <summary>
    /// Demonstrates constructor chaining with base keyword.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunConstructorChainingDemo()
    {
        Console.WriteLine("\n=== Constructor Chaining Demo ===\n");

        var car = new Car { Make = "Ford", Year = 2023, NumDoors = 2 };

        Console.WriteLine("--- Initialization Order ---");
        Console.WriteLine("1. Base constructor (Vehicle) runs first");
        Console.WriteLine("2. Derived constructor (Car) runs second");
        Console.WriteLine("3. Properties initialized in order\n");

        Console.WriteLine($"Final car: {car}");
        Console.WriteLine($"  Make: {car.Make} (from Vehicle)");
        Console.WriteLine($"  Year: {car.Year} (from Vehicle)");
        Console.WriteLine($"  NumDoors: {car.NumDoors} (from Car)\n");
    }

    /// <summary>
    /// Demonstrates protected access modifier in inheritance.
    /// Time Complexity: O(1)
    /// </summary>
    static void RunProtectedAccessDemo()
    {
        Console.WriteLine("\n=== Protected Access Demo ===\n");

        Console.WriteLine("--- Access Levels ---");
        Console.WriteLine("public:     Accessible everywhere");
        Console.WriteLine("protected:  Accessible in this class + subclasses");
        Console.WriteLine("private:    Only in this class\n");

        var dog = new Dog { Name = "Buddy" };

        Console.WriteLine("dog.Speak()  (public method):");
        dog.Speak();

        Console.WriteLine("\nProtected members in Animal:");
        Console.WriteLine("  ✓ Visible to Dog (subclass)");
        Console.WriteLine("  ✗ Not visible externally\n");
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 08: Inheritance & Polymorphism              ║");
        Console.WriteLine("║  Virtual, Override, Sealed, Base, Overloading        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunVehicleInheritanceDemo();
        // RunVirtualMethodsDemo();
        // RunBaseKeywordDemo();
        // RunOverloadVsOverrideDemo();
        // RunSealedClassDemo();
        // RunPolymorphicCollectionDemo();
        // RunPaymentProcessingDemo();
        // RunShapePolymorphismDemo();
        // RunConstructorChainingDemo();
        // RunProtectedAccessDemo();

        // Run all demonstrations
        RunVehicleInheritanceDemo();
        RunVirtualMethodsDemo();
        RunBaseKeywordDemo();
        RunOverloadVsOverrideDemo();
        RunSealedClassDemo();
        RunPolymorphicCollectionDemo();
        RunPaymentProcessingDemo();
        RunShapePolymorphismDemo();
        RunConstructorChainingDemo();
        RunProtectedAccessDemo();

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 08 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
