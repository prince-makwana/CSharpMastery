// 24_PatternMatching examples
using System;

class Program
{
    static void Main()
    {
        // Type pattern
        object obj = "Hello World";
        if (obj is string s)
            Console.WriteLine($"String with length {s.Length}");

        // Property pattern (using a struct)
        var point = new Point(3, 4);
        if (point is Point { X: var x, Y: > 0 })
            Console.WriteLine($"Point X={x}, Y positive");

        // Positional pattern (record)
        var person = new Person("Alice", 30);
        if (person is Person(var name, var age) && age >= 18)
            Console.WriteLine($"{name} is adult");

        // Relational pattern
        int number = 15;
        if (number is > 10 and < 20)
            Console.WriteLine($"{number} is between 10 and 20");

        // Logical pattern using not
        if (obj is not null)
            Console.WriteLine("obj is not null");
    }
}

record Person(string Name, int Age);
record struct Point(int X, int Y);
