using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public static class AdjustmentNotesErrors
{
    public static readonly Error TooLong = Error.Validation(
        "adjustment.notes_too_long",
        $"Notes can be at most {AdjustmentNotes.MaxLength} characters.");
}
