using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212190116_AddInventoryAlertHistory : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryAlerts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ConditionKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Kind = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                BranchId = table.Column<int>(type: "int", nullable: false),
                StockId = table.Column<int>(type: "int", nullable: true),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                MinimumQuantity = table.Column<int>(type: "int", nullable: true),
                Batch = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                Expiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                RaisedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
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
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InventoryAlertReads");

        migrationBuilder.DropTable(
            name: "InventoryAlerts");
    }
}
