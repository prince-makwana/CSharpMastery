namespace CSharpMastery.Interfaces;

public static class Demo
{
    public static void Run()
    {
        IPrintable document = new Receipt();
        document.Print();
    }
    private interface IPrintable
    {
        void Print();
    }

    private sealed class Receipt : IPrintable
    {
        public void Print() => Console.WriteLine("Receipt");
    }
}