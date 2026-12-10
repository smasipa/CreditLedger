using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public readonly struct AdjustmentReason : IEquatable<AdjustmentReason>
{
    public const int MaxLength = 200;

    private AdjustmentReason(string value) => Value = value;

    public string Value { get; }

    public static Result<AdjustmentReason> Create(string? value)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (trimmed.Length == 0)
        {
            return AdjustmentReasonErrors.Required;
        }

        if (trimmed.Length > MaxLength)
        {
            return AdjustmentReasonErrors.TooLong;
        }

        return new AdjustmentReason(trimmed);
    }

    public override string ToString() => Value;

    public bool Equals(AdjustmentReason other) => string.Equals(Value, other.Value, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is AdjustmentReason other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    public static bool operator ==(AdjustmentReason left, AdjustmentReason right) => left.Equals(right);

    public static bool operator !=(AdjustmentReason left, AdjustmentReason right) => !left.Equals(right);
}
