using backend.Sensors.Domain;

namespace backend.Tests.Sensors;

public sealed class BitRangeTests
{
    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(31, 31, 1)]
    [InlineData(7, 14, 8)]
    [InlineData(0, 31, 32)]
    public void Constructor_ValidBounds_SetsStartEndAndLength(int start, int end, int expectedLength)
    {
        BitRange range = new(start, end);

        Assert.Equal(start, range.Start);
        Assert.Equal(end, range.End);
        Assert.Equal(expectedLength, range.Length);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(32, 32)]
    public void Constructor_InvalidStart_ThrowsArgumentOutOfRangeException(int start, int end)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => new BitRange(start, end));

        Assert.Equal("start", exception.ParamName);
    }

    [Theory]
    [InlineData(5, 4)]
    [InlineData(0, 32)]
    public void Constructor_InvalidEnd_ThrowsArgumentOutOfRangeException(int start, int end)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => new BitRange(start, end));

        Assert.Equal("end", exception.ParamName);
    }

    [Theory]
    [InlineData("0", 0, 0)]
    [InlineData("31", 31, 31)]
    [InlineData(" 7 ", 7, 7)]
    [InlineData("7-14", 7, 14)]
    [InlineData(" 2 - 5 ", 2, 5)]
    [InlineData("0-31", 0, 31)]
    public void Parse_ValidSingleBitOrRange_ReturnsExpectedBitRange(string input, int expectedStart, int expectedEnd)
    {
        BitRange range = BitRange.Parse(input);

        Assert.Equal(expectedStart, range.Start);
        Assert.Equal(expectedEnd, range.End);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_NullOrWhitespace_ThrowsArgumentException(string? input)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => BitRange.Parse(input!));

        Assert.Equal("range", exception.ParamName);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("1-2-3")]
    [InlineData("-1")]
    [InlineData("1-")]
    [InlineData("+1")]
    [InlineData("1.5")]
    public void Parse_InvalidFormat_ThrowsFormatException(string input) =>
        Assert.Throws<FormatException>(() => BitRange.Parse(input));

    [Theory]
    [InlineData("32")]
    [InlineData("5-3")]
    [InlineData("0-32")]
    public void Parse_OutOfBoundsRange_ThrowsArgumentOutOfRangeException(string input) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BitRange.Parse(input));

    [Theory]
    [InlineData(0, 0, 0x00000001u, 1u)]
    [InlineData(0, 0, 0xFFFFFFFEu, 0u)]
    [InlineData(15, 15, 0x00008000u, 1u)]
    [InlineData(15, 15, 0xFFFF7FFFu, 0u)]
    [InlineData(31, 31, 0x80000000u, 1u)]
    [InlineData(31, 31, 0x7FFFFFFFu, 0u)]
    [InlineData(7, 14, 0xFFFF5A7Fu, 0xB4u)]
    [InlineData(0, 31, 0u, 0u)]
    [InlineData(0, 31, 0xDEADBEEFu, 0xDEADBEEFu)]
    [InlineData(0, 31, uint.MaxValue, uint.MaxValue)]
    public void Extract_ValidMasks_ExtractsExpectedBitsWithoutNeighborLeakage(
        int start,
        int end,
        uint rawValue,
        uint expected)
    {
        BitRange range = new(start, end);

        uint actual = range.Extract(rawValue);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(0, 3, 4, 7, false)]
    [InlineData(4, 7, 0, 3, false)]
    [InlineData(0, 3, 3, 7, true)]
    [InlineData(2, 6, 4, 8, true)]
    [InlineData(0, 10, 3, 5, true)]
    [InlineData(4, 4, 4, 4, true)]
    public void Overlaps_DisjointAndOverlappingRanges_ReturnsExpectedResult(
        int startA,
        int endA,
        int startB,
        int endB,
        bool expected)
    {
        BitRange rangeA = new(startA, endA);
        BitRange rangeB = new(startB, endB);

        Assert.Equal(expected, rangeA.Overlaps(rangeB));
    }

    [Theory]
    [InlineData(4, 4, "4")]
    [InlineData(7, 14, "7-14")]
    public void ToString_SingleBitAndRange_FormatsCorrectly(int start, int end, string expected)
    {
        BitRange range = new(start, end);

        Assert.Equal(expected, range.ToString());
    }
}
