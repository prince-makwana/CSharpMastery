namespace CSharpMastery.Tuples;

public static class Demo
{
    public static void Run()
    {
        (string name, int age) person = ("Ada", 36);
        var (name, age) = person;
        Console.WriteLine($"{name}: {age}");
    }

}