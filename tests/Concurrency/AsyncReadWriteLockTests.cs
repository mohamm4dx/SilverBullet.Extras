using SilverBullet.Extras;
using Xunit;

public class AsyncReadWriteLockTests
{
    [Fact]
    public async Task ReaderCancellationDoesNotBlockNextWriter()
    {
        using var gate = new AsyncReadWriteLock();
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await gate.EnterWriteLockAsync(limit.Token);
        using var cancel = new CancellationTokenSource();
        var reader = gate.EnterReadLockAsync(cancel.Token);
        Assert.False(reader.IsCompleted);
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => reader.WaitAsync(limit.Token));
        gate.ExitWriteLock();
        await gate.EnterWriteLockAsync(limit.Token);
        gate.ExitWriteLock();
    }
}
