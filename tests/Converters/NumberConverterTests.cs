using SilverBullet.Extras;
using Xunit;

public class NumberConverterTests
{
    [Theory]
    [InlineData("en")] [InlineData("fa")]
    public void Numbers(string culture)
    {
        foreach (long n in new long[]{0,1,11,19,20,42,101,999,1001,1234567,-72,long.MaxValue,long.MinValue})
            Assert.Equal(n, n.ToWords(culture).ToNumber(culture));
    }
}
