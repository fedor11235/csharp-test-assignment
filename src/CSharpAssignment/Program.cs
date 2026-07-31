using CSharpAssignment.Logs;
using CSharpAssignment.Strings;

return args switch
{
    ["compress", var input] => Write(StringRunLengthCodec.Compress(input)),
    ["decompress", var input] => Write(StringRunLengthCodec.Decompress(input)),
    ["normalize", var inputPath, var outputPath] => await NormalizeAsync(inputPath, outputPath),
    _ => WriteUsage(),
};

static int Write(string value)
{
    Console.WriteLine(value);
    return 0;
}

static async Task<int> NormalizeAsync(string inputPath, string outputPath)
{
    await LogStandardizer.NormalizeFileAsync(inputPath, outputPath);
    Console.WriteLine($"Normalized log was written to '{outputPath}'.");
    return 0;
}

static int WriteUsage()
{
    Console.Error.WriteLine("Usage:");
    Console.Error.WriteLine("  compress <lowercase-string>");
    Console.Error.WriteLine("  decompress <compressed-string>");
    Console.Error.WriteLine("  normalize <input-path> <output-path>");
    return 1;
}

