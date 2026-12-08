namespace CSharpMastery.FuncActionPredicate;

public static class Demo
{
    public static void Run()
    {
        Func<int, int> square = value => value * value;
        Action<int> print = Console.WriteLine;
        Predicate<int> even = value => value % 2 == 0;
        if (even(4)) print(square(4));
    }

}