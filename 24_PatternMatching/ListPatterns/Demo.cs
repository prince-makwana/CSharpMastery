namespace CSharpMastery.ListPatterns;

public static class Demo
{
    public static void Run()
    {
        int[] values = [1, 2, 3, 4];
        string result = values switch
        {
            [1, 2, ..] => "Starts with 1, 2",
            [.., 3, 4] => "Ends with 3, 4",
            [] => "Empty",
            _ => "Other"
        };
        Console.WriteLine(result);
    }
}