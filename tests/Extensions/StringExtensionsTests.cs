using System.Text;
using SilverBullet.Extras;
using Xunit;

public class StringExtensionsTests
{
    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(17)]
    public void UrlEncoding(int chunk)
    {
        const string value = "a🙂🙂 /?سلام";
        var sb = new StringBuilder();
        sb.AppendUrlEncoded(value, chunk);
        Assert.Equal(Uri.EscapeDataString(value), sb.ToString());
    }

    [Theory]
    [InlineData("aa", 2)] [InlineData("aaa", 1)] [InlineData("", -1)] [InlineData("A", -1)]
    public void NonOverlapping(string needle, int expected) => Assert.Equal(expected, "aaaa".CountOccurrences(needle));
}
