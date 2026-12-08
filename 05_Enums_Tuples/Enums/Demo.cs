namespace CSharpMastery.Enums;

public static class Demo
{
    public static void Run()
    {
        Status state = Status.Ready;
        Console.WriteLine($"{state} = {(int)state}");
    }
    private enum Status { Waiting, Ready, Done }
}