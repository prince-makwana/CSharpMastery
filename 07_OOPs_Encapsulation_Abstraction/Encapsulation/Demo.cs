namespace CSharpMastery.Encapsulation;

public static class Demo
{
    public static void Run()
    {
        var wallet = new Wallet();
        wallet.Deposit(10);
        Console.WriteLine(wallet.Balance);
    }
    private sealed class Wallet
    {
        public decimal Balance { get; private set; }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
        }
    }
}