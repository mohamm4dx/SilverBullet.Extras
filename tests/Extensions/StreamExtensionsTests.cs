using SilverBullet.Extras;
using Xunit;

public class StreamExtensionsTests
{
    [Fact]
    public void PositionAndOwnership()
    {
        using var input = new MemoryStream([1,2,3]);
        Assert.Equal(new byte[]{1,2,3}, input.ReadAllBytes());
        Assert.Equal(3, input.Position);
        input.Position = 1;
        Assert.Equal(new byte[]{1,2,3}, input.ReadToEnd());
        Assert.Equal(1, input.Position);
        Assert.Equal(new byte[]{2,3}, input.ReadAllBytes());
    }
}
