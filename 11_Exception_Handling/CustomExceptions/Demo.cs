namespace CSharpMastery.CustomExceptions;

public static class Demo
{
    public static void Run()
    {
        try
        {
            throw new QuotaExceededException("Limit reached");
        }
        catch (QuotaExceededException error)
        {
            Console.WriteLine(error.Message);
        }
    }
    private sealed class QuotaExceededException(string message) : Exception(message);
}