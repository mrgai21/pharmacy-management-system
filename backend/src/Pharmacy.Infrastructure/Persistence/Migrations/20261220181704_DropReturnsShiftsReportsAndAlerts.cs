using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261220181704_DropReturnsShiftsReportsAndAlerts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_InventoryStocks_GeneralReturnItems_GeneralReturnItemId",
            table: "InventoryStocks");

        migrationBuilder.DropForeignKey(
            name: "FK_SalesInvoices_Shifts_ShiftId",
            table: "SalesInvoices");

        migrationBuilder.DropTable(
            name: "CashDrawerTransactions");

        migrationBuilder.DropTable(
            name: "GeneralReturnItems");

        migrationBuilder.DropTable(
            name: "InventoryAlertReads");

        migrationBuilder.DropTable(
            name: "SalesReturnItems");

        migrationBuilder.DropTable(
            name: "GeneralReturns");

        migrationBuilder.DropTable(
            name: "InventoryAlerts");

        migrationBuilder.DropTable(
            name: "SalesReturns");

        migrationBuilder.DropTable(
            name: "Shifts");

        migrationBuilder.DropIndex(
            name: "IX_SalesInvoices_ShiftId",
            table: "SalesInvoices");

        migrationBuilder.DropIndex(
            name: "IX_InventoryStocks_GeneralReturnItemId",
            table: "InventoryStocks");

        migrationBuilder.DropColumn(
            name: "ShiftId",
            table: "SalesInvoices");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "SalesInvoices");

        migrationBuilder.DropColumn(
            name: "GeneralReturnItemId",
            table: "InventoryStocks");

        migrationBuilder.AlterColumn<int>(
            name: "status",
            table: "PurchaseInvoices",
            type: "int",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(40)",
            oldMaxLength: 40);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ShiftId",
            table: "SalesInvoices",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "SalesInvoices",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "status",
            table: "PurchaseInvoices",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AddColumn<int>(
            name: "GeneralReturnItemId",
            table: "InventoryStocks",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "InventoryAlerts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                BranchId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                ConditionKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Expiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                Kind = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                MinimumQuantity = table.Column<int>(type: "int", nullable: true),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                RaisedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                StockId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryAlerts", x => x.Id);
                table.ForeignKey(
                    name: "FK_InventoryAlerts_Branches_BranchId",
                    column: x => x.BranchId,
                    principalTable: "Branches",
                    principalColumn: "branch_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryAlerts_InventoryStocks_StockId",
                    column: x => x.StockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryAlerts_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Shifts",
            columns: table => new
            {
                ShiftId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                HandedOverTo = table.Column<int>(type: "int", nullable: true),
                OpenedBy = table.Column<int>(type: "int", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CountedCash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                Difference = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                ExpectedCash = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                OpenedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                OpeningCash = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shifts", x => x.ShiftId);
                table.ForeignKey(
                    name: "FK_Shifts_AppUsers_HandedOverTo",
                    column: x => x.HandedOverTo,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Shifts_AppUsers_OpenedBy",
                    column: x => x.OpenedBy,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryAlertReads",
            columns: table => new
            {
                AlertId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                ReadAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryAlertReads", x => new { x.AlertId, x.UserId });
                table.ForeignKey(
                    name: "FK_InventoryAlertReads_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryAlertReads_InventoryAlerts_AlertId",
                    column: x => x.AlertId,
                    principalTable: "InventoryAlerts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CashDrawerTransactions",
            columns: table => new
            {
                CashDrawerTransactionId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CashDrawerTransactions", x => x.CashDrawerTransactionId);
                table.ForeignKey(
                    name: "FK_CashDrawerTransactions_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GeneralReturns",
            columns: table => new
            {
                GeneralReturnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ExchangeInvoiceId = table.Column<int>(type: "int", nullable: true),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                NetBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Settled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GeneralReturns", x => x.GeneralReturnId);
                table.ForeignKey(
                    name: "FK_GeneralReturns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GeneralReturns_SalesInvoices_ExchangeInvoiceId",
                    column: x => x.ExchangeInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GeneralReturns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturns",
            columns: table => new
            {
                SalesReturnId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OriginalInvoiceId = table.Column<int>(type: "int", nullable: false),
                ShiftId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                CashRefund = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                RefundAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturns", x => x.SalesReturnId);
                table.ForeignKey(
                    name: "FK_SalesReturns_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturns_SalesInvoices_OriginalInvoiceId",
                    column: x => x.OriginalInvoiceId,
                    principalTable: "SalesInvoices",
                    principalColumn: "sales_invoice_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturns_Shifts_ShiftId",
                    column: x => x.ShiftId,
                    principalTable: "Shifts",
                    principalColumn: "ShiftId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "GeneralReturnItems",
            columns: table => new
            {
                GeneralReturnItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GeneralReturnId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                CostPerUnit = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                DiscountPercent = table.Column<decimal>(type: "decimal(9,2)", nullable: false),
                ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                RetailPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GeneralReturnItems", x => x.GeneralReturnItemId);
                table.ForeignKey(
                    name: "FK_GeneralReturnItems_GeneralReturns_GeneralReturnId",
                    column: x => x.GeneralReturnId,
                    principalTable: "GeneralReturns",
                    principalColumn: "GeneralReturnId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GeneralReturnItems_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Item_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SalesReturnItems",
            columns: table => new
            {
                SalesReturnItemId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SalesInvoiceItemId = table.Column<int>(type: "int", nullable: false),
                SalesReturnId = table.Column<int>(type: "int", nullable: false),
                StockId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                RefundAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Restocked = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesReturnItems", x => x.SalesReturnItemId);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_InventoryStocks_StockId",
                    column: x => x.StockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SalesInvoiceItems_SalesInvoiceItemId",
                    column: x => x.SalesInvoiceItemId,
                    principalTable: "SalesInvoiceItems",
                    principalColumn: "sales_invoice_item_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SalesReturnItems_SalesReturns_SalesReturnId",
                    column: x => x.SalesReturnId,
                    principalTable: "SalesReturns",
                    principalColumn: "SalesReturnId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SalesInvoices_ShiftId",
            table: "SalesInvoices",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryStocks_GeneralReturnItemId",
            table: "InventoryStocks",
            column: "GeneralReturnItemId",
            unique: true,
            filter: "[GeneralReturnItemId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_CashDrawerTransactions_ShiftId",
            table: "CashDrawerTransactions",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturnItems_GeneralReturnId",
            table: "GeneralReturnItems",
            column: "GeneralReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturnItems_ItemId",
            table: "GeneralReturnItems",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_ExchangeInvoiceId",
            table: "GeneralReturns",
            column: "ExchangeInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_ShiftId",
            table: "GeneralReturns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_GeneralReturns_UserId",
            table: "GeneralReturns",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlertReads_UserId",
            table: "InventoryAlertReads",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlerts_BranchId",
            table: "InventoryAlerts",
            column: "BranchId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlerts_ConditionKey",
            table: "InventoryAlerts",
            column: "ConditionKey",
            unique: true,
            filter: "[ResolvedAt] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlerts_ItemId",
            table: "InventoryAlerts",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlerts_RaisedAt",
            table: "InventoryAlerts",
            column: "RaisedAt");

        migrationBuilder.CreateIndex(
            name: "IX_InventoryAlerts_StockId",
            table: "InventoryAlerts",
            column: "StockId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SalesInvoiceItemId",
            table: "SalesReturnItems",
            column: "SalesInvoiceItemId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_SalesReturnId",
            table: "SalesReturnItems",
            column: "SalesReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturnItems_StockId",
            table: "SalesReturnItems",
            column: "StockId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_OriginalInvoiceId",
            table: "SalesReturns",
            column: "OriginalInvoiceId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_ShiftId",
            table: "SalesReturns",
            column: "ShiftId");

        migrationBuilder.CreateIndex(
            name: "IX_SalesReturns_UserId",
            table: "SalesReturns",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_HandedOverTo",
            table: "Shifts",
            column: "HandedOverTo");

        migrationBuilder.CreateIndex(
            name: "IX_Shifts_OpenedBy",
            table: "Shifts",
            column: "OpenedBy");

        migrationBuilder.AddForeignKey(
            name: "FK_InventoryStocks_GeneralReturnItems_GeneralReturnItemId",
            table: "InventoryStocks",
            column: "GeneralReturnItemId",
            principalTable: "GeneralReturnItems",
            principalColumn: "GeneralReturnItemId",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SalesInvoices_Shifts_ShiftId",
            table: "SalesInvoices",
            column: "ShiftId",
            principalTable: "Shifts",
            principalColumn: "ShiftId",
            onDelete: ReferentialAction.Restrict);
    }
}
