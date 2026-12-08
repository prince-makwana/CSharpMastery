namespace CSharpMastery.Scheduling;

public static class Demo
{
    public static void Run()
    {
        var jobs = new PriorityQueue<string, DateTime>();
        jobs.Enqueue("tomorrow", new DateTime(2030, 1, 2));
        jobs.Enqueue("today", new DateTime(2030, 1, 1));
        while (jobs.TryDequeue(out string? job, out _))
            Console.WriteLine(job);
    }

}