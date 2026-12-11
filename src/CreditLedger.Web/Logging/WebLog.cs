namespace CreditLedger.Web.Logging;

internal static partial class WebLog
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Call to the ledger API at {Path} failed")]
    public static partial void LedgerApiCallFailed(this ILogger logger, Exception exception, string path);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Ledger API answered {Path} with unexpected status {StatusCode}")]
    public static partial void LedgerApiReturnedUnexpectedResponse(this ILogger logger, string path, int statusCode);
}
