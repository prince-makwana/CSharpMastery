namespace CSharpMastery.Grouping;

public static class Demo
{
    public static void Run()
    {
        string[] words = ["ant", "ape", "bat"];
        foreach (var group in words.GroupBy(word => word[0]))
            Console.WriteLine($"{group.Key}: {group.Count()}");
    }

}