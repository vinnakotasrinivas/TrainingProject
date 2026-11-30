using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orders.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261127063805_AddShipment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "ShippedAt",
            table: "Orders",
            type: "datetimeoffset",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TrackingNumber",
            table: "Orders",
            type: "nvarchar(40)",
            maxLength: 40,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ShippedAt",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "TrackingNumber",
            table: "Orders");
    }
}
