using SilverBullet.Extras;
using Xunit;

public sealed class ThrowHelperTests
{
    [Fact]
    public void InfersNamesAndHonorsOverrides()
    {
        string? input = null;
        Assert.Throws<ArgumentNullException>("input", () => ThrowHelper.ThrowIfNull(input));
        Assert.Throws<ArgumentNullException>("custom", () => ThrowHelper.ThrowIfNull(input, "custom"));
        Assert.Throws<ArgumentException>("input", () => ThrowHelper.ThrowIfNullOrEmpty(input));
        Assert.Throws<ArgumentException>("propertyName", () => ReflectionCache.GetPropertyInfo<string>(""));
        Assert.Throws<ArgumentException>("hex", () => "F".FromHex(false));
        Assert.Throws<ArgumentOutOfRangeException>("length", () => "abc".Right(-1));
    }

    [Fact]
    public void ConditionalGuardsPreserveExceptionTypesAndCauses()
    {
        var cause = new IOException();
        void Check<T>(Action<bool, string, Exception?> guard) where T : Exception
        {
            guard(false, "unused", cause);
            var error = Assert.Throws<T>(() => guard(true, "failure", cause));
            Assert.Equal("failure", error.Message);
            Assert.Same(cause, error.InnerException);
        }

        Check<DirectoryNotFoundException>(ThrowHelper.ThrowIfDirectoryNotFound);
        Check<EndOfStreamException>(ThrowHelper.ThrowIfEndOfStream);
        Check<TimeoutException>(ThrowHelper.ThrowIfTimeout);
        Check<OverflowException>(ThrowHelper.ThrowIfOverflow);
        Check<KeyNotFoundException>(ThrowHelper.ThrowIfKeyNotFound);
        Check<PlatformNotSupportedException>(ThrowHelper.ThrowIfPlatformNotSupported);
        Check<InvalidOperationException>(ThrowHelper.ThrowIfInvalidOperation);
        ThrowHelper.ThrowIfFalse(true);
        Assert.Throws<InvalidOperationException>(() => ThrowHelper.ThrowIfFalse(false));
        Assert.Equal("reader", Assert.Throws<ObjectDisposedException>(() => ThrowHelper.ThrowIfDisposed(true, "reader")).ObjectName);
    }

    [Fact]
    public void SignAndOrderingGuardsRespectBoundaries()
    {
        ThrowHelper.ThrowIfNegative(0);
        ThrowHelper.ThrowIfNegativeOrZero(double.Epsilon);
        ThrowHelper.ThrowIfZero(-1);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfNegative(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfNegativeOrZero(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfZero(-0d));
        ThrowHelper.ThrowIfLessThan(1, 1);
        ThrowHelper.ThrowIfGreaterThan(1, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfLessThanOrEqual(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfGreaterThanOrEqual(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfGreaterThan(long.MaxValue, long.MaxValue - 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfLessThan(0m, 0.01m));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteNumbersAreHandledExplicitly(double number)
    {
        Assert.Throws<ArgumentOutOfRangeException>("number", () => ThrowHelper.ThrowIfNotFinite(number));
        Assert.Throws<ArgumentOutOfRangeException>("number", () => ThrowHelper.ThrowIfOutOfRange(number, -1, 1));
        if (double.IsNaN(number))
        {
            ThrowHelper.ThrowIfInfinity(number);
            Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfNaN(number));
        }
        else
        {
            ThrowHelper.ThrowIfNaN(number);
            Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfInfinity(number));
        }
        ThrowHelper.ThrowIfNotFinite(double.MaxValue);
    }

    [Fact]
    public void MembershipAndEqualityPreserveArgumentDetails()
    {
        int choice = 3;
        int[] allowed = [1, 2];
        var error = Assert.Throws<ArgumentOutOfRangeException>("choice", () => ThrowHelper.ThrowIfNotOneOf(choice, allowed));
        Assert.Equal(choice, error.ActualValue);
        ThrowHelper.ThrowIfNotOneOf(1, allowed);
        ThrowHelper.ThrowIfNotEqual(choice, 3);
        Assert.Throws<ArgumentException>("choice", () => ThrowHelper.ThrowIfNotEqual(choice, 4));
        Assert.Throws<ArgumentException>("choice", () => ThrowHelper.ThrowIfEquals(choice, 3));
    }

    [Fact]
    public void RangesDoNotOverflowOrAcceptNaNBounds()
    {
        byte[] bytes = [1, 2];
        ThrowHelper.ThrowIfBoundsInvalid(bytes, 2, 0);
        ThrowHelper.ThrowIfLengthInvalid(bytes, 2, 2);
        var error = Assert.Throws<ArgumentOutOfRangeException>("bytes", () => ThrowHelper.ThrowIfBoundsInvalid(bytes, int.MaxValue, 1));
        Assert.Contains("2147483648", error.Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfLengthInvalid(bytes, 0, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfOutOfRange(1, double.NaN, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfOutOfRange(1, 2, 0));
        ThrowHelper.ThrowIfOutOfRange(1, 1, 1);
        ThrowHelper.ThrowIfOutOfRange(1.5m, 1m, 2m);
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfOutOfRange(long.MaxValue, 0L, long.MaxValue - 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ThrowHelper.ThrowIfOutOfRange(1f, float.NaN, 2f));
    }

    [Fact]
    public void EnumGuardsSupportUnsignedHighBitsAndSignedMasks()
    {
        ThrowHelper.ThrowIfInvalidEnum(Wide.High | Wide.Low);
        ThrowHelper.ThrowIfInvalidEnum(Signed.High | Signed.Low);
        Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowIfInvalidEnum((Wide)2));
        Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowIfInvalidEnum((Signed)2));
        Assert.Throws<ArgumentException>(() => ThrowHelper.ThrowIfInvalidEnum((DayOfWeek)20));
    }

    [Fact]
    public void CustomExceptionsAndFactoriesHaveDistinctContracts()
    {
        ThrowHelper.ThrowIf<IOException>(false, 42);
        var ex = Assert.Throws<ArgumentException>(() => ThrowHelper.Throw<IOException>(new object()));
        Assert.IsType<MissingMethodException>(ex.InnerException);
        Assert.Equal("failure", Assert.Throws<IOException>(() => ThrowHelper.Throw<IOException>("failure")).Message);
        Assert.Equal("{literal}", ThrowHelper.Argument("{literal}").Message);
        Assert.Contains("value: 5", ThrowHelper.ArgumentOutOfRange("value: {0}", "value", 5).Message);
    }

    [Fact]
    public void WorkingDirectoryGuardAcceptsSelfAndChildren()
    {
        ThrowHelper.ThrowIfOutsideCurrentDirectory(".");
        ThrowHelper.ThrowIfOutsideCurrentDirectory(new FileInfo("child.txt"));
        if (Directory.GetParent(Directory.GetCurrentDirectory()) is not null)
            Assert.Throws<UnauthorizedAccessException>(() => ThrowHelper.ThrowIfOutsideCurrentDirectory(".."));
    }

    [Flags]
    private enum Wide : ulong
    {
        #region Values
        Low = 1,
        High = 1UL << 63
        #endregion
    }

    [Flags]
    private enum Signed : int
    {
        #region Values
        Low = 1,
        High = int.MinValue
        #endregion
    }
}
