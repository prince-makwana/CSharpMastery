namespace CSharpMastery.EventHandler;

public static class Demo
{
    public static void Run()
    {
        var alarm = new Alarm();
        alarm.Rang += (_, args) => Console.WriteLine(args.Message);
        alarm.Ring();
    }
    private sealed class Alarm
    {
        public event EventHandler<MessageEventArgs>? Rang;
        public void Ring() => Rang?.Invoke(this, new MessageEventArgs("Time is up"));
    }

    private sealed class MessageEventArgs(string message) : EventArgs
    {
        public string Message { get; } = message;
    }
}