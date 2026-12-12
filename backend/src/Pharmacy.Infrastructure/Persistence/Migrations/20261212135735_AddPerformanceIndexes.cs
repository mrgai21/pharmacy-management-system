using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212135735_AddPerformanceIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SalesInvoices_branch_id",
            table: "SalesInvoices");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_branch_id_InvoiceDate",
            table: "SalesInvoices",
            columns: new[] { "branch_id", "InvoiceDate" });

        migrationBuilder.CreateIndex(
            name: "IX_Items_category",
            table: "Items",
            column: "category");

        migrationBuilder.CreateIndex(
            name: "IX_Customers_full_name",
            table: "Customers",
            column: "full_name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_SalesInvoices_branch_id_InvoiceDate",
            table: "SalesInvoices");

        migrationBuilder.DropIndex(
            name: "IX_Items_category",
            table: "Items");

        migrationBuilder.DropIndex(
            name: "IX_Customers_full_name",
            table: "Customers");

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_branch_id",
            table: "SalesInvoices",
            column: "branch_id");
    }
}
