using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orders.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261127060955_AddCustomerToOrders : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Rows saved before this lesson have no customer. A required foreign key
        // cannot be added while those rows exist. This sample deletes them.
        migrationBuilder.Sql("DELETE FROM [Orders];");

        migrationBuilder.AddColumn<string>(
            name: "CustomerId",
            table: "Orders",
            type: "nvarchar(80)",
            maxLength: 80,
            nullable: false);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CustomerId",
            table: "Orders",
            column: "CustomerId");

        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Customers_CustomerId",
            table: "Orders",
            column: "CustomerId",
            principalTable: "Customers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Customers_CustomerId",
            table: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_Orders_CustomerId",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CustomerId",
            table: "Orders");
    }
}
