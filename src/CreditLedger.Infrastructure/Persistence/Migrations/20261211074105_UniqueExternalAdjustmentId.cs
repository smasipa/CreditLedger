using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CreditLedger.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UniqueExternalAdjustmentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Adjustments_ExternalAdjustmentId",
                table: "Adjustments");

            migrationBuilder.AddColumn<bool>(
                name: "IsDuplicate",
                table: "Adjustments",
                type: "bit",
                nullable: false,
                defaultValue: false);


            // Rows already recorded twice by the old check-then-insert code stay in the table for audit,
            // but every copy after the earliest is marked so balances skip it and the unique index can be built.
            migrationBuilder.Sql("""
                UPDATE ranked
                SET IsDuplicate = 1
                FROM (
                    SELECT IsDuplicate,
                           ROW_NUMBER() OVER (PARTITION BY ExternalAdjustmentId ORDER BY RecordedAt, Id) AS Occurrence
                    FROM Adjustments
                ) AS ranked
                WHERE ranked.Occurrence > 1;
                """);

            migrationBuilder.CreateIndex(
                name: "UX_Adjustments_ExternalAdjustmentId",
                table: "Adjustments",
                column: "ExternalAdjustmentId",
                unique: true,
                filter: "[IsDuplicate] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Adjustments_ExternalAdjustmentId",
                table: "Adjustments");

            migrationBuilder.DropColumn(
                name: "IsDuplicate",
                table: "Adjustments");

            migrationBuilder.CreateIndex(
                name: "IX_Adjustments_ExternalAdjustmentId",
                table: "Adjustments",
                column: "ExternalAdjustmentId");
        }
    }
}
