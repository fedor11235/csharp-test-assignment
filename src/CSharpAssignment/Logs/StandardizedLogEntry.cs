using System.Globalization;

namespace CSharpAssignment.Logs;

public sealed record StandardizedLogEntry(
    DateOnly Date,
    string Time,
    string LogLevel,
    string CallingMethod,
    string Message)
{
    public string ToTabSeparatedLine() => string.Join(
        '\t',
        Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
        Time,
        LogLevel,
        CallingMethod,
        Message);
}
