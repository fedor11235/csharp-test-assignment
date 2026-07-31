using CSharpAssignment.Logs;

namespace CSharpAssignment.Tests;

public sealed class LogStandardizerTests
{
    [Fact]
    public void Parse_NormalizesFirstFormat()
    {
        var entry = LogStandardizer.Parse(
            "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'");

        Assert.Equal(
            "10-03-2025\t15:14:49.523\tINFO\t\tВерсия программы: '3.4.0.48729'",
            entry.ToTabSeparatedLine());
    }

    [Fact]
    public void Parse_NormalizesSecondFormat()
    {
        var entry = LogStandardizer.Parse(
            "2025-03-10 15:14:51.5882| INFO|1|MobileComputer.GetDeviceId| Код устройства: '@MINDEO-M40-D-410244015546'");

        Assert.Equal(
            "10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
            entry.ToTabSeparatedLine());
    }

    [Fact]
    public async Task NormalizeFileAsync_WritesOnlyNormalizedEntries()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);

        try
        {
            var inputPath = Path.Combine(directory, "input.log");
            var outputPath = Path.Combine(directory, "output.log");
            await File.WriteAllLinesAsync(
                inputPath,
                [
                    "10.03.2025 15:14:49.523 WARNING First entry",
                    string.Empty,
                    "2025-03-10 15:14:51.5882| DEBUG|42|Worker.Run| Second entry",
                ]);

            await LogStandardizer.NormalizeFileAsync(inputPath, outputPath);

            var output = await File.ReadAllLinesAsync(outputPath);
            Assert.Equal(
                [
                    "10-03-2025\t15:14:49.523\tWARN\t\tFirst entry",
                    "10-03-2025\t15:14:51.5882\tDEBUG\tWorker.Run\tSecond entry",
                ],
                output);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
