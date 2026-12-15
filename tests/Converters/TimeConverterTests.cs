using SilverBullet.Extras;
using Xunit;

public class TimeConverterTests
{
    [Theory]
    [InlineData(-10000001)] [InlineData(-1)] [InlineData(0)] [InlineData(1)] [InlineData(987654321)]
    public void UnixTime(long ticks)
    {
        var date = DateTime.UnixEpoch.AddTicks(ticks);
        var dto = new DateTimeOffset(date);
        Assert.Equal(dto.ToUnixTimeSeconds(), date.ToUnixTimeSeconds());
        Assert.Equal(dto.ToUnixTimeMilliseconds(), date.ToLocalTime().ToUnixTimeMilliseconds());
        Assert.Equal((long)Math.Floor(ticks/10m), date.ToUnixTimeMicroseconds());
        Assert.Equal(ticks * 100, date.ToUnixTimeNanoseconds());
    }
}
