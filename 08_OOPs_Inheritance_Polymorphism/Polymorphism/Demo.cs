namespace CSharpMastery.Polymorphism;

public static class Demo
{
    public static void Run()
    {
        Animal animal = new Dog();
        Console.WriteLine(animal.Speak());
    }
    private abstract class Animal
    {
        public abstract string Speak();
    }

    private sealed class Dog : Animal
    {
        public override string Speak() => "Woof";
    }
}