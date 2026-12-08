namespace CSharpMastery.ControlFlow;

public static class Demo
{
    public static void Run()
    {
        for (int index = 0; index < 3; index++)
        {
            if (index == 1) continue;
            Console.WriteLine(index switch { 0 => "first", _ => "last" });
        }
    }

}