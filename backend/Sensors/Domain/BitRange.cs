using System.Globalization;

namespace backend.Sensors.Domain;

public readonly record struct BitRange
{
    private const int MinBit = 0;
    private const int MaxBit = 31;
    private const int TotalBits = 32;

    public int Start { get; }
    public int End { get; }
    public int Length => End - Start + 1;

    public BitRange(int start, int end)
    {
        if (start is < MinBit or > MaxBit)
        {
            throw new ArgumentOutOfRangeException(nameof(start), start,
                $"Start bit must be between {MinBit} and {MaxBit}.");
        }

        if (end < start || end > MaxBit)
        {
            throw new ArgumentOutOfRangeException(nameof(end), end,
                $"End bit must be between {start} and {MaxBit}.");
        }

        Start = start;
        End = end;
    }

    public static BitRange Parse(string range)
    {
        if (string.IsNullOrWhiteSpace(range))
        {
            throw new ArgumentException("Range cannot be null or whitespace.", nameof(range));
        }

        string[] parts = range.Split('-', StringSplitOptions.TrimEntries);

        return parts.Length switch
        {
            1 when
                int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int singleBit) =>
                new BitRange(singleBit, singleBit),
            2 when
                int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out int start) &&
                int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int end) =>
                new BitRange(start, end),
            _ => throw new FormatException(
                $"Invalid bit range format: '{range}'. Expected 'bit' (e.g. '4') or 'start-end' (e.g. '2-5').")
        };
    }

    public uint Extract(uint rawValue)
    {
        uint mask = uint.MaxValue >> (TotalBits - Length);
        return (rawValue >> Start) & mask;
    }

    public bool Overlaps(BitRange other) => Start <= other.End && other.Start <= End;

    public override string ToString() => Start == End ? $"{Start}" : $"{Start}-{End}";
}
