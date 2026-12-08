# 04_Arrays_Matrices

Run with `dotnet run --project 04_Arrays_Matrices\04_Arrays_Matrices.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Arrays
- An array has a fixed length, zero-based indexes, and elements of one type.
- Length gives its size; Array.Sort mutates the original array. Use a List<T> when the collection must grow.
- Example (the runnable demo):
```csharp
int[] scores = [8, 3, 5]; Array.Sort(scores); Console.WriteLine($"Min: {scores[0]}, count: {scores.Length}");
```

## Matrices
- A rectangular T[,] array stores rows and columns with GetLength(dimension).
- A jagged T[][] array can have different row lengths; check both indexes before access.
- Example (the runnable demo):
```csharp
int[,] grid = { { 1, 2 }, { 3, 4 } }; for (int row = 0; row < grid.GetLength(0); row++) Console.WriteLine($"Row {row}: {grid[row, 0] + grid[row, 1]}");
```

