using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Customers;

public static class CustomerIdErrors
{
    public static readonly Error Required = Error.Validation(
        "customer_id.required",
        "A customer id is required.");

    public static readonly Error TooLong = Error.Validation(
        "customer_id.too_long",
        $"A customer id can be at most {CustomerId.MaxLength} characters.");
}
