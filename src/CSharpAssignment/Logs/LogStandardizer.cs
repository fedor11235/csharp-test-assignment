using System.Globalization;
using System.Text.RegularExpressions;

namespace CSharpAssignment.Logs;

public static partial class LogStandardizer
{
    private const string DateFormatOne = "dd.MM.yyyy";
    private const string DateFormatTwo = "yyyy-MM-dd";

    public static StandardizedLogEntry Parse(string line)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(line);

        var firstFormat = FirstFormatRegex().Match(line);

        if (firstFormat.Success)
        {
            return CreateEntry(
                firstFormat.Groups["date"].Value,
                DateFormatOne,
                firstFormat.Groups["time"].Value,
                firstFormat.Groups["level"].Value,
                string.Empty,
                firstFormat.Groups["message"].Value);
        }

        var secondFormat = SecondFormatRegex().Match(line);

        if (secondFormat.Success)
        {
            return CreateEntry(
                secondFormat.Groups["date"].Value,
                DateFormatTwo,
                secondFormat.Groups["time"].Value,
                secondFormat.Groups["level"].Value,
                secondFormat.Groups["method"].Value.Trim(),
                secondFormat.Groups["message"].Value.Trim());
        }

        throw new FormatException($"Unsupported log record: '{line}'.");
    }

    public static async Task NormalizeFileAsync(
        string inputPath,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        var outputDirectory = Path.GetDirectoryName(Path.GetFullPath(outputPath));

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            Directory.CreateDirectory(outputDirectory);
        }

        using var reader = new StreamReader(inputPath);
        await using var writer = new StreamWriter(outputPath, append: false);

        var lineNumber = 0;

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                await writer.WriteLineAsync(Parse(line).ToTabSeparatedLine());
            }
            catch (FormatException exception)
            {
                throw new FormatException($"Invalid record at line {lineNumber}.", exception);
            }
        }
    }

    private static StandardizedLogEntry CreateEntry(
        string date,
        string dateFormat,
        string time,
        string level,
        string callingMethod,
        string message)
    {
        if (!DateOnly.TryParseExact(
                date,
                dateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
        {
            throw new FormatException($"Unsupported date: '{date}'.");
        }

        return new StandardizedLogEntry(
            parsedDate,
            time,
            NormalizeLevel(level),
            callingMethod,
            message);
    }

    private static string NormalizeLevel(string level) => level.Trim().ToUpperInvariant() switch
    {
        "INFORMATION" or "INFO" => "INFO",
        "WARNING" or "WARN" => "WARN",
        "ERROR" => "ERROR",
        "DEBUG" => "DEBUG",
        _ => throw new FormatException($"Unsupported log level: '{level}'."),
    };

    [GeneratedRegex(
        @"^(?<date>\d{2}\.\d{2}\.\d{4})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\s+(?<level>INFORMATION|WARNING|ERROR|DEBUG)\s+(?<message>.+)$",
        RegexOptions.CultureInvariant)]
    private static partial Regex FirstFormatRegex();

    [GeneratedRegex(
        @"^(?<date>\d{4}-\d{2}-\d{2})\s+(?<time>\d{2}:\d{2}:\d{2}\.\d+)\|\s*(?<level>[^|]+)\|\s*(?<thread>[^|]+)\|\s*(?<method>[^|]+)\|\s*(?<message>.+)$",
        RegexOptions.CultureInvariant)]
    private static partial Regex SecondFormatRegex();
}

