using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Customers;

public readonly struct CustomerId : IEquatable<CustomerId>
{
    public const int MaxLength = 50;

    private CustomerId(string value) => Value = value;

    public string Value { get; }

    public static Result<CustomerId> Create(string? value)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (trimmed.Length == 0)
        {
            return CustomerIdErrors.Required;
        }

        if (trimmed.Length > MaxLength)
        {
            return CustomerIdErrors.TooLong;
        }

        return new CustomerId(trimmed);
    }

    public override string ToString() => Value;

    // Case-insensitive to match SQL Server, which looks IDs up with a case-insensitive collation.
    public bool Equals(CustomerId other) => string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is CustomerId other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public static bool operator ==(CustomerId left, CustomerId right) => left.Equals(right);

    public static bool operator !=(CustomerId left, CustomerId right) => !left.Equals(right);
}
