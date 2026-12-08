namespace CSharpMastery.RelationalPatterns;

public static class Demo
{
    public static void Run()
    {
        int score = 82;
        string grade = score switch
        {
            >= 90 => "A",
            >= 70 and < 90 => "B",
            _ => "C"
        };
        Console.WriteLine(grade);
    }
}