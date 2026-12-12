using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212185715_AddStockReconciliation : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "StockAdjustments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StockId = table.Column<int>(type: "int", nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false),
                RecordedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                PreviousQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                CountedQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockAdjustments", x => x.Id);
                table.ForeignKey(
                    name: "FK_StockAdjustments_AppUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AppUsers",
                    principalColumn: "User_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockAdjustments_InventoryStocks_StockId",
                    column: x => x.StockId,
                    principalTable: "InventoryStocks",
                    principalColumn: "InventoryStockId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_StockAdjustments_StockId_RecordedAt",
            table: "StockAdjustments",
            columns: new[] { "StockId", "RecordedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_StockAdjustments_UserId",
            table: "StockAdjustments",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "StockAdjustments");
    }
}
