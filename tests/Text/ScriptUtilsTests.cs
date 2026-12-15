using SilverBullet.Extras;
using Xunit;

public sealed class ScriptUtilsTests
{
    [Fact]
    public void ExtractsDistinctVariableDeclarations()
    {
        string[] names = ScriptUtils.GetListOfVariables("SET VAR \"One\"\n-> VARS \"one, Two\"\n-> CAP \"Three\"");
        Assert.Equal(new[] { "One", "Three", "Two" }, names.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void AcceptsMissingScriptText()
    {
        Assert.False(ScriptUtils.HasBlock(null, "label"));
        Assert.False(ScriptUtils.HasScript("text", null));
        Assert.Empty(ScriptUtils.GetListOfVariables(null));
    }
}
