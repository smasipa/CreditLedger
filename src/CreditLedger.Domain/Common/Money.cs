using System.Globalization;

namespace CreditLedger.Domain.Common;

public readonly struct Money : IEquatable<Money>
{
    public const int Precision = 19;
    public const int Scale = 2;
    public const decimal MaxAbsoluteAmount = 99_999_999_999_999_999.99m;

    private const string DisplayFormat = "0.00";

    private Money(decimal value) => Value = value;

    public static Money Zero { get; } = new(0m);

    public decimal Value { get; }

    public bool IsZero => Value == 0m;

    public static Result<Money> Create(decimal amount)
    {
        if (decimal.Round(amount, Scale) != amount)
        {
            return MoneyErrors.TooManyDecimalPlaces;
        }

        if (Math.Abs(amount) > MaxAbsoluteAmount)
        {
            return MoneyErrors.OutOfRange;
        }

        return new Money(amount);
    }

    public static Money operator +(Money left, Money right) => new(left.Value + right.Value);

    public bool Equals(Money other) => Value == other.Value;

    public override bool Equals(object? obj) => obj is Money other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode();

    public static bool operator ==(Money left, Money right) => left.Equals(right);

    public static bool operator !=(Money left, Money right) => !left.Equals(right);

    public override string ToString() => Value.ToString(DisplayFormat, CultureInfo.InvariantCulture);
}
