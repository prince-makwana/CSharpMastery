# 12_FileHandling_IO

Run with `dotnet run --project 12_FileHandling_IO\12_FileHandling_IO.csproj`. In Program.cs, comment the active call and uncomment exactly one other call to switch demos. Examples below are the statements inside each library's Demo.Run method; any required helpers are shown after them.

## Files
- File APIs read and write entire files conveniently; choose an explicit path and encoding when needed.
- Combine path segments with Path.Combine; use a temporary file for demos and clean it in finally.
- Example (the runnable demo):
```csharp
string path = Path.GetTempFileName(); try { File.WriteAllText(path, "hello"); Console.WriteLine(File.ReadAllText(path)); } finally { File.Delete(path); }
```

## Streams
- Streams process bytes incrementally, which is useful for large files or network data.
- using disposes a stream even when an exception occurs; StreamReader and StreamWriter adapt bytes to text.
- Example (the runnable demo):
```csharp
using var stream = new MemoryStream(); using (var writer = new StreamWriter(stream, leaveOpen: true)) { writer.Write("stream text"); } stream.Position = 0; using var reader = new StreamReader(stream); Console.WriteLine(reader.ReadToEnd());
```

