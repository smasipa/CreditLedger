namespace CreditLedger.Domain.Common;

public static class MoneyErrors
{
    public static readonly Error TooManyDecimalPlaces = Error.Validation(
        "money.too_many_decimal_places",
        $"Amounts can have at most {Money.Scale} decimal places; they are never rounded.");

    public static readonly Error OutOfRange = Error.Validation(
        "money.out_of_range",
        $"Amounts must be between -{Money.MaxAbsoluteAmount} and {Money.MaxAbsoluteAmount}.");
}
