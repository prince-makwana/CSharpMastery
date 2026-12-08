namespace CSharpMastery.TryCatch;

public static class Demo
{
    public static void Run()
    {
        try
        {
            int value = int.Parse("12x");
            Console.WriteLine(value);
        }
        catch (FormatException error)
        {
            Console.WriteLine(error.Message);
        }
        finally
        {
            Console.WriteLine("Parsing finished");
        }
    }

}