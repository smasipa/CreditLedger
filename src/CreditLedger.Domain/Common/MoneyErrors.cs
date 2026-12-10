namespace CreditLedger.Domain.Common;

public static class MoneyErrors
{
    public static readonly Error OutOfRange = Error.Validation(
        "money.out_of_range",
        $"Amounts must be between -{Money.MaxAbsoluteAmount} and {Money.MaxAbsoluteAmount}.");
}
