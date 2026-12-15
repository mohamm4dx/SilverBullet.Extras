using SilverBullet.Extras;
using Xunit;

public class EnumerableExtensionsTests
{
    [Fact]
    public async Task Partitioning()
    {
        var visits = new int[128];
        await Enumerable.Range(0,128).ForEachAsync(4, async (i, _) => { await Task.Yield(); Interlocked.Increment(ref visits[i]); }, TestContext.Current.CancellationToken);
        Assert.All(visits, count => Assert.Equal(1, count));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => visits.ForEachAsync(2, (_,_) => Task.CompletedTask, new CancellationToken(true)));
    }
}
