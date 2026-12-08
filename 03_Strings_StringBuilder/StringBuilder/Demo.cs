namespace CSharpMastery.StringBuilder;

public static class Demo
{
    public static void Run()
    {
        var builder = new System.Text.StringBuilder();
        foreach (int number in new[] { 1, 2, 3 })
            builder.Append(number).Append(", ");
        Console.WriteLine(builder.ToString().TrimEnd(',', ' '));
    }

}