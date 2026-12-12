using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212184737_RequireFiniteCustomerCreditLimit : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "CreditLimit",
            table: "Customers",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 5000m,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldDefaultValue: 0m);

        // Old versions used zero for unlimited. Leave existing positive limits intact.
        migrationBuilder.Sql("UPDATE [Customers] SET [CreditLimit] = 5000 WHERE [CreditLimit] <= 0;");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Customers_PositiveCreditLimit",
            table: "Customers",
            sql: "[CreditLimit] > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Customers_PositiveCreditLimit",
            table: "Customers");

        migrationBuilder.AlterColumn<decimal>(
            name: "CreditLimit",
            table: "Customers",
            type: "decimal(18,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)",
            oldDefaultValue: 5000m,
            defaultValue: 0m);
    }
}
