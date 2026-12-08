namespace CSharpMastery.Attributes;

public static class Demo
{
    public static void Run()
    {
        var label = Attribute.GetCustomAttribute(
            typeof(Sample), typeof(LabelAttribute)) as LabelAttribute;
        Console.WriteLine(label?.Text);
    }

    [AttributeUsage(AttributeTargets.Class)]
    private sealed class LabelAttribute(string text) : Attribute
    {
        public string Text { get; } = text;
    }

    [Label("Example")]
    private sealed class Sample;
}