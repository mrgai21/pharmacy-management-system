using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212195821_AddSupplierPayments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SupplierPayments",
            columns: table => new
            {
                supplier_payment_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                supplier_id = table.Column<int>(type: "int", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Method = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Reference = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                User_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupplierPayments", x => x.supplier_payment_id);
                table.ForeignKey(
                    name: "FK_SupplierPayments_AppUsers_User_id",
                    column: x => x.User_id,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupplierPayments_Suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "Suppliers",
                    principalColumn: "supplier_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SupplierPayments_supplier_id_PaymentDate",
            table: "SupplierPayments",
            columns: new[] { "supplier_id", "PaymentDate" });

        migrationBuilder.CreateIndex(
            name: "IX_SupplierPayments_User_id",
            table: "SupplierPayments",
            column: "User_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SupplierPayments");
    }
}
