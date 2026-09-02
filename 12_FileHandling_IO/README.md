# Project 12: File Handling & IO

## Overview
File Handling and I/O operations are essential for reading/writing data to disk. This project covers `File`, `FileInfo`, `Directory`, `StreamReader`, `StreamWriter`, `Path.Combine`, and async file I/O patterns. Critical for data persistence, logging, and building file-based applications.

---

## 1. File Class (Static Methods)

### Overview
`System.IO.File` provides static methods for file operations. Each call opens, operates, and closes the file.

```csharp
// Read entire file as string
string content = File.ReadAllText("file.txt");

// Write entire file
File.WriteAllText("file.txt", "Hello World");

// Read lines into array
string[] lines = File.ReadAllLines("file.txt");

// Append text to file
File.AppendAllText("file.txt", "Additional line\n");
```

**Time Complexity:**
- `ReadAllText(path)`: O(n) where n = file size (reads entire file)
- `WriteAllText(path, text)`: O(m) where m = text length
- `ReadAllLines(path)`: O(n) – reads and splits by newline
- `AppendAllText(path, text)`: O(n + m) – reads file, appends, writes back

### File Operations
```csharp
// Check existence
bool exists = File.Exists("file.txt");  // O(1)

// Delete
File.Delete("file.txt");  // O(1)

// Copy
File.Copy("source.txt", "dest.txt", overwrite: true);  // O(n)

// Move
File.Move("old.txt", "new.txt", overwrite: true);  // O(n)

// Get attributes
var attrs = File.GetAttributes("file.txt");  // O(1)
```

**All O(1) except read/copy/move which are O(n)**

---

## 2. FileInfo Class (Instance Methods)

### Overview
`FileInfo` wraps a single file path, caching metadata. Better for multiple operations on same file.

```csharp
var fileInfo = new FileInfo("file.txt");

// Properties (cached from first access)
Console.WriteLine(fileInfo.Length);        // O(1) after creation
Console.WriteLine(fileInfo.LastWriteTime); // O(1)
Console.WriteLine(fileInfo.IsReadOnly);    // O(1) – cached

// Refresh to get current values
fileInfo.Refresh();  // O(1) – re-reads file metadata
Console.WriteLine(fileInfo.Length);  // Updated
```

### FileInfo vs File
```csharp
// File (static) – Each call reopens file metadata
for (int i = 0; i < 1000; i++)
	long size = File.GetAttributes("file.txt").Length;  // Returns FileAttributes, not FileInfo

// FileInfo – Metadata cached after first access, faster for repeated ops
var fi = new FileInfo("file.txt");
for (int i = 0; i < 1000; i++)
	long size = fi.Length;  // Cached, very fast
```

**FileInfo is more efficient for multiple operations on same file**

---

## 3. Directory Operations

### Directory Class (Static)
```csharp
// Create
Directory.CreateDirectory(@"C:\MyFolder\SubFolder");  // O(1)

// Check existence
bool exists = Directory.Exists(@"C:\MyFolder");  // O(1)

// Get files
string[] files = Directory.GetFiles(@"C:\MyFolder");  // O(n)
string[] filesPattern = Directory.GetFiles(@"C:\MyFolder", "*.txt");  // O(n)

// Get subdirectories
string[] dirs = Directory.GetDirectories(@"C:\MyFolder");  // O(n)

// Enumerate (lazy, C# 7.0+)
IEnumerable<string> allFiles = Directory.EnumerateFiles(@"C:\MyFolder", "*", SearchOption.AllDirectories);  // O(n) lazy
```

**Time Complexity:**
- Create: O(1) – creates single directory
- List: O(n) – reads all entries
- Enumerate: O(n) lazy – yields items one at a time

---

## 4. Path Utility Class

### Path.Combine
Safely joins path components (handles separators correctly).

```csharp
string path = Path.Combine(@"C:\Users", "Alice", "Documents", "file.txt");
// Result: C:\Users\Alice\Documents\file.txt

// On Linux: /home/alice/Documents/file.txt (automatic separator)
```

**Time Complexity:** O(k) where k = number of path components

### Path Methods
```csharp
string fullPath = @"C:\Users\Alice\Documents\file.txt";

string directory = Path.GetDirectoryName(fullPath);  // C:\Users\Alice\Documents (O(n))
string filename = Path.GetFileName(fullPath);        // file.txt (O(n))
string extension = Path.GetExtension(fullPath);      // .txt (O(n))
string nameWithoutExt = Path.GetFileNameWithoutExtension(fullPath);  // file (O(n))
string root = Path.GetPathRoot(fullPath);            // C:\ (O(n))

// Get temp paths
string tempFile = Path.GetTempFileName();  // Creates unique file in temp (O(1))
string tempDir = Path.GetTempPath();       // Gets temp directory path (O(1))
```

---

## 5. StreamReader & StreamWriter

### StreamReader (Reading Text)
```csharp
using (var reader = new StreamReader("file.txt"))
{
	string line;
	while ((line = reader.ReadLine()) != null)  // O(m) where m = line length
	{
		Console.WriteLine(line);
	}
}
```

**Time Complexity:**
- `ReadLine()`: O(m) where m = line length
- `ReadToEnd()`: O(n) reads entire stream

