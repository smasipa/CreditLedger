using System.Globalization;

namespace CreditLedger.Web.Formatting;

public static class LedgerFormat
{
    private const string MoneyPattern = "#,##0.00";
    private const string UtcTimestampPattern = "yyyy-MM-dd HH:mm:ss 'UTC'";
    private const string IsoTimestampPattern = "yyyy-MM-dd'T'HH:mm:ss'Z'";
    private const string PositiveSign = "+";
    private const string CreditLabel = "Credit";
    private const string DebitLabel = "Debit";

    public static string Money(decimal amount) => amount.ToString(MoneyPattern, CultureInfo.InvariantCulture);

    public static string SignedMoney(decimal amount) => amount > 0 ? PositiveSign + Money(amount) : Money(amount);

    public static string AdjustmentType(decimal amount) => amount < 0 ? DebitLabel : CreditLabel;

    public static string UtcTimestamp(DateTimeOffset timestamp) =>
        timestamp.UtcDateTime.ToString(UtcTimestampPattern, CultureInfo.InvariantCulture);

    public static string IsoTimestamp(DateTimeOffset timestamp) =>
        timestamp.UtcDateTime.ToString(IsoTimestampPattern, CultureInfo.InvariantCulture);
}
