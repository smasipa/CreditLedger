using CreditLedger.Application.Adjustments.RecordAdjustment;

namespace CreditLedger.UnitTests.Builders;

internal static class RecordAdjustmentCommands
{
    public static RecordAdjustmentCommand Valid()
    {
        var template = new AdjustmentBuilder().Build();

        return new RecordAdjustmentCommand
        {
            ExternalAdjustmentId = template.ExternalAdjustmentId.Value,
            CustomerId = template.CustomerId.Value,
            Amount = template.Amount.Value,
            Reason = template.Reason,
            OccurredAt = template.OccurredAt,
            Notes = template.Notes,
        };
    }
}
