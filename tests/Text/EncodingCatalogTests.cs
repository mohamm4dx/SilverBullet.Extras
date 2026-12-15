using System.Text;
using SilverBullet.Extras;
using Xunit;

public sealed class EncodingCatalogTests
{
    [Fact]
    public void PreamblePolicyAndCodePageLookupAreDistinct()
    {
        Assert.Empty(EncodingCatalog.Get(null).GetPreamble());
        Assert.Empty(EncodingCatalog.Get("UTF-8").GetPreamble());
        var withBom = EncodingCatalog.Get("utf-8-bom");
        Assert.Equal(new byte[] { 0xef, 0xbb, 0xbf }, withBom.GetPreamble());
        Assert.Equal("utf-8", EncodingCatalog.FindKey(withBom));
        Assert.Equal(10, EncodingCatalog.BuiltInKeys.Count);
        Assert.Equal(EncodingCatalog.AllKeys, EncodingCatalog.GetGroup("ALL"));
    }

    [Theory]
    [InlineData(" UTF-8-BOM ", "utf-8-bom")]
    [InlineData("utf8", "utf-8")]
    [InlineData("65001", "utf-8")]
    [InlineData("binary", "ascii")]
    [InlineData("ISO8859-1", "iso-8859-1")]
    public void NormalizationReturnsCanonicalKeys(string value, string expected)
    {
        Assert.True(EncodingCatalog.TryNormalizeKey(value, out var key));
        Assert.Equal(expected, key);
    }

    [Fact]
    public void ProviderSupportsArabicAndWesternCodePages()
    {
#if STANDARD_ASSET
        // An unavailable lookup must not permanently poison the lazy entry.
        EncodingCatalog.TryGet("windows-1256", out _);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
#endif
        Assert.Equal(1256, EncodingCatalog.Get("windows-1256").CodePage);
        Assert.Equal(437, EncodingCatalog.Get("ibm437").CodePage);
        Assert.True(EncodingCatalog.TryNormalizeKey("CP1256", out var key));
        Assert.Equal("windows-1256", key);
        Assert.True(EncodingCatalog.IsValidName("1252", out var error));
        Assert.Null(error);
    }

    [Fact]
    public void UnsupportedKeysAndReservedNamesDoNotMutateCatalog()
    {
        Assert.False(EncodingCatalog.TryGet("???", out var fallback));
        Assert.Empty(fallback.GetPreamble());
        Assert.Throws<ArgumentException>(() => EncodingCatalog.Get("???"));
        Assert.False(EncodingCatalog.IsValidName("???", out var error));
        Assert.NotNull(error);
        Assert.Throws<ArgumentException>(() => EncodingCatalog.Register("bad", "???"));
        Assert.Throws<ArgumentException>(() => EncodingCatalog.Register(" UTF-8 ", Encoding.ASCII));
        Assert.Throws<ArgumentException>(() => EncodingCatalog.RegisterGroup(" All ", "ascii"));
        Assert.Throws<ArgumentException>(() => EncodingCatalog.RegisterGroup("unicode", "ascii"));
        Assert.Throws<ArgumentException>(() => EncodingCatalog.RegisterGroup("empty", " "));
        Assert.False(EncodingCatalog.UnregisterGroup("default"));
        Assert.False(EncodingCatalog.Unregister("ascii"));
    }

    [Fact]
    public void GroupsSupportLateMembersReplacementAndOrderedSnapshots()
    {
        int changes = 0;
        void Changed(object? sender, EventArgs e) => changes++;
        EncodingCatalog.Changed += Changed;
        try
        {
            EncodingCatalog.RegisterGroup("Output", " New ", "new", " ascii ");
            Assert.Equal("ascii", Assert.Single(EncodingCatalog.GetGroup("Output")));
            var before = EncodingCatalog.AllKeys;
            EncodingCatalog.Register("new", "65001", " Custom ");
            Assert.DoesNotContain("new", before);
            Assert.Equal("Custom", EncodingCatalog.GetDisplayName("NEW"));
            Assert.True(EncodingCatalog.IsCustom("new"));
            EncodingCatalog.Register("NEW", Encoding.ASCII);
            Assert.Equal("new", EncodingCatalog.GetDisplayName("new"));
            Assert.Equal(new[] { "new", "ascii" }, EncodingCatalog.GetGroup("OUTPUT"));
            Assert.True(EncodingCatalog.Unregister("NEW"));
            Assert.Equal("ascii", Assert.Single(EncodingCatalog.GetGroup("output")));
            Assert.True(EncodingCatalog.UnregisterGroup("OUTPUT"));
            Assert.Equal(5, changes);
        }
        finally
        {
            EncodingCatalog.Changed -= Changed;
            EncodingCatalog.Unregister("new");
            EncodingCatalog.UnregisterGroup("Output");
        }
    }

    [Fact]
    public void FilterPreservesOrderAndReportsUnknownKeys()
    {
        var valid = EncodingCatalog.Filter([" ASCII ", "missing", "ascii", "UTF-8", "MISSING", ""], out var unknown);
        Assert.Equal(new[] { "ascii", "utf-8" }, valid);
        Assert.Equal("missing", Assert.Single(unknown));
    }

    [Fact]
    public void ConcurrentReplacementsDoNotDuplicateOrLoseKeys()
    {
        try
        {
            Parallel.For(0, 200, i =>
            {
                EncodingCatalog.Register("parallel", Encoding.ASCII, i.ToString());
                EncodingCatalog.RegisterGroup("parallel", "parallel", "ascii");
                Assert.Equal("parallel", EncodingCatalog.GetGroup("parallel")[0]);
                Assert.Same(Encoding.ASCII, EncodingCatalog.Get("parallel"));
            });
            Assert.Single(EncodingCatalog.AllKeys, key => key == "parallel");
            Assert.Single(EncodingCatalog.GroupKeys, key => key == "parallel");
        }
        finally
        {
            EncodingCatalog.UnregisterGroup("parallel");
            EncodingCatalog.Unregister("parallel");
        }
    }
}
