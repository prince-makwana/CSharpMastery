namespace CSharpMastery.ClassesObjects;

public static class Demo
{
    public static void Run()
    {
        var person = new Person("Ada");
        var alias = person;
        alias.Name = "Grace";
        Console.WriteLine(person.Name);
    }
    private sealed class Person(string name)
    {
        public string Name { get; set; } = name;
    }
}