namespace CSharpMastery.FastInput;

public static class Demo
{
    public static void Run()
    {
        using var input = new MemoryStream(System.Text.Encoding.ASCII.GetBytes("3 10 20 30"));
        var scanner = new IntegerScanner(input);
        int count = scanner.ReadInt();
        long sum = 0;
        for (int index = 0; index < count; index++) sum += scanner.ReadInt();
        Console.WriteLine(sum);
    }

    public sealed class IntegerScanner(Stream stream)
    {
        private readonly byte[] buffer = new byte[4096];
        private int position;
        private int length;

        private int ReadByte()
        {
            if (position == length)
            {
                length = stream.Read(buffer);
                position = 0;
                if (length == 0) return -1;
            }
            return buffer[position++];
        }

        public int ReadInt()
        {
            int character;
            do character = ReadByte(); while (character >= 0 && character <= ' ');
            if (character < 0) throw new EndOfStreamException();

            bool negative = character == '-';
            if (negative) character = ReadByte();
            if (character is < '0' or > '9') throw new FormatException("Expected an integer.");

            int value = 0;
            do
            {
                value = checked(value * 10 - (character - '0'));
                character = ReadByte();
            } while (character is >= '0' and <= '9');
            if (character > ' ') throw new FormatException("Expected whitespace after an integer.");
            return negative ? value : checked(-value);
        }
    }
}