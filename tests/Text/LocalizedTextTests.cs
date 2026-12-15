using System.Globalization;
using SilverBullet.Extras;
using Xunit;

public sealed class LocalizedTextTests : IDisposable
{
    public void Dispose() => LocalizedText.ResetResolver();

    [Fact]
    public void DefaultStructIsAnEmptyLiteral()
    {
        LocalizedText text = default;
        Assert.Equal(LocalizedText.Raw(null), text);
        Assert.Equal(LocalizedText.Empty, text);
        Assert.Empty(text.Resolve());
        Assert.Empty(text.KeyOrText);
        Assert.Empty(text.Fallback);
        Assert.True(text.IsEmpty);
        Assert.False(text.IsResourceKey);
    }

    [Fact]
    public void EmptyKeyAndLiteralsBypassLookup()
    {
        LocalizedText.RegisterResolver((_, _) => throw new Exception());
        LocalizedText literal = "OK";
        Assert.Equal("OK", (string)literal);
        Assert.Equal("Cancel", LocalizedText.FromResource(null, "Cancel").Resolve());
    }

    [Fact]
    public void MissingResolverFailsStrictlyButLoggingStillWorks()
    {
        var key = LocalizedText.FromResource("Button.Save", "Save");
        Assert.Throws<InvalidOperationException>(() => key.Resolve());
        Assert.Throws<InvalidOperationException>(() => key.WithArgs(42));
        Assert.Equal("Save", key.ToString());
        Assert.Equal("Button.Save", LocalizedText.FromResource("Button.Save").TrySafeResolve());
        Assert.Throws<ArgumentNullException>(() => LocalizedText.RegisterResolver(null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void MissingTranslationUsesFallback(string? translation)
    {
        LocalizedText.RegisterResolver((_, _) => translation);
        Assert.Equal("Save", LocalizedText.FromResource("key", "Save").Resolve());
        Assert.Empty(LocalizedText.FromResource("key").TrySafeResolve());
    }

    [Fact]
    public void DisplayToleratesProviderFailureWithoutMaskingStrictErrors()
    {
        LocalizedText.RegisterResolver((_, _) => throw new KeyNotFoundException());
        var text = LocalizedText.FromResource("key", "value");
        Assert.Throws<KeyNotFoundException>(() => text.Resolve());
        Assert.True(text == "value");
        Assert.True("value" == text);
        Assert.True(text != (string?)null);
        Assert.Equal("key", LocalizedText.FromResource("key").ToString());
    }

    [Fact]
    public void DictionaryIdentitySurvivesResolverChanges()
    {
        var text = LocalizedText.FromResource("Save", "Save");
        var set = new HashSet<LocalizedText> { text };
        LocalizedText.RegisterResolver((_, _) => "ذخیره");
        Assert.True(text == "ذخیره");
        Assert.False(text.Equals((object)"ذخیره"));
        Assert.False(text == LocalizedText.Raw("Save"));
        Assert.True(text != LocalizedText.FromResource("Save", "Other"));
        LocalizedText.RegisterResolver((_, _) => "Speichern");
        Assert.Contains(LocalizedText.FromResource("Save", "Save"), set);
        Assert.Equal("Speichern", (string)text);
    }

    [Fact]
    public void TemplatesSupportExplicitCulturesAndInvalidPlaceholders()
    {
        LocalizedText.RegisterResolver((_, fallback) => fallback);
        var template = LocalizedText.FromResource("Price", "{0:F2}");
        Assert.Equal("12,50", template.Format(CultureInfo.GetCultureInfo("de-DE"), 12.5));
        Assert.Equal("{0:F2}", template.WithArgs());
        Assert.Equal("{1}", LocalizedText.Raw("{1}").WithArgs(1));
        Assert.Equal("Hello Sam", LocalizedText.Raw("Hello {0}").WithArgs("Sam"));
    }

    [Fact]
    public void IndependentBindingsNotifyOnlyTheirOwnViews()
    {
        var text = LocalizedText.FromResource("Title", "Home");
        LocalizedText.RegisterResolver((_, _) => "Global");
        string? title = null;
        var first = new LocalizedTextBinding(text, (key, fallback) => key == "Title" ? title ?? fallback : null);
        var second = new LocalizedTextBinding(text);
        Assert.Equal("Home", first.Value);
        var events = new List<string?>();
        first.PropertyChanged += (_, e) => events.Add(e.PropertyName);
        title = "خانه";
        first.Refresh();
        Assert.Equal(nameof(first.Value), Assert.Single(events));
        Assert.Equal("خانه", first.Value);
        Assert.Equal("Global", second.Value);
    }
}
