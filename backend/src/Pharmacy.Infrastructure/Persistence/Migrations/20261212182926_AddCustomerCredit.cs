using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212182926_AddCustomerCredit : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "CreditLimit",
            table: "Customers",
            type: "decimal(18,2)",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.CreateTable(
            name: "CustomerCreditEntries",
            columns: table => new
            {
                customer_credit_entry_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customer_id = table.Column<int>(type: "int", nullable: false),
                EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Reference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                SalesInvoiceId = table.Column<int>(type: "int", nullable: true),
                SalesReturnId = table.Column<int>(type: "int", nullable: true),
                ShiftId = table.Column<int>(type: "int", nullable: true),
                user_id = table.Column<int>(type: "int", nullable: false),
                Note = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomerCreditEntries", x => x.customer_credit_entry_id);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_AppUsers_user_id",
                    column: x => x.user_id,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_Customers_customer_id",
                    column: x => x.customer_id,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_SalesInvoices_SalesInvoiceId",
                    column: x => x.SalesInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_SalesReturns_SalesReturnId",
                    column: x => x.SalesReturnId,
                    principalTable: "SalesReturns",
                    principalColumn: "SalesReturnId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_CustomerCreditEntries_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_customer_id_EntryDate",
            table: "CustomerCreditEntries",
            columns: new[] { "customer_id", "EntryDate" });

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_SalesInvoiceId",
            table: "CustomerCreditEntries",
            column: "SalesInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_SalesReturnId",
            table: "CustomerCreditEntries",
            column: "SalesReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_ShiftId",
            table: "CustomerCreditEntries",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomerCreditEntries_user_id",
            table: "CustomerCreditEntries",
            column: "user_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CustomerCreditEntries");

        migrationBuilder.DropColumn(
            name: "CreditLimit",
            table: "Customers");
    }
}
