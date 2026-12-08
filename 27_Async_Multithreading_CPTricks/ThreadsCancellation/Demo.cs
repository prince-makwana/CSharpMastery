namespace CSharpMastery.ThreadsCancellation;

public static class Demo
{
    public static async Task Run()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        try
        {
            await Task.Run(() =>
            {
                source.Token.ThrowIfCancellationRequested();
                return 1;
            }, source.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Cancelled");
        }
    }

}