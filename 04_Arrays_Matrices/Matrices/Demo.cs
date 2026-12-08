namespace CSharpMastery.Matrices;

public static class Demo
{
    public static void Run()
    {
        int[,] grid = { { 1, 2 }, { 3, 4 } };
        for (int row = 0; row < grid.GetLength(0); row++)
            Console.WriteLine($"Row {row}: {grid[row, 0] + grid[row, 1]}");
    }

}