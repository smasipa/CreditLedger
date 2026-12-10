using System.Text.Json.Serialization;
using CreditLedger.Contracts.Json;

namespace CreditLedger.Contracts.Balances;

public sealed class BalanceResponse(string customerId, decimal balance, DateTimeOffset asOf)
{
    public string CustomerId { get; } = customerId;

    [JsonConverter(typeof(MoneyJsonConverter))]
    public decimal Balance { get; } = balance;

    [JsonConverter(typeof(UtcTimestampJsonConverter))]
    public DateTimeOffset AsOf { get; } = asOf;
}
