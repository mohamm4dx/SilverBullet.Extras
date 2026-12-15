using System.Security.Cryptography;
using System.Text.Json;
using SilverBullet.Extras;
using Xunit;

public sealed class PayloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4096)]
    [InlineData(8192)]
    [InlineData(33001)]
    public async Task ShortReadsWorkWithoutSeeking(int length)
    {
        byte[] data = new byte[length];
        new Random(123).NextBytes(data);
        using var sync = new ChunkStream(data);
        using var asyncInput = new ChunkStream(data);
        using var hashInput = new ChunkStream(data);
        Assert.Equal(data, sync.ReadAllBytes(length));
        Assert.Equal(data, await asyncInput.ReadAllBytesAsync(length, TestContext.Current.CancellationToken));
        Assert.Equal(Convert.ToHexString(SHA256.HashData(data)), await hashInput.ComputeSha256HexAsync(TestContext.Current.CancellationToken));
        Assert.True(hashInput.CanRead);
        Assert.Equal(-1, hashInput.ReadByte());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    [InlineData(8192)]
    public async Task OverflowProbesOnlyOneByte(int limit)
    {
        using var input = new MemoryStream(new byte[limit + 20]);
        input.Position = 2;
        Assert.Throws<InvalidDataException>(() => input.ReadAllBytes(limit));
        Assert.Equal(limit + 3, input.Position);
        input.Position = 2;
        await Assert.ThrowsAsync<InvalidDataException>(() => input.ReadAllBytesAsync(limit, TestContext.Current.CancellationToken));
        Assert.Equal(limit + 3, input.Position);
    }

    [Fact]
    public async Task InvalidLimitsAndCancellationDoNotConsumeInput()
    {
        using var input = new MemoryStream([1, 2, 3]);
        var canceled = new CancellationToken(true);
        Assert.Throws<ArgumentOutOfRangeException>("maxBytes", () => input.ReadAllBytes(-1));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => input.ReadAllBytesAsync(-1, TestContext.Current.CancellationToken));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => input.ReadAllBytesAsync(3, canceled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => input.ComputeSha256HexAsync(canceled));
        Assert.Equal(0, input.Position);
        input.Position = 1;
        Assert.Equal(new byte[] { 2, 3 }, await input.ReadAllBytesAsync(int.MaxValue, TestContext.Current.CancellationToken));
        input.Position = 1;
        Assert.Equal(new byte[] { 2, 3 }, input.ReadAllBytes(int.MaxValue));
    }

    [Fact]
    public async Task DigestStartsAtCurrentPosition()
    {
        using var input = new MemoryStream("xabc"u8.ToArray()) { Position = 1 };
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD",
            await input.ComputeSha256HexAsync(TestContext.Current.CancellationToken));
        Assert.Equal(4, input.Position);
    }

    [Fact]
    public void DigitMappingPreservesOtherTextAndLeadingZeroes()
    {
        const string text = "کد ۰1٢٣۴۵۶٧۸9٫۰۰ / ३🙂";
        Assert.Equal("کد 0123456789٫00 / ३🙂", text.ToAsciiDigits());
        Assert.Equal("کد ۰۱۲۳۴۵۶۷۸۹٫۰۰ / ३🙂", text.ToPersianDigits());
        Assert.Same("123", "123".ToAsciiDigits());
        Assert.Same("۱۲۳", "۱۲۳".ToPersianDigits());
        Assert.Throws<ArgumentNullException>("text", () => StringExtensions.ToAsciiDigits(null!));
    }

    [Fact]
    public void PointerDistinguishesNullEmptyKeysEscapesAndRoot()
    {
        using var doc = JsonDocument.Parse("""{"a/b":[{"~1":null}],"":{"01":42},"~":true}""");
        var root = doc.RootElement;
        Assert.True(root.TryGetByPointer("", out var self));
        Assert.Equal(root, self);
        Assert.True(root.TryGetByPointer("/a~1b/0/~01", out var item));
        Assert.Equal(JsonValueKind.Null, item.ValueKind);
        Assert.True(root.TryGetByPointer("//01", out var number));
        Assert.Equal(42, number.GetInt32());
        Assert.True(root.TryGetByPointer("/~0", out var flag));
        Assert.True(flag.GetBoolean());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("items")]
    [InlineData("#/items")]
    [InlineData("/Items")]
    [InlineData("/items/00")]
    [InlineData("/items/1")]
    [InlineData("/items/0/x")]
    [InlineData("/items/2147483648")]
    [InlineData("/items/-")]
    [InlineData("/items/")]
    [InlineData("/items/۰")]
    [InlineData("/~2")]
    [InlineData("/~")]
    public void InvalidPointersReturnUndefined(string? pointer)
    {
        using var doc = JsonDocument.Parse("""{"items":[1],"~2":2,"~":3}""");
        Assert.False(doc.RootElement.TryGetByPointer(pointer, out var item));
        Assert.Equal(JsonValueKind.Undefined, item.ValueKind);
    }

    private sealed class ChunkStream(byte[] data) : MemoryStream(data)
    {
        public override bool CanSeek => false;
        public override long Length => throw new NotSupportedException();
        public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(buffer.Length, 37)]);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => base.ReadAsync(buffer[..Math.Min(buffer.Length, 37)], cancellationToken);
    }
}
