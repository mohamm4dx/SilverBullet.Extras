using SilverBullet.Extras;
using Xunit;

public class ArrayExtensionsTests
{
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(17)] [InlineData(256)] [InlineData(65537)]
    public void ByteConversions(int size)
    {
        var data = new byte[size];
        new Random(size).NextBytes(data);
        Assert.Equal(Convert.ToHexString(data), data.ToHex());
        Assert.Equal(data, data.ToHex().ToLowerInvariant().ToByteArray());
        Assert.Equal(Convert.ToBase64String(data), data.ToBase64());
        Assert.Equal(data, data[..(size/2)].Combine(data[(size/2)..]));
    }

    [Fact]
    public void InvalidHex()
    {
        Assert.Throws<ArgumentException>(() => "F".ToByteArray());
        Assert.Throws<FormatException>(() => "+F".ToByteArray());
    }
}
