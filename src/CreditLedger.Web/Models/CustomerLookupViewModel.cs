namespace CreditLedger.Web.Models;

public sealed record CustomerLookupViewModel(string? CustomerId, IReadOnlyList<string> Problems);
