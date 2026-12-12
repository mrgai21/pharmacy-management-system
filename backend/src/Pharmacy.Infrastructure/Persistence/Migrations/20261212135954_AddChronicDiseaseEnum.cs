using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212135954_AddChronicDiseaseEnum : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CustomerConditions_customerId",
            table: "CustomerConditions");

        // ChronicDisease replaces the old ChronicCondition list. Both are stored as strings, so the
        // stored names move to the new values; anything the new list has no equivalent for is dropped
        // before the unique index is created.
        migrationBuilder.Sql("""
            UPDATE "CustomerConditions" SET "ChronicCondition" = CASE "ChronicCondition"
                WHEN 'Diabetes' THEN 'Dm'
                WHEN 'Hypertension' THEN 'Htn'
                WHEN 'Asthma' THEN 'CopdAsthma'
                WHEN 'HeartDisease' THEN 'Ihd'
                WHEN 'KidneyDisease' THEN 'Ckd'
                WHEN 'LiverDisease' THEN 'Cld'
                WHEN 'ThyroidDisorder' THEN 'HypoHyperThyroidism'
                ELSE "ChronicCondition"
            END;

            DELETE FROM "CustomerConditions"
            WHERE "ChronicCondition" NOT IN (
                'Dm','Htn','Ihd','Chf','Af','Ckd','Cld','CopdAsthma','PostCovid',
                'HypoHyperThyroidism','OldCvs');

            DELETE FROM "CustomerConditions" a
            USING "CustomerConditions" b
            WHERE a."customerId" = b."customerId"
              AND a."ChronicCondition" = b."ChronicCondition"
              AND a."id" > b."id";
            """);

        migrationBuilder.CreateIndex(
            name: "IX_CustomerConditions_customerId_ChronicCondition",
            table: "CustomerConditions",
            columns: new[] { "customerId", "ChronicCondition" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_CustomerConditions_customerId_ChronicCondition",
            table: "CustomerConditions");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerConditions_customerId",
            table: "CustomerConditions",
            column: "customerId");
    }
}
