using CSharpAssignment.Strings;

namespace CSharpAssignment.Tests;

public sealed class StringRunLengthCodecTests
{
    [Theory]
    [InlineData("aaabbccccde", "a3b2c4de")]
    [InlineData("a", "a")]
    [InlineData("aaaaaaaaaaaa", "a12")]
    [InlineData("", "")]
    public void Compress_ReturnsExpectedValue(string input, string expected)
    {
        Assert.Equal(expected, StringRunLengthCodec.Compress(input));
    }

    [Theory]
    [InlineData("a3b2c4de", "aaabbccccde")]
    [InlineData("a12", "aaaaaaaaaaaa")]
    [InlineData("", "")]
    public void Decompress_ReturnsExpectedValue(string input, string expected)
    {
        Assert.Equal(expected, StringRunLengthCodec.Decompress(input));
    }

    [Fact]
    public void Decompress_RejectsCountOfOne()
    {
        Assert.Throws<FormatException>(() => StringRunLengthCodec.Decompress("a1"));
    }
}

