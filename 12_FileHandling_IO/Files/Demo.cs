namespace CSharpMastery.Files;

public static class Demo
{
    public static void Run()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "hello");
            Console.WriteLine(File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

}