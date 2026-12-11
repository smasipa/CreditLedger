using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CreditLedger.Infrastructure.Persistence.Configurations;

internal sealed class AdjustmentConfiguration : IEntityTypeConfiguration<Adjustment>
{
    public const string TableName = "Adjustments";
    public const string CustomerIdIndexName = "IX_Adjustments_CustomerId";
    public const string UniqueExternalAdjustmentIdIndexName = "UX_Adjustments_ExternalAdjustmentId";
    public const string IsDuplicateColumn = "IsDuplicate";
    public const string ExcludeDuplicatesFilter = $"[{IsDuplicateColumn}] = 0";

    public void Configure(EntityTypeBuilder<Adjustment> builder)
    {
        builder.ToTable(TableName);

        builder.Property<bool>(IsDuplicateColumn)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasQueryFilter(adjustment => !EF.Property<bool>(adjustment, IsDuplicateColumn));

        builder.HasKey(adjustment => adjustment.Id);
        builder.Property(adjustment => adjustment.Id).ValueGeneratedNever();

        builder.Property(adjustment => adjustment.ExternalAdjustmentId)
            .HasConversion(id => id.Value, value => ExternalAdjustmentId.Create(value).Value)
            .HasMaxLength(ExternalAdjustmentId.MaxLength)
            .IsRequired();

        builder.Property(adjustment => adjustment.CustomerId)
            .HasConversion(id => id.Value, value => CustomerId.Create(value).Value)
            .HasMaxLength(CustomerId.MaxLength)
            .IsRequired();

        builder.Property(adjustment => adjustment.Amount)
            .HasConversion(money => money.Value, amount => Money.Create(amount).Value)
            .HasPrecision(Money.Precision, Money.Scale)
            .IsRequired();

        builder.Property(adjustment => adjustment.Reason)
            .HasMaxLength(AdjustmentReason.MaxLength)
            .IsRequired();

        builder.Property(adjustment => adjustment.Notes)
            .HasMaxLength(AdjustmentNotes.MaxLength);

        builder.Property(adjustment => adjustment.OccurredAt).IsRequired();
        builder.Property(adjustment => adjustment.RecordedAt).IsRequired();

        builder.HasIndex(adjustment => adjustment.CustomerId)
            .HasDatabaseName(CustomerIdIndexName);

        builder.HasIndex(adjustment => adjustment.ExternalAdjustmentId)
            .HasDatabaseName(UniqueExternalAdjustmentIdIndexName)
            .IsUnique()
            .HasFilter(ExcludeDuplicatesFilter);
    }
}
