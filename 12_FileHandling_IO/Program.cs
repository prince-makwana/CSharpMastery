using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

internal class Program
{
    // ============ Demonstration Methods ============

    /// <summary>
    /// Demonstrates File class static methods for basic operations.
    /// Time Complexity: O(n) for file read/write, O(1) for Exists/Delete
    /// </summary>
    static void RunFileClassDemo()
    {
        Console.WriteLine("\n=== File Class (Static Methods) Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "test.txt");
        string backupFile = Path.Combine(testDir, "backup.txt");

        try
        {
            // Create directory
            Directory.CreateDirectory(testDir);
            Console.WriteLine($"Created directory: {testDir}\n");

            // WriteAllText: O(m) where m = text length
            Console.WriteLine("--- File.WriteAllText (O(m)) ---");
            string content = "Hello World\nLine 2\nLine 3";
            File.WriteAllText(testFile, content);
            Console.WriteLine($"Wrote text to: {testFile}");
            Console.WriteLine($"Content length: {content.Length} characters\n");

            // Exists: O(1) – metadata lookup
            Console.WriteLine("--- File.Exists (O(1)) ---");
            bool exists = File.Exists(testFile);
            Console.WriteLine($"File exists: {exists}\n");

            // ReadAllText: O(n) – must read entire file
            Console.WriteLine("--- File.ReadAllText (O(n)) ---");
            string readContent = File.ReadAllText(testFile);
            Console.WriteLine($"Read {readContent.Length} characters");
            Console.WriteLine($"Content preview: {readContent.Substring(0, Math.Min(30, readContent.Length))}...\n");

            // ReadAllLines: O(n) – reads and splits by newline
            Console.WriteLine("--- File.ReadAllLines (O(n)) ---");
            string[] lines = File.ReadAllLines(testFile);
            Console.WriteLine($"File has {lines.Length} lines:");
            foreach (string line in lines)
                Console.WriteLine($"  {line}");
            Console.WriteLine();

            // AppendAllText: O(n + m) – reads, appends, writes back
            Console.WriteLine("--- File.AppendAllText (O(n + m)) ---");
            File.AppendAllText(testFile, "\nLine 4 (appended)");
            Console.WriteLine("Appended new line\n");

            // Copy: O(n) – copies entire file
            Console.WriteLine("--- File.Copy (O(n)) ---");
            File.Copy(testFile, backupFile, overwrite: true);
            Console.WriteLine($"Copied {testFile} to {backupFile}\n");

            // Delete: O(1)
            Console.WriteLine("--- File.Delete (O(1)) ---");
            File.Delete(backupFile);
            Console.WriteLine($"Deleted {backupFile}\n");
        }
        finally
        {
            // Cleanup
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates FileInfo class for operations on single file.
    /// Better for multiple operations on same file (cached metadata).
    /// Time Complexity: O(1) for property access after creation
    /// </summary>
    static void RunFileInfoDemo()
    {
        Console.WriteLine("\n=== FileInfo Class Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "fileinfo_test.txt");

        try
        {
            Directory.CreateDirectory(testDir);

            // Create file
            File.WriteAllText(testFile, "This is test content for FileInfo\n");

            Console.WriteLine("--- FileInfo Creation & Properties ---");
            var fileInfo = new FileInfo(testFile);
            Console.WriteLine($"Name: {fileInfo.Name}");
            Console.WriteLine($"DirectoryName: {fileInfo.DirectoryName}");
            Console.WriteLine($"Length: {fileInfo.Length} bytes (O(1) - cached)");
            Console.WriteLine($"Exists: {fileInfo.Exists} (O(1))");
            Console.WriteLine($"CreationTime: {fileInfo.CreationTime}");
            Console.WriteLine($"LastWriteTime: {fileInfo.LastWriteTime}");
            Console.WriteLine($"IsReadOnly: {fileInfo.IsReadOnly}\n");

            // FileInfo vs File comparison
            Console.WriteLine("--- FileInfo Advantages ---");
            Console.WriteLine("FileInfo caches metadata after creation");
            Console.WriteLine("Multiple property accesses don't re-read file:");
            for (int i = 0; i < 3; i++)
                Console.WriteLine($"  Access {i + 1}: Length = {fileInfo.Length} (O(1))");
            Console.WriteLine();

            // Refresh to get current values
            Console.WriteLine("--- FileInfo.Refresh() ---");
            File.AppendAllText(testFile, "More content\n");
            Console.WriteLine("File was modified externally");
            Console.WriteLine($"Cached Length: {fileInfo.Length}");
            fileInfo.Refresh();  // Re-read metadata from file
            Console.WriteLine($"After Refresh(): {fileInfo.Length}\n");
        }
        finally
        {
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates Directory operations.
    /// Time Complexity: O(n) for GetFiles/GetDirectories
    /// </summary>
    static void RunDirectoryDemo()
    {
        Console.WriteLine("\n=== Directory Operations Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery", "DirTest");
        string subDir = Path.Combine(testDir, "SubFolder");

        try
        {
            // CreateDirectory: O(1)
            Console.WriteLine("--- Directory.CreateDirectory (O(1)) ---");
            Directory.CreateDirectory(subDir);
            Console.WriteLine($"Created directory structure: {subDir}\n");

            // Create some test files
            File.WriteAllText(Path.Combine(testDir, "file1.txt"), "content");
            File.WriteAllText(Path.Combine(testDir, "file2.txt"), "content");
            File.WriteAllText(Path.Combine(testDir, "readme.md"), "content");
            File.WriteAllText(Path.Combine(subDir, "file3.txt"), "content");

            // GetFiles: O(n) – n = number of files found
            Console.WriteLine("--- Directory.GetFiles (O(n)) ---");
            string[] allFiles = Directory.GetFiles(testDir);
            Console.WriteLine($"All files in {testDir}:");
            foreach (string f in allFiles)
                Console.WriteLine($"  {Path.GetFileName(f)}");
            Console.WriteLine();

            // GetFiles with pattern: O(n) – still reads all, filters by pattern
            Console.WriteLine("--- Directory.GetFiles with pattern (O(n)) ---");
            string[] txtFiles = Directory.GetFiles(testDir, "*.txt");
            Console.WriteLine($"*.txt files:");
            foreach (string f in txtFiles)
                Console.WriteLine($"  {Path.GetFileName(f)}");
            Console.WriteLine();

            // GetDirectories: O(n)
            Console.WriteLine("--- Directory.GetDirectories (O(n)) ---");
            string[] dirs = Directory.GetDirectories(testDir);
            Console.WriteLine($"Subdirectories:");
            foreach (string d in dirs)
                Console.WriteLine($"  {Path.GetFileName(d)}");
            Console.WriteLine();

            // EnumerateFiles: O(n) lazy – yields items one at a time
            Console.WriteLine("--- Directory.EnumerateFiles (O(n) lazy) ---");
            var enumerated = Directory.EnumerateFiles(testDir, "*", SearchOption.AllDirectories);
            Console.WriteLine($"Recursively (SearchOption.AllDirectories):");
            foreach (string f in enumerated)
                Console.WriteLine($"  {f.Replace(testDir, ".")}");
            Console.WriteLine();
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, recursive: true);
        }
    }

    /// <summary>
    /// Demonstrates Path utility methods for safe path manipulation.
    /// Time Complexity: O(n) where n = path length
    /// </summary>
    static void RunPathUtilityDemo()
    {
        Console.WriteLine("\n=== Path Utility Methods Demo ===\n");

        string testPath = @"C:\Users\Alice\Documents\MyProject\file.txt";

        Console.WriteLine($"Full path: {testPath}\n");
        Console.WriteLine("--- Path Component Extraction (O(n)) ---");
        Console.WriteLine($"GetDirectoryName: {Path.GetDirectoryName(testPath)}");
        Console.WriteLine($"GetFileName: {Path.GetFileName(testPath)}");
        Console.WriteLine($"GetFileNameWithoutExtension: {Path.GetFileNameWithoutExtension(testPath)}");
        Console.WriteLine($"GetExtension: {Path.GetExtension(testPath)}");
        Console.WriteLine($"GetPathRoot: {Path.GetPathRoot(testPath)}\n");

        Console.WriteLine("--- Path.Combine (Safe Path Building) (O(k)) ---");
        string basePath = @"C:\Users\Alice";
        string relative1 = "Documents";
        string relative2 = "MyProject";
        string filename = "file.txt";
        string combined = Path.Combine(basePath, relative1, relative2, filename);
        Console.WriteLine($"Combining: {basePath}");
        Console.WriteLine($"with: {relative1}, {relative2}, {filename}");
        Console.WriteLine($"Result: {combined}\n");

        Console.WriteLine("--- Temp File/Directory Paths ---");
        string tempPath = Path.GetTempPath();
        Console.WriteLine($"Temp directory: {tempPath}");
        string tempFileName = Path.GetTempFileName();
        Console.WriteLine($"Created temp file: {tempFileName}");
        if (File.Exists(tempFileName))
            File.Delete(tempFileName);
    }

    /// <summary>
    /// Demonstrates StreamReader for reading text files.
    /// Time Complexity: O(m) per line where m = line length
    /// Better than File.ReadAllText for large files (streaming, not all in memory)
    /// </summary>
    static void RunStreamReaderDemo()
    {
        Console.WriteLine("\n=== StreamReader Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "stream_test.txt");

        try
        {
            Directory.CreateDirectory(testDir);

            // Create test file with multiple lines
            string[] lines = { "Line 1: First content", "Line 2: Second content", "Line 3: Third content" };
            File.WriteAllLines(testFile, lines);

            Console.WriteLine("--- StreamReader Line-by-Line Reading (O(m) per line) ---");
            using (var reader = new StreamReader(testFile))
            {
                string line;
                int lineNum = 0;
                while ((line = reader.ReadLine()) != null)  // O(m) where m = line length
                {
                    lineNum++;
                    Console.WriteLine($"  Line {lineNum}: {line}");
                }
            }  // Automatically disposed/closed
            Console.WriteLine();

            Console.WriteLine("--- StreamReader.ReadToEnd() (O(n)) ---");
            using (var reader = new StreamReader(testFile))
            {
                string content = reader.ReadToEnd();
                Console.WriteLine($"Read entire file ({content.Length} chars):");
                Console.WriteLine($"Preview: {content.Substring(0, Math.Min(50, content.Length))}...\n");
            }

            Console.WriteLine("--- StreamReader with Different Encodings ---");
            using (var reader = new StreamReader(testFile, Encoding.UTF8))
            {
                Console.WriteLine($"Encoding: {reader.CurrentEncoding.EncodingName}");
                string firstLine = reader.ReadLine();
                Console.WriteLine($"First line: {firstLine}\n");
            }
        }
        finally
        {
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates StreamWriter for writing text files.
    /// Time Complexity: O(m) per write where m = text length
    /// More efficient for multiple writes than repeated File.AppendAllText
    /// </summary>
    static void RunStreamWriterDemo()
    {
        Console.WriteLine("\n=== StreamWriter Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "stream_write_test.txt");

        try
        {
            Directory.CreateDirectory(testDir);

            Console.WriteLine("--- StreamWriter Sequential Writing (O(m) per write) ---");
            using (var writer = new StreamWriter(testFile))
            {
                writer.WriteLine("First line");   // O(m1)
                writer.WriteLine("Second line");  // O(m2)
                writer.WriteLine("Third line");   // O(m3)
                // Total: O(m1 + m2 + m3) in single pass
            }  // Flush() called automatically on Dispose()
            Console.WriteLine("Written 3 lines to file\n");

            // Verify content
            string content = File.ReadAllText(testFile);
            Console.WriteLine("File content:");
            foreach (string line in content.Split('\n'))
                if (!string.IsNullOrEmpty(line))
                    Console.WriteLine($"  {line}");
            Console.WriteLine();

            Console.WriteLine("--- StreamWriter Append Mode ---");
            using (var writer = new StreamWriter(testFile, append: true))
            {
                writer.WriteLine("Appended line");
            }

            content = File.ReadAllText(testFile);
            Console.WriteLine("After append:");
            Console.WriteLine(content);
        }
        finally
        {
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates async file I/O for non-blocking operations.
    /// Time Complexity: Same as sync (O(n)) but doesn't block thread
    /// </summary>
    static async Task RunAsyncFileIODemo()
    {
        Console.WriteLine("\n=== Async File I/O Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "async_test.txt");

        try
        {
            Directory.CreateDirectory(testDir);

            Console.WriteLine("--- Async File Operations (O(n) non-blocking) ---");

            // WriteAllTextAsync: O(n) but doesn't block
            string content = "Async file content\nLine 2\nLine 3";
            await File.WriteAllTextAsync(testFile, content);
            Console.WriteLine("Wrote file asynchronously");

            // ReadAllTextAsync: O(n) non-blocking
            string readContent = await File.ReadAllTextAsync(testFile);
            Console.WriteLine($"Read {readContent.Length} characters asynchronously\n");

            // ReadAllLinesAsync: O(n) non-blocking
            string[] lines = await File.ReadAllLinesAsync(testFile);
            Console.WriteLine($"Read {lines.Length} lines asynchronously:");
            foreach (string line in lines)
                Console.WriteLine($"  {line}\n");
        }
        finally
        {
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates exception handling for file operations.
    /// Time Complexity: O(1) for errors, O(n) for successful operations
    /// </summary>
    static void RunExceptionHandlingDemo()
    {
        Console.WriteLine("\n=== Exception Handling Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");
        string testFile = Path.Combine(testDir, "exception_test.txt");

        try
        {
            Directory.CreateDirectory(testDir);
            File.WriteAllText(testFile, "test content");

            Console.WriteLine("--- FileNotFoundException ---");
            try
            {
                string content = File.ReadAllText("nonexistent_file.txt");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"  Caught: {ex.GetType().Name}");
                Console.WriteLine($"  File: {ex.FileName}\n");
            }

            Console.WriteLine("--- UnauthorizedAccessException ---");
            try
            {
                var fileInfo = new FileInfo(testFile);
                fileInfo.Attributes = FileAttributes.ReadOnly;
                File.WriteAllText(testFile, "trying to write");  // Fails on read-only
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"  Caught: {ex.GetType().Name}");
                Console.WriteLine($"  Message: {ex.Message}\n");
            }
            finally
            {
                // Reset attributes
                var fileInfo = new FileInfo(testFile);
                fileInfo.Attributes = FileAttributes.Normal;
            }

            Console.WriteLine("--- IOException (general I/O errors) ---");
            try
            {
                // Attempt to open file in write mode that's already open
                var writer1 = new StreamWriter(testFile);
                var writer2 = new StreamWriter(testFile);  // Would fail if file exclusively locked
                writer1.Dispose();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"  Caught: {ex.GetType().Name}");
                Console.WriteLine($"  Message: {ex.Message}\n");
            }
        }
        finally
        {
            if (File.Exists(testFile))
                File.Delete(testFile);
            if (Directory.Exists(testDir))
                Directory.Delete(testDir);
        }
    }

    /// <summary>
    /// Demonstrates file I/O best practices.
    /// Time Complexity: O(n) for operations
    /// </summary>
    static void RunBestPracticesDemo()
    {
        Console.WriteLine("\n=== File I/O Best Practices Demo ===\n");

        string testDir = Path.Combine(Path.GetTempPath(), "CSharpMastery");

        try
        {
            Directory.CreateDirectory(testDir);

            Console.WriteLine("--- DO: Use Path.Combine for safe path construction ---");
            string basePath = testDir;
            string fileName = "data.txt";
            string fullPath = Path.Combine(basePath, fileName);
            Console.WriteLine($"Combined path: {fullPath}\n");

            Console.WriteLine("--- DO: Use 'using' for resource cleanup ---");
            using (var writer = new StreamWriter(fullPath))
            {
                writer.WriteLine("Data using 'using' statement");
            }  // Automatically Dispose() called
            Console.WriteLine("File written and closed\n");

            Console.WriteLine("--- DO: Validate paths before use ---");
            if (Path.IsPathRooted(fullPath))
                Console.WriteLine($"  Path is absolute: {fullPath}");
            if (File.Exists(fullPath))
                Console.WriteLine($"  File exists: verified\n");

            Console.WriteLine("--- DO: Use FileInfo for multiple operations ---");
            var fileInfo = new FileInfo(fullPath);
            Console.WriteLine($"  Name: {fileInfo.Name}");
            Console.WriteLine($"  Size: {fileInfo.Length} bytes");
            Console.WriteLine($"  Multiple accesses use cached metadata (O(1))\n");
        }
        finally
        {
            if (Directory.Exists(testDir))
                Directory.Delete(testDir, recursive: true);
        }
    }

    // ============ Main Entry Point ============

    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║  Project 12: File Handling & I/O                     ║");
        Console.WriteLine("║  File, FileInfo, Directory, Stream operations        ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");

        // Uncomment any of the following to run individual demonstrations:
        // RunFileClassDemo();
        // RunFileInfoDemo();
        // RunDirectoryDemo();
        // RunPathUtilityDemo();
        // RunStreamReaderDemo();
        // RunStreamWriterDemo();
        // RunExceptionHandlingDemo();
        // RunBestPracticesDemo();
        // await RunAsyncFileIODemo();

        // Run all demonstrations
        RunFileClassDemo();
        RunFileInfoDemo();
        RunDirectoryDemo();
        RunPathUtilityDemo();
        RunStreamReaderDemo();
        RunStreamWriterDemo();
        RunExceptionHandlingDemo();
        RunBestPracticesDemo();
        RunAsyncFileIODemo().Wait();  // Wait for async completion

        Console.WriteLine("\n═══════════════════════════════════════════════════════");
        Console.WriteLine("Project 12 Complete!");
        Console.WriteLine("═══════════════════════════════════════════════════════\n");
    }
}
