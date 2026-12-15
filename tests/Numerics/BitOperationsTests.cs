using Bits = SilverBullet.Extras.BitOperations;
using Bcl = System.Numerics.BitOperations;
using SilverBullet.Extras;
using Xunit;

public class BitOperationsTests
{
    [Fact]
    public void BitParity()
    {
        var random = new Random(42);
        for (int i = 0; i < 4096; i++)
        {
            ulong x = i switch { 0 => 0, 1 => ulong.MaxValue, < 66 => 1UL << (i-2), _ => (ulong)random.NextInt64() << 1 | (uint)(i%2) };
            Assert.Equal(Bcl.PopCount(x), Bits.PopCount(x));
            Assert.Equal(Bcl.LeadingZeroCount(x), Bits.LeadingZeroCount(x));
            Assert.Equal(Bcl.TrailingZeroCount(x), Bits.TrailingZeroCount(x));
            Assert.Equal(Bcl.Log2(x), Bits.Log2(x));
            if (x is > 0 and <= (1UL << 63))
                Assert.Equal(Bcl.RoundUpToPowerOf2(x), Bits.RoundUpToPowerOf2(x));
            Assert.Equal(Bcl.RotateLeft(x,i), Bits.RotateLeft(x,i));
            Assert.Equal(Bcl.RotateRight((uint)x,-i), Bits.RotateRight((uint)x,-i));
            Assert.Equal(Bcl.LeadingZeroCount((uint)x), BitMath.CountLeadingZeros((int)x));
        }
    }

    [Fact]
    public void CheckedRounding()
    {
        Assert.Equal(1U, Bits.RoundUpToPowerOf2(0U));
        Assert.Equal(1UL, Bits.RoundUpToPowerOf2(0UL));
        Assert.Throws<OverflowException>(() => Bits.RoundUpToPowerOf2((1U << 31) + 1));
        Assert.Throws<OverflowException>(() => Bits.RoundUpToPowerOf2((1UL << 63) + 1));
    }
}
