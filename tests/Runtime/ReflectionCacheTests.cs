using SilverBullet.Extras;
using Xunit;

[CollectionDefinition("Reflection cache", DisableParallelization = true)]
public sealed class ReflectionCacheCollection { }

[Collection("Reflection cache")]
public class ReflectionCacheTests
{
    #region Methods
    [Fact]
    public async Task ConcurrentRequestsReuseTheSameDelegates()
    {
        ReflectionCache.Clear();
        try
        {
            var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var workers = Enumerable.Range(0, 32).Select(async i =>
            {
                await start.Task;
                var set = ReflectionCache.GetOrCreateSetter<Row, int>(nameof(Row.Value))!;
                var get = ReflectionCache.GetOrCreateGetter<Row, int>(nameof(Row.Value));
                var row = new Row();
                set(row, i);
                Assert.Equal(i, get(row));
                return (get, set);
            }).ToArray();
            start.SetResult();
            var results = await Task.WhenAll(workers);
            foreach (var result in results)
            {
                Assert.Same(results[0].get, result.get);
                Assert.Same(results[0].set, result.set);
            }
            Assert.Equal(2, ReflectionCache.DelegateCacheSize);
            Assert.Equal(1, ReflectionCache.PropertyCacheSize);
            Assert.Equal(3, ReflectionCache.TotalCacheSize);
        }
        finally
        {
            ReflectionCache.Clear();
        }
    }

    [Fact]
    public void ClearingDuringLookupPreservesSnapshotsAndReturnedGetters()
    {
        ReflectionCache.Clear();
        try
        {
            Parallel.For(0, 512, i =>
            {
                var get = ReflectionCache.GetOrCreateGetterBoxed<Row>(nameof(Row.Value));
                if (i % 16 == 0) ReflectionCache.ClearType<Row>();
                else if (i % 16 == 1) ReflectionCache.Clear();

                // A getter and its metadata are published and cleared together.
                Assert.True(ReflectionCache.TotalCacheSize is 0 or 2);
                Assert.Equal(i, get(new Row { Value = i }));
            });
        }
        finally
        {
            ReflectionCache.Clear();
        }
    }
    #endregion

    #region Nested Types
    private sealed class Row
    {
        public int Value { get; set; }
    }
    #endregion
}
