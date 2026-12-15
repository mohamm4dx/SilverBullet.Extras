using SilverBullet.Extras;
using Xunit;

public class SizeConverterTests
{
    [Theory]
    [InlineData("1 KiB",1024)] [InlineData("1.5 MB",1572864)] [InlineData("9223372036854775807 B",long.MaxValue)]
    public void Size(string input, long expected) => Assert.Equal(expected, SizeConverter.ToBytes(input));

    [Fact]
    public void InvalidSize()
    {
        Assert.Throws<OverflowException>(() => SizeConverter.ToBytes("9223372036854775808 B"));
        Assert.Throws<ArgumentException>(() => SizeConverter.ToBytes("123 XYZ"));
    }
}
