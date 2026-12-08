namespace CSharpMastery.Abstraction;

public static class Demo
{
    public static void Run()
    {
        IMessage message = new Greeting();
        Console.WriteLine(message.Text());
    }
    private interface IMessage
    {
        string Text();
    }

    private sealed class Greeting : IMessage
    {
        public string Text() => "Hello";
    }
}