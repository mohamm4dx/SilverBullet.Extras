using System.Reflection;
using System.Runtime.Versioning;
using SilverBullet.Extras;
using Xunit;

public class TargetFrameworkTests
{
    [Fact]
    public void ExpectedAssetIsLoaded()
    {
        var target = typeof(BitMath).Assembly.GetCustomAttribute<TargetFrameworkAttribute>()!.FrameworkName;
#if STANDARD_ASSET
        Assert.Equal(".NETStandard,Version=v2.1", target);
#else
        Assert.Equal(".NETCoreApp,Version=v11.0", target);
#endif
    }
}
