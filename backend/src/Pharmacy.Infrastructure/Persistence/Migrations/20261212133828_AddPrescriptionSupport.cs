using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212133828_AddPrescriptionSupport : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "PrescriptionId",
            table: "SalesInvoiceItems",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "RequiresPrescription",
            table: "Items",
            type: "bit",
            nullable: false,
            defaultValue: false);

        migrationBuilder.CreateTable(
            name: "Prescriptions",
            columns: table => new
            {
                PrescriptionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                customerId = table.Column<int>(type: "int", nullable: false),
                PrescriptionImagePath = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                PatientIdCardImagePath = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                PatientIdCardNumber = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                DispensedByUserId = table.Column<int>(type: "int", nullable: false),
                DispensedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prescriptions", x => x.PrescriptionId);
                table.ForeignKey(
                    name: "FK_Prescriptions_AppUsers_DispensedByUserId",
                    column: x => x.DispensedByUserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Prescriptions_Customers_customerId",
                    column: x => x.customerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Prescriptions_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoiceItems_PrescriptionId",
            table: "SalesInvoiceItems",
            column: "PrescriptionId",
            unique: true,
            filter: "[PrescriptionId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_customerId",
            table: "Prescriptions",
            column: "customerId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_DispensedByUserId",
            table: "Prescriptions",
            column: "DispensedByUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Prescriptions_ItemId",
            table: "Prescriptions",
            column: "ItemId");

        migrationBuilder.AddForeignKey(
            name: "FK_SalesInvoiceItems_Prescriptions_PrescriptionId",
            table: "SalesInvoiceItems",
            column: "PrescriptionId",
            principalTable: "Prescriptions",
            principalColumn: "PrescriptionId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_SalesInvoiceItems_Prescriptions_PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropTable(
            name: "Prescriptions");

        migrationBuilder.DropIndex(
            name: "IX_SalesInvoiceItems_PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropColumn(
            name: "PrescriptionId",
            table: "SalesInvoiceItems");

        migrationBuilder.DropColumn(
            name: "RequiresPrescription",
            table: "Items");
    }
}
