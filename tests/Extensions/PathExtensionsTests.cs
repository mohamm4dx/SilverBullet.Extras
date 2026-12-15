using SilverBullet.Extras;
using Xunit;

public class PathExtensionsTests
{
    [Fact]
    public void PathBoundaries()
    {
        Assert.True("root/child".IsSubPathOf("root"));
        Assert.False("root/".IsSubPathOf("root"));
        Assert.False("root/../other".IsSubPathOf("root"));
        Assert.False("root2/file".IsSubPathOf("root"));
        Assert.Equal(OperatingSystem.IsWindows(), "Root/file".IsSubPathOf("root"));
    }
}
