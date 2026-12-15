using System.Text;
using SilverBullet.Extras;
using Xunit;

public class CompressionTests
{
    [Theory]
    [InlineData("")] [InlineData("abc")] [InlineData("\0\r\n")] [InlineData("سلام 🌎")] [InlineData("a\nb\n")]
    public void TextRoundTrips(string text)
    {
        var length = Encoding.UTF8.GetByteCount(text);
        Assert.Equal(text, text.Zip().Unzip(length));
        Assert.Equal(text, text.Compress().Decompress(length));
        Assert.Equal(text.Split('\n').Length, text.CountLines());
        if (length == 0) return;
        Assert.Throws<InvalidDataException>(() => text.Zip().Unzip(length - 1));
        Assert.Throws<InvalidDataException>(() => text.Compress().Decompress(length - 1));
    }

    [Fact]
    public void LimitAppliesAcrossChunks()
    {
        var bytes = new string('x', 100000).Zip();
        Assert.Throws<InvalidDataException>(() => bytes.Unzip(4097));
        Assert.Throws<ArgumentOutOfRangeException>(() => bytes.Unzip(-1));
    }
}
