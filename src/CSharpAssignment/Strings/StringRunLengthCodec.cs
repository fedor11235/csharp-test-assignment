using System.Text;

namespace CSharpAssignment.Strings;

public static class StringRunLengthCodec
{
    public static string Compress(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Length == 0)
        {
            return string.Empty;
        }

        ValidateSource(input);

        var result = new StringBuilder(input.Length);
        var groupStart = 0;

        for (var index = 1; index <= input.Length; index++)
        {
            if (index < input.Length && input[index] == input[groupStart])
            {
                continue;
            }

            var count = index - groupStart;
            result.Append(input[groupStart]);

            if (count > 1)
            {
                result.Append(count);
            }

            groupStart = index;
        }

        return result.ToString();
    }

    public static string Decompress(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var result = new StringBuilder(input.Length);

        for (var index = 0; index < input.Length;)
        {
            var character = input[index];

            if (!IsLowercaseLatinLetter(character))
            {
                throw new FormatException("A compressed group must start with a lowercase Latin letter.");
            }

            index++;
            var numberStart = index;

            while (index < input.Length && char.IsAsciiDigit(input[index]))
            {
                index++;
            }

            var count = numberStart == index
                ? 1
                : ParseCount(input[numberStart..index]);

            result.Append(character, count);
        }

        return result.ToString();
    }

    private static int ParseCount(string value)
    {
        if (!int.TryParse(value, out var count) || count < 2)
        {
            throw new FormatException("A group count must be an integer greater than one.");
        }

        return count;
    }

    private static void ValidateSource(string input)
    {
        if (input.Any(character => !IsLowercaseLatinLetter(character)))
        {
            throw new ArgumentException("The source string must contain only lowercase Latin letters.", nameof(input));
        }
    }

    private static bool IsLowercaseLatinLetter(char character) => character is >= 'a' and <= 'z';
}
