namespace CSharpMastery.AbstractClasses;

public static class Demo
{
    public static void Run()
    {
        Shape shape = new Square(3);
        Console.WriteLine(shape.Area());
    }
    private abstract class Shape
    {
        public abstract double Area();
    }

    private sealed class Square(double side) : Shape
    {
        public override double Area() => side * side;
    }
}