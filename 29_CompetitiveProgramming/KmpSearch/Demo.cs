namespace CSharpMastery.KmpSearch;

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"KMP: {string.Join(", ", FindAll("ababa", "aba"))}");
        Console.WriteLine($"Z: {string.Join(", ", FindAllWithZ("ababa", "aba"))}");
    }

    public static List<int> FindAll(string text, string pattern)
    {
        ArgumentException.ThrowIfNullOrEmpty(pattern);
        int[] prefix = new int[pattern.Length];
        for (int index = 1, matched = 0; index < pattern.Length; index++)
        {
            while (matched > 0 && pattern[index] != pattern[matched]) matched = prefix[matched - 1];
            if (pattern[index] == pattern[matched]) matched++;
            prefix[index] = matched;
        }

        var positions = new List<int>();
        for (int index = 0, matched = 0; index < text.Length; index++)
        {
            while (matched > 0 && text[index] != pattern[matched]) matched = prefix[matched - 1];
            if (text[index] == pattern[matched]) matched++;
            if (matched == pattern.Length)
            {
                positions.Add(index - matched + 1);
                matched = prefix[matched - 1];
            }
        }
        return positions;
    }

    public static List<int> FindAllWithZ(string text, string pattern)
    {
        ArgumentException.ThrowIfNullOrEmpty(pattern);
        int[] combined = new int[pattern.Length + 1 + text.Length];
        for (int index = 0; index < pattern.Length; index++) combined[index] = pattern[index];
        combined[pattern.Length] = -1;
        for (int index = 0; index < text.Length; index++) combined[pattern.Length + 1 + index] = text[index];

        var positions = new List<int>();
        int left = 0;
        int right = 0;
        int[] matches = new int[combined.Length];
        for (int index = 1; index < combined.Length; index++)
        {
            if (index <= right) matches[index] = Math.Min(right - index + 1, matches[index - left]);
            while (index + matches[index] < combined.Length && combined[matches[index]] == combined[index + matches[index]])
                matches[index]++;
            if (index + matches[index] - 1 > right)
            {
                left = index;
                right = index + matches[index] - 1;
            }
            if (index > pattern.Length && matches[index] >= pattern.Length)
                positions.Add(index - pattern.Length - 1);
        }
        return positions;
    }
}