### StreamWriter (Writing Text)
```csharp
using (var writer = new StreamWriter("file.txt"))
{
	writer.WriteLine("Hello");  // O(m) where m = text length
	writer.WriteLine("World");
}  // Flush() called automatically on Dispose()
```

**Time Complexity:**
- `WriteLine()`: O(m) where m = line length
- Buffered writes are more efficient than direct File.AppendAllText

### Advantages Over File Class
- **Streaming:** Process large files without loading entirely in memory
- **Buffering:** More efficient than repeated File.AppendAllText
- **Encoding:** Control text encoding (UTF-8, ASCII, etc.)

---

## 6. Async File I/O

### Async Methods
```csharp
public async Task ProcessFileAsync()
{
	// Async read: O(n) but doesn't block thread
	string content = await File.ReadAllTextAsync("file.txt");

	// Async write
	await File.WriteAllTextAsync("file.txt", "New content");

	// Async lines
	string[] lines = await File.ReadAllLinesAsync("file.txt");
}
```

### async/await with Streams
```csharp
public async Task ProcessStreamAsync()
{
	using (var reader = new StreamReader("large.txt"))
	{
		string line;
		while ((line = await reader.ReadLineAsync()) != null)
		{
			Process(line);  // Doesn't block other operations
		}
	}
}
```

**Benefits:**
- **Non-blocking:** Doesn't freeze UI or other tasks
- **Scalable:** Can handle many concurrent file operations
- **Same time complexity:** O(n) but doesn't block thread

---

## 7. Binary Files

### BinaryReader & BinaryWriter
```csharp
// Writing binary
using (var writer = new BinaryWriter(File.Create("data.bin")))
{
	writer.Write(42);           // int
	writer.Write("Alice");      // string
	writer.Write(3.14);         // double
}

// Reading binary
using (var reader = new BinaryReader(File.OpenRead("data.bin")))
{
	int number = reader.ReadInt32();   // O(4) – bytes for int
	string name = reader.ReadString(); // O(m) – length prefix + chars
	double pi = reader.ReadDouble();   // O(8)
}
```

**Time Complexity:** O(k) where k = bytes read/written

---

## 8. Exception Handling Patterns

### File Operations with Error Handling
```csharp
public string ReadFileContent(string path)
{
	try
	{
		return File.ReadAllText(path);
	}
	catch (FileNotFoundException ex)
	{
		Console.WriteLine($"File not found: {path}");
		return null;
	}
	catch (UnauthorizedAccessException ex)
	{
		Console.WriteLine("Access denied");
		return null;
	}
	catch (IOException ex)
	{
		Console.WriteLine("I/O error");
		return null;
	}
}
```

---

## 9. Time Complexity Summary

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| File.Exists | O(1) | Metadata lookup |
| File.ReadAllText | O(n) | n = file size |
| File.WriteAllText | O(m) | m = text length |
| File.ReadAllLines | O(n) | n = file size |
| File.Copy | O(n) | n = file size (block-by-block) |
| File.Move | O(n) | Depends on filesystem (typically O(1) on same drive) |
| FileInfo.Length | O(1) | Cached after creation/Refresh() |
| Directory.GetFiles | O(n) | n = entries returned |
| Directory.EnumerateFiles | O(n) lazy | Yields items one by one |
| StreamReader.ReadLine | O(m) | m = line length |
| Path.Combine | O(k) | k = path components |
| Path.GetFileName | O(n) | n = path length |

---

## 10. Best Practices

### ✅ DO
1. **Use `Path.Combine`** – Handles separators correctly
2. **Use `using` statements** – Automatic resource cleanup
3. **Validate paths** – Check `Path.IsPathRooted`, `File.Exists`
4. **Async I/O** – For UI/server applications
5. **Stream large files** – Don't load entire file in memory
6. **Separate concerns** – File I/O in dedicated methods

### ❌ DON'T
1. **Use string concatenation for paths** – Use `Path.Combine`
2. **Hardcode file paths** – Use configuration or parameters
3. **Ignore exceptions** – Handle `FileNotFoundException`, `UnauthorizedAccessException`
4. **Leave files open** – Always use `using` or `Dispose()`
5. **Assume permissions** – Always handle access errors

---

## 11. Interview Tips

1. **File vs FileInfo:** File = static, reopens metadata each time; FileInfo = instance, caches metadata
2. **Streaming:** Use for large files to avoid loading entire file in memory
3. **Async I/O:** Essential for responsive applications (don't block UI thread)
4. **Path.Combine:** Always use for cross-platform compatibility
5. **Using statements:** Guarantee resource cleanup (files, streams)
6. **Exception handling:** FileNotFoundException, UnauthorizedAccessException are common
7. **Performance:** Batch operations (WriteAllText) vs streaming writes (StreamWriter)

---

## References
- [File Class](https://docs.microsoft.com/en-us/dotnet/api/system.io.file)
- [FileInfo Class](https://docs.microsoft.com/en-us/dotnet/api/system.io.fileinfo)
- [Directory Class](https://docs.microsoft.com/en-us/dotnet/api/system.io.directory)
- [StreamReader/StreamWriter](https://docs.microsoft.com/en-us/dotnet/api/system.io.streamreader)
- [File I/O Best Practices](https://docs.microsoft.com/en-us/dotnet/standard/io/file-and-stream-io)
