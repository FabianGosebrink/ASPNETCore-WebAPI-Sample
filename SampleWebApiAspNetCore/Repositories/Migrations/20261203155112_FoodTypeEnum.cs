using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SampleWebApiAspNetCore.Repositories.Migrations;

/// <inheritdoc />
public partial class _20261203155112_FoodTypeEnum : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Type used to be free text; rows without a known course would not map to FoodType.
        migrationBuilder.Sql(
            "UPDATE FoodItems SET Type = 'Main' WHERE Type IS NULL OR Type NOT IN ('Starter', 'Main', 'Dessert');");

        migrationBuilder.AlterColumn<string>(
            name: "Type",
            table: "FoodItems",
            type: "TEXT",
            maxLength: 50,
            nullable: false,
            defaultValue: "Main",
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldMaxLength: 50,
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Type",
            table: "FoodItems",
            type: "TEXT",
            maxLength: 50,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "TEXT",
            oldMaxLength: 50);
    }
}
