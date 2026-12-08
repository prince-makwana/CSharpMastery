namespace CSharpMastery.Inheritance;

public static class Demo
{
    public static void Run()
    {
        var cat = new Cat();
        Console.WriteLine(cat.Name);
    }
    private class Animal(string name)
    {
        public string Name { get; } = name;
    }

    private sealed class Cat() : Animal("Cat");
}