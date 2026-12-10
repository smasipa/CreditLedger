using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public readonly struct AdjustmentNotes : IEquatable<AdjustmentNotes>
{
    public const int MaxLength = 1000;

    private AdjustmentNotes(string value) => Value = value;

    public static AdjustmentNotes None => default;

    public string? Value { get; }

    public static Result<AdjustmentNotes> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return None;
        }

        var trimmed = value.Trim();

        if (trimmed.Length > MaxLength)
        {
            return AdjustmentNotesErrors.TooLong;
        }

        return new AdjustmentNotes(trimmed);
    }

    public override string ToString() => Value ?? string.Empty;

    public bool Equals(AdjustmentNotes other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is AdjustmentNotes other && Equals(other);

    public override int GetHashCode() => Value?.GetHashCode(StringComparison.Ordinal) ?? 0;

    public static bool operator ==(AdjustmentNotes left, AdjustmentNotes right) => left.Equals(right);

    public static bool operator !=(AdjustmentNotes left, AdjustmentNotes right) => !left.Equals(right);
}
