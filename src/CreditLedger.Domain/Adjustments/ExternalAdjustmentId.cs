using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public readonly struct ExternalAdjustmentId : IEquatable<ExternalAdjustmentId>
{
    public const int MaxLength = 100;

    private ExternalAdjustmentId(string value) => Value = value;

    public string Value { get; }

    public static Result<ExternalAdjustmentId> Create(string? value)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (trimmed.Length == 0)
        {
            return ExternalAdjustmentIdErrors.Required;
        }

        if (trimmed.Length > MaxLength)
        {
            return ExternalAdjustmentIdErrors.TooLong;
        }

        return new ExternalAdjustmentId(trimmed);
    }

    public override string ToString() => Value;

    // Case-insensitive to match SQL Server, which looks IDs up with a case-insensitive collation.
    public bool Equals(ExternalAdjustmentId other) => string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is ExternalAdjustmentId other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static bool operator ==(ExternalAdjustmentId left, ExternalAdjustmentId right) => left.Equals(right);

    public static bool operator !=(ExternalAdjustmentId left, ExternalAdjustmentId right) => !left.Equals(right);
}
