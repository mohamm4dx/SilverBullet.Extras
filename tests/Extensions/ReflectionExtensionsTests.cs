using SilverBullet.Extras;
using Xunit;

public class ReflectionExtensionsTests
{
    #region Methods
    [Theory]
    [InlineData(typeof(int), false, false)]
    [InlineData(typeof(int?), true, true)]
    [InlineData(typeof(string), false, true)]
    [InlineData(typeof(int[]), false, true)]
    [InlineData(typeof(DayOfWeek?), true, true)]
    [InlineData(typeof(Nullable<>), false, false)]
    public void DistinguishesNullableValuesFromReferences(Type type, bool nullableValue, bool canBeNull)
    {
        Assert.Equal(nullableValue, type.IsNullableValueType());
        Assert.Equal(canBeNull, type.CanBeNull());
    }

    [Fact]
    public void RejectsMissingType()
    {
        Assert.Throws<ArgumentNullException>("type", () => ReflectionExtensions.IsNullableValueType(null!));
        Assert.Throws<ArgumentNullException>("type", () => ReflectionExtensions.CanBeNull(null!));
    }
    #endregion
}
