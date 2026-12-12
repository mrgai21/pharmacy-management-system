using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pharmacy.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261212142412_AddSalesReturnRestocked : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Every return recorded before this column existed did go back on the shelf, so the default
        // for existing rows is true rather than false.
        migrationBuilder.AddColumn<bool>(
            name: "Restocked",
            table: "SalesReturnItems",
            type: "bit",
            nullable: false,
            defaultValue: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Restocked",
            table: "SalesReturnItems");
    }
}
