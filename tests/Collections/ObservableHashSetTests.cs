using SilverBullet.Extras;
using Xunit;

public class ObservableHashSetTests
{
    [Fact]
    public void SetUpdates()
    {
        var set = new ObservableHashSet<int> { 1,2,1 };
        Assert.Equal(new[]{1,2}, set.ToArray());
        set.Remove(1);
        set.Add(1);
        Assert.Equal(new[]{2,1}, set.ToArray());
    }
}
