using SilverBullet.Extras;
using Xunit;

public sealed class StringTransformationTests
{
    [Theory]
    [InlineData(0, " Hello ", " Hello ")]
    [InlineData(1, "HELLO", "hello")]
    [InlineData(2, "hello", "HELLO")]
    [InlineData(3, "a +/b", "a%20%2B%2Fb")]
    [InlineData(4, "a+%20b", "a+ b")]
    [InlineData(5, " a b ", "a b")]
    [InlineData(6, "<a>", "&lt;a&gt;")]
    [InlineData(7, "&lt;a&gt;", "<a>")]
    [InlineData(8, "۰١", "01")]
    [InlineData(9, "01", "۰۱")]
    [InlineData(10, "e\u0301", "é")]
    [InlineData(999, "x", "x")]
    public void StableConfigurationValues(int value, string input, string expected) =>
        Assert.Equal(expected, input.TransformString((StringTransformation)value));

    [Fact]
    public void PipelineHonorsOrderAndRepetition()
    {
        Assert.Equal("A%2001", " a ۰١ ".TransformString(StringTransformation.Trim,
            StringTransformation.Uppercase, StringTransformation.AsciiDigits, StringTransformation.UrlEncode));
        Assert.Equal("%2520", " ".TransformString(StringTransformation.UrlEncode, StringTransformation.UrlEncode));
        Assert.Equal("x", "x".TransformString());
    }

    [Fact]
    public void NullAndEmptyArePreserved()
    {
        string? input = null;
        Assert.Null(input.TransformString(StringTransformation.Trim, StringTransformation.Uppercase));
        Assert.Empty(string.Empty.TransformString(StringTransformation.UrlDecode));
    }
}
