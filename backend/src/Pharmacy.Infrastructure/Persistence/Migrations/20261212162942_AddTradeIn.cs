using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212162942_AddTradeIn : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TradeIns",
            columns: table => new
            {
                TradeInId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<int>(type: "int", nullable: true),
                UserId = table.Column<int>(type: "int", nullable: false),
                BranchId = table.Column<int>(type: "int", nullable: false),
                ShiftId = table.Column<int>(type: "int", nullable: true),
                SalesInvoiceId = table.Column<int>(type: "int", nullable: true),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                IncomingTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                OutgoingTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeIns", x => x.TradeInId);
                table.ForeignKey(
                    name: "FK_TradeIns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Customers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "Customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_SalesInvoices_SalesInvoiceId",
                    column: x => x.SalesInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeIns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "TradeInItems",
            columns: table => new
            {
                TradeInItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TradeInId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                ExpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                AgreedUnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                InventoryStockId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TradeInItems", x => x.TradeInItemId);
                table.ForeignKey(
                    name: "FK_TradeInItems_InventoryStocks_InventoryStockId",
                    column: x => x.InventoryStockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeInItems_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TradeInItems_TradeIns_TradeInId",
                    column: x => x.TradeInId,
                    principalTable: "TradeIns",
                    principalColumn: "TradeInId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_InventoryStockId",
            table: "TradeInItems",
            column: "InventoryStockId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_ItemId",
            table: "TradeInItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeInItems_TradeInId_ItemId",
            table: "TradeInItems",
            columns: new[] { "TradeInId", "ItemId" });

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_BranchId",
            table: "TradeIns",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_CustomerId",
            table: "TradeIns",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_Date",
            table: "TradeIns",
            column: "Date");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_SalesInvoiceId",
            table: "TradeIns",
            column: "SalesInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_ShiftId",
            table: "TradeIns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_TradeIns_UserId",
            table: "TradeIns",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TradeInItems");

        migrationBuilder.DropTable(
            name: "TradeIns");
    }
}
